var COURSE_IMAGE_EXTENSIONS = ['.jpg', '.jpeg', '.png', '.webp'];

var CREATE_COURSE_RULES = {
    Title: {
        required: true,
        maxlength: 200
    },
    CategoryId: {
        required: true
    },
    Level: {
        required: true
    },
    ShortDescription: {
        required: true,
        maxlength: 500
    },
    Description: {
        maxlength: 10000
    }
};

var CREATE_COURSE_MESSAGES = {
    Title: {
        required: 'Vui lòng nhập tên khóa học.',
        maxlength: 'Tên khóa học tối đa 200 ký tự.'
    },
    CategoryId: {
        required: 'Vui lòng chọn danh mục.'
    },
    Level: {
        required: 'Vui lòng chọn trình độ.'
    },
    ShortDescription: {
        required: 'Vui lòng nhập mô tả ngắn.',
        maxlength: 'Mô tả ngắn tối đa 500 ký tự.'
    },
    Description: {
        maxlength: 'Mô tả chi tiết tối đa 10000 ký tự.'
    }
};

$(function () {
    setupFormValidation($('#createCourseForm'), CREATE_COURSE_RULES, CREATE_COURSE_MESSAGES);
    $('#createCourseForm').on('submit', onSubmitCreateCourse);
    $('#Thumbnail').on('change', onChangeCourseThumbnail);
});

async function onSubmitCreateCourse(submitEvent) {
    submitEvent.preventDefault();
    const response = await submitAjaxForm($(this), 'Đang tạo khóa học...');
    if (response) {
        await notifySuccess(response.message);
        window.location.assign(response.data.redirectUrl);
    }
}

function onChangeCourseThumbnail() {
    const $courseForm = $('#createCourseForm');
    const $thumbnailInput = $(this);
    const file = this.files[0];
    clearFieldError($courseForm, 'Thumbnail');

    if (!file) {
        return;
    }

    const errorMessage = validateSelectedFile(file, COURSE_IMAGE_EXTENSIONS, Number($thumbnailInput.data('maxMegabytes')),
        'Chỉ hỗ trợ ảnh JPG, PNG hoặc WebP.');
    if (errorMessage) {
        $thumbnailInput.val('');
        showFieldError($courseForm, 'Thumbnail', errorMessage);
        return;
    }

    const $thumbnailPreview = $('#thumbnailPreview');
    const previousUrl = $thumbnailPreview.data('objectUrl');
    if (previousUrl) {
        URL.revokeObjectURL(previousUrl);
    }

    const objectUrl = URL.createObjectURL(file);
    $thumbnailPreview.data('objectUrl', objectUrl).attr('src', objectUrl).prop('hidden', false);
    $('#thumbnailPlaceholder').prop('hidden', true);
}
