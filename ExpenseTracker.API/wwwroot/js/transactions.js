let cachedAccounts = [];
let cachedCategories = [];
let cachedMerchants = [];

document.addEventListener('DOMContentLoaded', async () => {
    document.getElementById('sidebar-container').innerHTML = renderSidebar('transactions');

    const now = new Date();
    const year = now.getFullYear();
    const month = String(now.getMonth() + 1).padStart(2, '0');
    document.getElementById('filterStartDate').value = `${year}-${month}-01`;
    const lastDay = new Date(year, now.getMonth() + 1, 0).getDate();
    document.getElementById('filterEndDate').value = `${year}-${month}-${String(lastDay).padStart(2, '0')}`;

    await loadDropdowns();
    await loadTransactions();
});

async function loadDropdowns() {
    try {
        [cachedAccounts, cachedCategories, cachedMerchants] = await Promise.all([
            apiGet('/accounts'),
            apiGet('/categories'),
            apiGet('/merchants')
        ]);

        const filterAccount = document.getElementById('filterAccount');
        cachedAccounts.forEach(a => {
            filterAccount.innerHTML += `<option value="${a.accountId}">${a.name}</option>`;
        });

        const filterCategory = document.getElementById('filterCategory');
        cachedCategories.forEach(c => {
            filterCategory.innerHTML += `<option value="${c.categoryId}">${c.name}</option>`;
        });
    } catch (error) {
        console.error('Failed to load dropdowns:', error);
    }
}

async function loadTransactions() {
    const params = new URLSearchParams();

    const accountId = document.getElementById('filterAccount').value;
    const categoryId = document.getElementById('filterCategory').value;
    const type = document.getElementById('filterType').value;
    const startDate = document.getElementById('filterStartDate').value;
    const endDate = document.getElementById('filterEndDate').value;

    if (accountId) params.append('accountId', accountId);
    if (categoryId) params.append('categoryId', categoryId);
    if (type) params.append('type', type);
    if (startDate) params.append('startDate', startDate);
    if (endDate) params.append('endDate', endDate);

    const queryString = params.toString() ? `?${params.toString()}` : '';

    try {
        const transactions = await apiGet(`/transactions${queryString}`);
        renderTransactions(transactions);
    } catch (error) {
        console.error('Failed to load transactions:', error);
        showToast('Failed to load transactions', 'danger');
    }
}

function renderTransactions(transactions) {
    const tbody = document.getElementById('transactionsBody');

    if (!transactions || transactions.length === 0) {
        tbody.innerHTML = '<tr><td colspan="9" class="empty-state">No transactions found</td></tr>';
        return;
    }

    tbody.innerHTML = transactions.map(t => {
        const badgeClass = t.type === 'INCOME' ? 'badge-income'
                         : t.type === 'EXPENSE' ? 'badge-expense'
                         : 'badge-transfer';
        const tags = t.tags && t.tags.length > 0 ? t.tags.join(', ') : '';

        return `
            <tr>
                <td>${formatDate(t.occurredAt)}</td>
                <td><span class="badge ${badgeClass}">${t.type}</span></td>
                <td>${t.categoryName || ''}</td>
                <td>${t.merchantName || ''}</td>
                <td>${t.memo || ''}</td>
                <td>${t.accountName}</td>
                <td><small class="text-muted">${tags}</small></td>
                <td class="text-end fw-bold ${t.amount >= 0 ? 'text-income' : 'text-expense'}">
                    ${formatCurrency(t.amount)}
                </td>
                <td class="text-center">
                    <button class="btn btn-sm btn-outline-primary me-1" onclick="openEditModal(${t.transactionId})">
                        <i class="bi bi-pencil"></i>
                    </button>
                    <button class="btn btn-sm btn-outline-danger" onclick="deleteTransaction(${t.transactionId})">
                        <i class="bi bi-trash"></i>
                    </button>
                </td>
            </tr>
        `;
    }).join('');
}

function clearFilters() {
    document.getElementById('filterAccount').value = '';
    document.getElementById('filterCategory').value = '';
    document.getElementById('filterType').value = '';
    document.getElementById('filterStartDate').value = '';
    document.getElementById('filterEndDate').value = '';
    loadTransactions();
}

