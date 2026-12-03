var CATEGORY_BASE_URL = '/admin/category';

var CATEGORY_RULES = {
    Name: {
        required: true,
        maxlength: 100
    },
    Description: {
        maxlength: 500
    },
    DisplayOrder: {
        required: true,
        digits: true,
        min: 0,
        max: 9999
    }
};

var CATEGORY_MESSAGES = {
    Name: {
        required: 'Vui lòng nhập tên danh mục.',
        maxlength: 'Tên danh mục tối đa 100 ký tự.'
    },
    Description: {
        maxlength: 'Mô tả tối đa 500 ký tự.'
    },
    DisplayOrder: {
        required: 'Vui lòng nhập thứ tự hiển thị.',
        digits: 'Thứ tự hiển thị phải là số nguyên không âm.',
        min: 'Thứ tự hiển thị từ 0 đến 9999.',
        max: 'Thứ tự hiển thị từ 0 đến 9999.'
    }
};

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
        setupFormValidation($modalContent.find('form'), CATEGORY_RULES, CATEGORY_MESSAGES);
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
