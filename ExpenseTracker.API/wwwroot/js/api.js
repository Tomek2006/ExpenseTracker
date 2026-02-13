const API_BASE = '/api';

async function apiGet(url) {
    const response = await fetch(`${API_BASE}${url}`);
    if (!response.ok) {
        throw new Error(`API error: ${response.status} ${response.statusText}`);
    }
    return await response.json();
}

async function apiPost(url, data) {
    const response = await fetch(`${API_BASE}${url}`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
    });
    if (!response.ok) {
        const errorText = await response.text();
        throw new Error(`API error: ${response.status} - ${errorText}`);
    }
    const text = await response.text();
    return text ? JSON.parse(text) : null;
}

async function apiPut(url, data) {
    const response = await fetch(`${API_BASE}${url}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
    });
    if (!response.ok) {
        const errorText = await response.text();
        throw new Error(`API error: ${response.status} - ${errorText}`);
    }
    const text = await response.text();
    return text ? JSON.parse(text) : null;
}

async function apiDelete(url) {
    const response = await fetch(`${API_BASE}${url}`, {
        method: 'DELETE'
    });
    if (!response.ok) {
        throw new Error(`API error: ${response.status} ${response.statusText}`);
    }
    return true;
}

function formatCurrency(amount) {
    return new Intl.NumberFormat('en-CA', {
        style: 'currency',
        currency: 'CAD',
        minimumFractionDigits: 2
    }).format(amount);
}

function formatDate(dateString) {
    const date = new Date(dateString + 'T00:00:00');
    return date.toLocaleDateString('en-CA', {
        year: 'numeric',
        month: 'short',
        day: 'numeric'
    });
}

function getCurrentYearMonth() {
    const now = new Date();
    const year = now.getFullYear();
    const month = String(now.getMonth() + 1).padStart(2, '0');
    return `${year}-${month}`;
}

function showToast(message, type = 'success') {
    let container = document.getElementById('toast-container');
    if (!container) {
        container = document.createElement('div');
        container.id = 'toast-container';
        container.style.cssText = 'position:fixed;top:1rem;right:1rem;z-index:9999;';
        document.body.appendChild(container);
    }

    const toast = document.createElement('div');
    toast.className = `alert alert-${type} alert-dismissible fade show`;
    toast.style.cssText = 'min-width:300px;box-shadow:0 4px 12px rgba(0,0,0,0.15);';
    toast.innerHTML = `${message}<button type="button" class="btn-close" data-bs-dismiss="alert"></button>`;
    container.appendChild(toast);

    setTimeout(() => {
        toast.classList.remove('show');
        setTimeout(() => toast.remove(), 300);
    }, 3000);
}

function renderSidebar(activePage) {
    const pages = [
        { name: 'dashboard', label: 'Dashboard', icon: 'bi-speedometer2', href: '/' },
        { name: 'transactions', label: 'Transactions', icon: 'bi-arrow-left-right', href: '/transactions.html' },
        { name: 'accounts', label: 'Accounts', icon: 'bi-bank', href: '/accounts.html' },
        { name: 'categories', label: 'Categories', icon: 'bi-tags', href: '/categories.html' },
        { name: 'budgets', label: 'Budgets', icon: 'bi-pie-chart', href: '/budgets.html' },
    ];

    const nav = pages.map(p => `
        <a href="${p.href}" class="nav-link ${p.name === activePage ? 'active' : ''}">
            <i class="bi ${p.icon}"></i>
            ${p.label}
        </a>
    `).join('');

    return `
        <div class="sidebar">
            <div class="brand">Expense Tracker</div>
            <nav>${nav}</nav>
        </div>
    `;
}
