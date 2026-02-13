document.addEventListener('DOMContentLoaded', () => {
    document.getElementById('sidebar-container').innerHTML = renderSidebar('categories');
    loadCategories();
});

async function loadCategories() {
    try {
        const categories = await apiGet('/categories');
        const expense = categories.filter(c => c.type === 'EXPENSE');
        const income = categories.filter(c => c.type === 'INCOME');
        renderCategoryList('expenseCategories', expense);
        renderCategoryList('incomeCategories', income);
    } catch (error) {
        console.error('Failed to load categories:', error);
        showToast('Failed to load categories', 'danger');
    }
}

function renderCategoryList(containerId, categories) {
    const container = document.getElementById(containerId);

    if (categories.length === 0) {
        container.innerHTML = '<div class="empty-state">No categories yet</div>';
        return;
    }

    container.innerHTML = categories.map(c => `
        <div class="d-flex justify-content-between align-items-center p-2 border-bottom">
            <div class="d-flex align-items-center">
                <span class="category-dot" style="background-color: ${c.color}"></span>
                <span class="fw-bold">${c.name}</span>
            </div>
            <div>
                <button class="btn btn-sm btn-outline-primary me-1" onclick="openEditModal(${c.categoryId})">
                    <i class="bi bi-pencil"></i>
                </button>
                <button class="btn btn-sm btn-outline-danger" onclick="deleteCategory(${c.categoryId}, '${c.name}')">
                    <i class="bi bi-archive"></i>
                </button>
            </div>
        </div>
    `).join('');
}

function openCreateModal() {
    document.getElementById('modalTitle').textContent = 'Add Category';
    document.getElementById('categoryId').value = '';
    document.getElementById('categoryName').value = '';
    document.getElementById('categoryType').value = 'EXPENSE';
    document.getElementById('categoryColor').value = '#6B7280';
    document.getElementById('typeGroup').style.display = 'block';
}

async function openEditModal(categoryId) {
    try {
        const category = await apiGet(`/categories/${categoryId}`);
        document.getElementById('modalTitle').textContent = 'Edit Category';
        document.getElementById('categoryId').value = category.categoryId;
        document.getElementById('categoryName').value = category.name;
        document.getElementById('categoryType').value = category.type;
        document.getElementById('categoryColor').value = category.color;
        document.getElementById('typeGroup').style.display = 'none';

        const modal = new bootstrap.Modal(document.getElementById('categoryModal'));
        modal.show();
    } catch (error) {
        showToast('Failed to load category', 'danger');
    }
}

async function saveCategory() {
    const categoryId = document.getElementById('categoryId').value;

    try {
        if (categoryId) {
            await apiPut(`/categories/${categoryId}`, {
                name: document.getElementById('categoryName').value,
                color: document.getElementById('categoryColor').value
            });
            showToast('Category updated');
        } else {
            await apiPost('/categories', {
                name: document.getElementById('categoryName').value,
                type: document.getElementById('categoryType').value,
                color: document.getElementById('categoryColor').value
            });
            showToast('Category created');
        }

        bootstrap.Modal.getInstance(document.getElementById('categoryModal')).hide();
        await loadCategories();
    } catch (error) {
        showToast('Failed to save category: ' + error.message, 'danger');
    }
}

async function deleteCategory(categoryId, name) {
    if (!confirm(`Archive category "${name}"?`)) return;

    try {
        await apiDelete(`/categories/${categoryId}`);
        showToast('Category archived');
        await loadCategories();
    } catch (error) {
        showToast('Failed to archive category', 'danger');
    }
}
