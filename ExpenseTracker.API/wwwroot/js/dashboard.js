let categoryChartInstance = null;
let dailyChartInstance = null;

document.addEventListener('DOMContentLoaded', () => {
    document.getElementById('sidebar-container').innerHTML = renderSidebar('dashboard');

    const monthPicker = document.getElementById('monthPicker');
    monthPicker.value = getCurrentYearMonth();
    loadDashboard();
    monthPicker.addEventListener('change', loadDashboard);
});

async function loadDashboard() {
    const monthPicker = document.getElementById('monthPicker');
    const [year, month] = monthPicker.value.split('-').map(Number);

    try {
        const data = await apiGet(`/dashboard?year=${year}&month=${month}`);
        renderSummaryCards(data);
        renderCategoryChart(data.categoryBreakdown);
        renderDailyChart(data.dailySpending, year, month);
        renderRecentTransactions(data.recentTransactions);
        renderAccountBalances(data.accountBalances);
    } catch (error) {
        console.error('Failed to load dashboard:', error);
        showToast('Failed to load dashboard data. Make sure to run POST /api/seed first!', 'danger');
    }
}

function renderSummaryCards(data) {
    const container = document.getElementById('summaryCards');
    container.innerHTML = `
        <div class="col-md-3">
            <div class="card summary-card">
                <div class="card-body">
                    <div class="card-title">Income</div>
                    <div class="card-value text-income">${formatCurrency(data.totalIncome)}</div>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card summary-card">
                <div class="card-body">
                    <div class="card-title">Expenses</div>
                    <div class="card-value text-expense">${formatCurrency(data.totalExpenses)}</div>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card summary-card">
                <div class="card-body">
                    <div class="card-title">Net</div>
                    <div class="card-value ${data.netAmount >= 0 ? 'text-net-positive' : 'text-net-negative'}">
                        ${formatCurrency(data.netAmount)}
                    </div>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card summary-card">
                <div class="card-body">
                    <div class="card-title">Accounts</div>
                    <div class="card-value">${data.accountBalances.length}</div>
                </div>
            </div>
        </div>
    `;
}

function renderCategoryChart(breakdown) {
    if (categoryChartInstance) {
        categoryChartInstance.destroy();
    }

    const canvas = document.getElementById('categoryChart');

    if (!breakdown || breakdown.length === 0) {
        canvas.parentElement.innerHTML = '<p class="empty-state">No expense data for this month</p>';
        return;
    }

    categoryChartInstance = new Chart(canvas, {
        type: 'doughnut',
        data: {
            labels: breakdown.map(b => b.categoryName),
            datasets: [{
                data: breakdown.map(b => b.amount),
                backgroundColor: breakdown.map(b => b.color),
                borderWidth: 2,
                borderColor: '#ffffff'
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    position: 'bottom',
                    labels: { padding: 15, font: { size: 12 } }
                }
            }
        }
    });
}

function renderDailyChart(dailySpending, year, month) {
    if (dailyChartInstance) {
        dailyChartInstance.destroy();
    }

    const canvas = document.getElementById('dailyChart');
    const daysInMonth = new Date(year, month, 0).getDate();

    // Build spending lookup
    const spendingMap = {};
    if (dailySpending) {
        dailySpending.forEach(d => {
            const day = parseInt(d.date.split('-')[2]);
            spendingMap[day] = d.amount;
        });
    }

    const labels = [];
    const amounts = [];
    for (let day = 1; day <= daysInMonth; day++) {
        labels.push(day);
        amounts.push(spendingMap[day] || 0);
    }

    dailyChartInstance = new Chart(canvas, {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'Spending',
                data: amounts,
                backgroundColor: '#818CF8',
                borderRadius: 4
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            scales: {
                y: {
                    beginAtZero: true,
                    ticks: { callback: value => '$' + value.toFixed(0) }
                }
            },
            plugins: {
                legend: { display: false }
            }
        }
    });
}

function renderRecentTransactions(transactions) {
    const tbody = document.getElementById('recentTransactionsBody');

    if (!transactions || transactions.length === 0) {
        tbody.innerHTML = '<tr><td colspan="5" class="empty-state">No transactions yet</td></tr>';
        return;
    }

    tbody.innerHTML = transactions.map(t => {
        const badgeClass = t.type === 'INCOME' ? 'badge-income'
                         : t.type === 'EXPENSE' ? 'badge-expense'
                         : 'badge-transfer';
        return `
            <tr>
                <td>${formatDate(t.occurredAt)}</td>
                <td><span class="badge ${badgeClass}">${t.categoryName || t.type}</span></td>
                <td>${t.memo || '—'}</td>
                <td>${t.accountName}</td>
                <td class="text-end fw-bold ${t.amount >= 0 ? 'text-income' : 'text-expense'}">
                    ${formatCurrency(t.amount)}
                </td>
            </tr>
        `;
    }).join('');
}

function renderAccountBalances(balances) {
    const container = document.getElementById('accountBalances');

    if (!balances || balances.length === 0) {
        container.innerHTML = '<div class="empty-state">No accounts yet</div>';
        return;
    }

    container.innerHTML = balances.map(a => `
        <div class="d-flex justify-content-between align-items-center p-2 border-bottom">
            <div>
                <div class="fw-bold">${a.name}</div>
                <small class="text-muted">${a.type}</small>
            </div>
            <div class="fw-bold">${a.currencySymbol}${a.balance.toFixed(2)}</div>
        </div>
    `).join('');
}
