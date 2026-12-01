$(function () {
  const CATEGORIES_API_URL = '/api/admin/categories';
  const TABLE_FRAGMENT_URL = '/fragments/admin/categories';
  const SEARCH_DEBOUNCE_MILLISECONDS = 300;

  const $tableContainer = $('#categoryTable');
  const $searchInput = $('#categorySearch');
  const $dialogElement = $('#categoryDialog');
  const $categoryForm = $('#categoryForm');
  const categoryDialog = bootstrap.Modal.getOrCreateInstance($dialogElement[0]);

  let editingCategoryId = null;

  function loadCategories() {
    return loadFragment($tableContainer, TABLE_FRAGMENT_URL, { q: $searchInput.val().trim() });
  }

  function fillCategoryForm(category) {
    $categoryForm.find('[name="name"]').val(category ? category.name : '');
    $categoryForm.find('[name="description"]').val(category ? category.description || '' : '');
    $categoryForm.find('[name="displayOrder"]').val(category ? category.displayOrder : 0);
  }

  function openCategoryDialog(category) {
    editingCategoryId = category ? category.id : null;
    $('#categoryDialogTitle').text(category ? 'Sửa danh mục' : 'Thêm danh mục');
    clearFormErrors($categoryForm);
    fillCategoryForm(category);
    categoryDialog.show();
  }

  async function editCategory($button) {
    const response = await ajaxGet(CATEGORIES_API_URL + '/' + $button.data('categoryId'));
    openCategoryDialog(response.data);
  }

  async function saveCategory(formValues) {
    const values = { ...formValues, displayOrder: formValues.displayOrder ?? 0 };
    const response = editingCategoryId
      ? await ajaxPut(CATEGORIES_API_URL + '/' + editingCategoryId, values, { silent: true })
      : await ajaxPost(CATEGORIES_API_URL, values, { silent: true });

    categoryDialog.hide();
    showToast(response.message, 'success');
    await loadCategories();
  }

  async function deleteCategory($button) {
    const isConfirmed = await openConfirmDialog({
      title: 'Xóa danh mục?',
      message: 'Danh mục "' + $button.attr('data-category-name') + '" sẽ bị xóa. Chỉ xóa được danh mục không còn khóa học nào.',
      confirmText: 'Xóa danh mục',
      isDangerous: true
    });
    if (!isConfirmed) {
      return;
    }

    try {
      const response = await ajaxDelete(CATEGORIES_API_URL + '/' + $button.data('categoryId'));
      showToast(response.message, 'success');
      await loadCategories();
    } catch {
      return;
    }
  }

  onFragmentAction($tableContainer, 'edit-category', editCategory);
  onFragmentAction($tableContainer, 'delete-category', deleteCategory);
  $dialogElement.on('shown.bs.modal', () => $categoryForm.find('[name="name"]').trigger('focus'));
  $('#createCategoryButton').on('click', () => openCategoryDialog(null));
  $('#categoryFilters').on('submit', (submitEvent) => {
    submitEvent.preventDefault();
    loadCategories();
  });
  $searchInput.on('input', debounce(loadCategories, SEARCH_DEBOUNCE_MILLISECONDS));
  handleFormSubmit($categoryForm, saveCategory);

  loadCategories();
});