function populateModalDropdowns(selectedType) {
    const accountSelect = document.getElementById('txnAccount');
    accountSelect.innerHTML = cachedAccounts.map(a =>
        `<option value="${a.accountId}">${a.name}</option>`
    ).join('');

    const categorySelect = document.getElementById('txnCategory');
    const filteredCategories = selectedType === 'TRANSFER'
        ? cachedCategories
        : cachedCategories.filter(c => c.type === selectedType);

    categorySelect.innerHTML = '<option value="">-- None --</option>' +
        filteredCategories.map(c =>
            `<option value="${c.categoryId}">${c.name}</option>`
        ).join('');

    const merchantSelect = document.getElementById('txnMerchant');
    merchantSelect.innerHTML = '<option value="">-- None --</option>' +
        cachedMerchants.map(m =>
            `<option value="${m.merchantId}">${m.name}</option>`
        ).join('');
}

function onTypeChange() {
    const type = document.getElementById('txnType').value;
    populateModalDropdowns(type);
}

function openCreateModal() {
    document.getElementById('modalTitle').textContent = 'Add Transaction';
    document.getElementById('txnId').value = '';
    document.getElementById('txnType').value = 'EXPENSE';
    document.getElementById('txnAmount').value = '';
    document.getElementById('txnDate').value = new Date().toISOString().split('T')[0];
    document.getElementById('txnMemo').value = '';
    document.getElementById('txnPending').checked = false;
    populateModalDropdowns('EXPENSE');
}

async function openEditModal(transactionId) {
    try {
        const t = await apiGet(`/transactions/${transactionId}`);

        document.getElementById('modalTitle').textContent = 'Edit Transaction';
        document.getElementById('txnId').value = t.transactionId;
        document.getElementById('txnType').value = t.type;
        document.getElementById('txnAmount').value = Math.abs(t.amount);
        document.getElementById('txnDate').value = t.occurredAt;
        document.getElementById('txnMemo').value = t.memo || '';
        document.getElementById('txnPending').checked = t.isPending;

        populateModalDropdowns(t.type);
        document.getElementById('txnAccount').value = t.accountId;
        if (t.categoryId) document.getElementById('txnCategory').value = t.categoryId;
        if (t.merchantId) document.getElementById('txnMerchant').value = t.merchantId;

        const modal = new bootstrap.Modal(document.getElementById('transactionModal'));
        modal.show();
    } catch (error) {
        showToast('Failed to load transaction', 'danger');
    }
}

async function saveTransaction() {
    const txnId = document.getElementById('txnId').value;
    const categoryValue = document.getElementById('txnCategory').value;
    const merchantValue = document.getElementById('txnMerchant').value;

    const data = {
        accountId: parseInt(document.getElementById('txnAccount').value),
        categoryId: categoryValue ? parseInt(categoryValue) : null,
        merchantId: merchantValue ? parseInt(merchantValue) : null,
        occurredAt: document.getElementById('txnDate').value,
        amount: parseFloat(document.getElementById('txnAmount').value),
        memo: document.getElementById('txnMemo').value || null,
        type: document.getElementById('txnType').value,
        isPending: document.getElementById('txnPending').checked,
        tagIds: []
    };

    try {
        if (txnId) {
            await apiPut(`/transactions/${txnId}`, data);
            showToast('Transaction updated');
        } else {
            await apiPost('/transactions', data);
            showToast('Transaction created');
        }

        bootstrap.Modal.getInstance(document.getElementById('transactionModal')).hide();
        await loadTransactions();
    } catch (error) {
        showToast('Failed to save transaction: ' + error.message, 'danger');
    }
}

async function deleteTransaction(transactionId) {
    if (!confirm('Are you sure you want to delete this transaction?')) return;

    try {
        await apiDelete(`/transactions/${transactionId}`);
        showToast('Transaction deleted');
        await loadTransactions();
    } catch (error) {
        showToast('Failed to delete transaction', 'danger');
    }
}
