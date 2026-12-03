var CATEGORY_BASE_URL = '/admin/category';

let currentCategoryPage = 1;

$(function () {
    getListCategory();

    $('#categoryFilter').on('submit', onSearchCategory);
    $('#categoryFilter').on('click', '.js-clear-filter', onClearCategoryFilter);

    $('#listCategory').on('click', '[data-page]', function () {
        getListCategory(Number($(this).data('page')));
    });
    $('#listCategory').on('click', '.js-edit-category', function () {
        onShowCategoryForm(CATEGORY_BASE_URL + '/edit/' + $(this).data('categoryId'));
    });
    $('#listCategory').on('click', '.js-delete-category', function () {
        onDeleteCategory($(this).data('categoryId'), $(this).data('categoryName'));
    });

    $('.js-create-category').on('click', function () {
        onShowCategoryForm(CATEGORY_BASE_URL + '/create');
    });
    $('#categoryModal').on('submit', '#createCategoryForm', onSubmitCategoryForm);
    $('#categoryModal').on('submit', '#editCategoryForm', onSubmitCategoryForm);
});

function onSearchCategory(submitEvent) {
    submitEvent.preventDefault();
    getListCategory(1);
}

async function getListCategory(page = 1) {
    currentCategoryPage = page;
    const $listCategory = $('#listCategory');
    addLoadingSpin($listCategory);

    try {
        const request = { Keyword: $('#categoryKeyword').val(), Page: page };
        $listCategory.html(await loadHtml(CATEGORY_BASE_URL + '/getlist', request));
    } catch (error) {
        $listCategory.empty();
        notifyError('Không tải được danh mục', getErrorMessage(error));
    }
}

async function onShowCategoryForm(formUrl) {
    try {
        const $modalContent = $('#categoryModal .modal-content');
        $modalContent.html(await loadHtml(formUrl));
        $.validator.unobtrusive.parse($modalContent.find('form'));
        bootstrap.Modal.getOrCreateInstance('#categoryModal').show();
    } catch (error) {
        notifyError('Không mở được biểu mẫu', getErrorMessage(error));
    }
}

async function onSubmitCategoryForm(submitEvent) {
    submitEvent.preventDefault();
    const response = await submitAjaxForm($(this), 'Đang lưu danh mục...');
    if (!response) {
        return;
    }

    bootstrap.Modal.getOrCreateInstance('#categoryModal').hide();
    notifySuccess(response.message);
    await getListCategory(currentCategoryPage);
}

async function onDeleteCategory(categoryId, categoryName) {
    const isConfirmed = await confirmAction('Xóa danh mục?', 'Danh mục "' + categoryName + '" sẽ bị xóa.', 'Xóa');
    if (!isConfirmed) {
        return;
    }

    try {
        const response = await sendApiRequest(CATEGORY_BASE_URL + '/delete', { CategoryId: categoryId });
        notifySuccess(response.message);
        await getListCategory(currentCategoryPage);
    } catch (error) {
        notifyError('Không xóa được danh mục', getErrorMessage(error));
    }
}

function onClearCategoryFilter() {
    resetFilterForm($('#categoryFilter'));
    getListCategory(1);
}
