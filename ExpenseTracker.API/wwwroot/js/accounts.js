// =============================================================================
// accounts.js — Logic for the accounts management page
// =============================================================================

document.addEventListener('DOMContentLoaded', () => {
    document.getElementById('sidebar-container').innerHTML = renderSidebar('accounts');
    loadAccounts();
});

// -------------------------------------------------------------------------
// loadAccounts() — Fetches and displays all accounts
// -------------------------------------------------------------------------
async function loadAccounts() {
    try {
        const accounts = await apiGet('/accounts');
        renderAccounts(accounts);
    } catch (error) {
        console.error('Failed to load accounts:', error);
        showToast('Failed to load accounts', 'danger');
    }
}

// -------------------------------------------------------------------------
// renderAccounts() — Builds the HTML table rows from account data
// -------------------------------------------------------------------------
function renderAccounts(accounts) {
    const tbody = document.getElementById('accountsBody');

    if (!accounts || accounts.length === 0) {
        tbody.innerHTML = '<tr><td colspan="5" class="empty-state">No accounts yet. Click "Add Account" to create one.</td></tr>';
        return;
    }

    tbody.innerHTML = accounts.map(a => `
        <tr>
            <td class="fw-bold">${a.name}</td>
            <td><span class="badge bg-secondary">${a.type}</span></td>
            <td>${a.currencyCode} ${a.currencySymbol || ''}</td>
            <td class="text-end">${formatCurrency(a.openingBalance)}</td>
            <td class="text-center">
                <button class="btn btn-sm btn-outline-primary me-1" onclick="openEditModal(${a.accountId})">
                    <i class="bi bi-pencil"></i>
                </button>
                <button class="btn btn-sm btn-outline-danger" onclick="deleteAccount(${a.accountId}, '${a.name}')">
                    <i class="bi bi-archive"></i>
                </button>
            </td>
        </tr>
    `).join('');
}

// -------------------------------------------------------------------------
// Modal functions — Create and Edit
// -------------------------------------------------------------------------
function openCreateModal() {
    document.getElementById('modalTitle').textContent = 'Add Account';
    document.getElementById('accountId').value = '';
    document.getElementById('accountName').value = '';
    document.getElementById('accountType').value = 'CHECKING';
    document.getElementById('accountCurrency').value = 'CAD';
    document.getElementById('accountBalance').value = '0.00';
    // Show currency field (hidden during edit since it can't be changed)
    document.getElementById('currencyGroup').style.display = 'block';
}

async function openEditModal(accountId) {
    try {
        const account = await apiGet(`/accounts/${accountId}`);

        document.getElementById('modalTitle').textContent = 'Edit Account';
        document.getElementById('accountId').value = account.accountId;
        document.getElementById('accountName').value = account.name;
        document.getElementById('accountType').value = account.type;
        document.getElementById('accountCurrency').value = account.currencyCode;
        document.getElementById('accountBalance').value = account.openingBalance;
        // Hide currency field during edit (can't change currency on existing account)
        document.getElementById('currencyGroup').style.display = 'none';

        const modal = new bootstrap.Modal(document.getElementById('accountModal'));
        modal.show();
    } catch (error) {
        showToast('Failed to load account', 'danger');
    }
}

// -------------------------------------------------------------------------
// saveAccount() — Creates or updates an account
// -------------------------------------------------------------------------
async function saveAccount() {
    const accountId = document.getElementById('accountId').value;

    try {
        if (accountId) {
            // Update existing
            await apiPut(`/accounts/${accountId}`, {
                name: document.getElementById('accountName').value,
                type: document.getElementById('accountType').value,
                openingBalance: parseFloat(document.getElementById('accountBalance').value)
            });
            showToast('Account updated');
        } else {
            // Create new
            await apiPost('/accounts', {
                name: document.getElementById('accountName').value,
                type: document.getElementById('accountType').value,
                currencyCode: document.getElementById('accountCurrency').value,
                openingBalance: parseFloat(document.getElementById('accountBalance').value)
            });
            showToast('Account created');
        }

        bootstrap.Modal.getInstance(document.getElementById('accountModal')).hide();
        await loadAccounts();
    } catch (error) {
        showToast('Failed to save account: ' + error.message, 'danger');
    }
}

// -------------------------------------------------------------------------
// deleteAccount() — Archives an account after confirmation
// -------------------------------------------------------------------------
async function deleteAccount(accountId, name) {
    if (!confirm(`Archive account "${name}"? It will be hidden but data is preserved.`)) return;

    try {
        await apiDelete(`/accounts/${accountId}`);
        showToast('Account archived');
        await loadAccounts();
    } catch (error) {
        showToast('Failed to archive account', 'danger');
    }
}
