(function (CourseShare) {
  'use strict';

  const CATEGORIES_URL = '/api/admin/categories';
  const SEARCH_DEBOUNCE_MILLISECONDS = 300;

  const templates = CourseShare.templates;
  const format = CourseShare.format;

  const rowsContainer = document.getElementById('categoryRows');
  const summary = document.getElementById('categorySummary');
  const searchInput = document.getElementById('categorySearch');
  const filterForm = document.getElementById('categoryFilters');
  const createButton = document.getElementById('createCategoryButton');
  const dialogElement = document.getElementById('categoryDialog');
  const dialogTitle = document.getElementById('categoryDialogTitle');
  const categoryForm = document.getElementById('categoryForm');
  const dialog = bootstrap.Modal.getOrCreateInstance(dialogElement);

  let editingCategoryId = null;

  function renderRow(category) {
    const row = templates.clone('category-row-template');
    templates.setText(row, 'display-order', category.displayOrder);
    templates.setText(row, 'name', category.name);
    templates.setText(row, 'description', category.description);
    templates.setText(row, 'slug', category.slug);
    templates.setText(row, 'course-count', format.number(category.courseCount));
    templates.setText(row, 'published-count', category.publishedCourseCount + ' đang xuất bản');
    templates.find(row, 'edit-button').addEventListener('click', () => openDialog(category));
    templates.find(row, 'delete-button').addEventListener('click', () => deleteCategory(category));
    return row;
  }

  function renderEmptyRow() {
    const row = templates.clone('empty-row-template');
    templates.setText(row, 'message', 'Không có danh mục nào phù hợp.');
    return row;
  }

  async function loadCategories() {
    rowsContainer.setAttribute('aria-busy', 'true');
    try {
      const response = await CourseShare.api.get(CATEGORIES_URL, { q: searchInput.value.trim() });
      const categories = response.data;
      summary.textContent = categories.length + ' danh mục';
      rowsContainer.replaceChildren(...(categories.length > 0 ? categories.map(renderRow) : [renderEmptyRow()]));
      rowsContainer.querySelectorAll('[data-bs-toggle="tooltip"]').forEach((element) => new bootstrap.Tooltip(element));
    } finally {
      rowsContainer.setAttribute('aria-busy', 'false');
    }
  }

  function openDialog(category) {
    editingCategoryId = category ? category.id : null;
    dialogTitle.textContent = category ? 'Sửa danh mục' : 'Thêm danh mục';
    CourseShare.formFeedback.clearErrors(categoryForm);
    categoryForm.elements.namedItem('name').value = category ? category.name : '';
    categoryForm.elements.namedItem('description').value = category ? category.description || '' : '';
    categoryForm.elements.namedItem('displayOrder').value = category ? category.displayOrder : 0;
    dialog.show();
  }

  async function saveCategory(formValues) {
    const values = { ...formValues, displayOrder: formValues.displayOrder ?? 0 };
    const response = editingCategoryId
      ? await CourseShare.api.put(CATEGORIES_URL + '/' + editingCategoryId, values, { silent: true })
      : await CourseShare.api.post(CATEGORIES_URL, values, { silent: true });

    dialog.hide();
    CourseShare.toast.show(response.message, 'success');
    await loadCategories();
  }

  async function deleteCategory(category) {
    const isConfirmed = await CourseShare.confirmDialog.open({
      title: 'Xóa danh mục?',
      message: 'Danh mục "' + category.name + '" sẽ bị xóa. Chỉ xóa được danh mục không còn khóa học nào.',
      confirmText: 'Xóa danh mục',
      isDangerous: true
    });
    if (!isConfirmed) {
      return;
    }

    try {
      const response = await CourseShare.api.delete(CATEGORIES_URL + '/' + category.id);
      CourseShare.toast.show(response.message, 'success');
      await loadCategories();
    } catch {
      return;
    }
  }

  dialogElement.addEventListener('shown.bs.modal', () => categoryForm.elements.namedItem('name').focus());
  createButton.addEventListener('click', () => openDialog(null));
  filterForm.addEventListener('submit', (submitEvent) => {
    submitEvent.preventDefault();
    loadCategories();
  });
  searchInput.addEventListener('input', CourseShare.timing.debounce(loadCategories, SEARCH_DEBOUNCE_MILLISECONDS));
  CourseShare.form.handle(categoryForm, saveCategory);

  loadCategories();
})(window.CourseShare);
