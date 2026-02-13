let cachedCategories = [];

document.addEventListener('DOMContentLoaded', async () => {
    document.getElementById('sidebar-container').innerHTML = renderSidebar('budgets');
    document.getElementById('budgetMonth').value = getCurrentYearMonth();

    try {
        const allCategories = await apiGet('/categories');
        cachedCategories = allCategories.filter(c => c.type === 'EXPENSE');
    } catch (error) {
        console.error('Failed to load categories:', error);
    }

    await loadBudgets();
    document.getElementById('budgetMonth').addEventListener('change', loadBudgets);
});

async function loadBudgets() {
    const yearMonth = document.getElementById('budgetMonth').value;

    try {
        const budgets = await apiGet(`/budgets/vs-actual?yearMonth=${yearMonth}`);
        renderBudgets(budgets);
    } catch (error) {
        console.error('Failed to load budgets:', error);
        showToast('Failed to load budgets', 'danger');
    }
}

function renderBudgets(budgets) {
    const container = document.getElementById('budgetsList');

    if (!budgets || budgets.length === 0) {
        container.innerHTML = `
            <div class="empty-state">
                <p>No budgets set for this month.</p>
                <p>Click "Add Budget" to set spending limits for your categories.</p>
            </div>
        `;
        return;
    }

    container.innerHTML = budgets.map(b => {
        const percentSpent = b.budgetedAmount > 0
            ? (b.spentAmount / b.budgetedAmount * 100)
            : 0;
        const barWidth = Math.min(percentSpent, 100);
        const isOverBudget = percentSpent > 100;

        let barColor = '#22C55E';
        if (percentSpent > 75) barColor = '#F59E0B';
        if (percentSpent > 100) barColor = '#EF4444';

        return `
            <div class="p-3 border-bottom">
                <div class="d-flex justify-content-between align-items-center mb-2">
                    <div class="d-flex align-items-center">
                        <span class="category-dot" style="background-color: ${b.categoryColor}"></span>
                        <span class="fw-bold">${b.categoryName}</span>
                    </div>
                    <div class="text-end">
                        <span class="${isOverBudget ? 'text-expense' : ''} fw-bold">
                            ${formatCurrency(b.spentAmount)}
                        </span>
                        <span class="text-muted"> / ${formatCurrency(b.budgetedAmount)}</span>
                        <button class="btn btn-sm btn-outline-danger ms-2" onclick="deleteBudget(${b.categoryId}, '${b.categoryName}')">
                            <i class="bi bi-trash"></i>
                        </button>
                    </div>
                </div>
                <div class="budget-progress ${isOverBudget ? 'budget-over' : ''}">
                    <div class="progress-bar" role="progressbar"
                         style="width: ${barWidth}%; background-color: ${barColor};"></div>
                </div>
                <div class="d-flex justify-content-between mt-1">
                    <small class="text-muted">${percentSpent.toFixed(0)}% used</small>
                    <small class="${b.remainingAmount >= 0 ? 'text-success' : 'text-danger'}">
                        ${b.remainingAmount >= 0 ? formatCurrency(b.remainingAmount) + ' remaining' : formatCurrency(Math.abs(b.remainingAmount)) + ' over budget'}
                    </small>
                </div>
            </div>
        `;
    }).join('');
}

function openCreateModal() {
    document.getElementById('modalTitle').textContent = 'Add Budget';
    document.getElementById('budgetId').value = '';
    document.getElementById('budgetAmount').value = '';
    document.getElementById('categoryGroup').style.display = 'block';

    const select = document.getElementById('budgetCategory');
    select.innerHTML = cachedCategories.map(c =>
        `<option value="${c.categoryId}">${c.name}</option>`
    ).join('');
}

async function saveBudget() {
    const yearMonth = document.getElementById('budgetMonth').value;

    try {
        await apiPost('/budgets', {
            categoryId: parseInt(document.getElementById('budgetCategory').value),
            yearMonth: yearMonth,
            amount: parseFloat(document.getElementById('budgetAmount').value)
        });

        showToast('Budget created');
        bootstrap.Modal.getInstance(document.getElementById('budgetModal')).hide();
        await loadBudgets();
    } catch (error) {
        showToast('Failed to save budget: ' + error.message, 'danger');
    }
}

async function deleteBudget(categoryId, categoryName) {
    if (!confirm(`Remove budget for "${categoryName}" this month?`)) return;

    const yearMonth = document.getElementById('budgetMonth').value;

    try {
        const budgets = await apiGet(`/budgets?yearMonth=${yearMonth}`);
        const budget = budgets.find(b => b.categoryId === categoryId);

        if (budget) {
            await apiDelete(`/budgets/${budget.budgetId}`);
            showToast('Budget removed');
            await loadBudgets();
        }
    } catch (error) {
        showToast('Failed to delete budget', 'danger');
    }
}
