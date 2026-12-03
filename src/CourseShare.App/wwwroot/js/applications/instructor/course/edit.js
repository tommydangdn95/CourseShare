var COURSE_IMAGE_EXTENSIONS = ['.jpg', '.jpeg', '.png', '.webp'];

var EDIT_COURSE_RULES = {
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

var EDIT_COURSE_MESSAGES = {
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
    setupFormValidation($('#editCourseForm'), EDIT_COURSE_RULES, EDIT_COURSE_MESSAGES);
    $('#editCourseForm').on('submit', onSubmitEditCourse);
    $('#Thumbnail').on('change', onChangeCourseThumbnail);
    $('#courseActions').on('click', '.js-update-course-status', function () {
        onUpdateCourseStatus($(this).data('courseId'), $(this).data('courseTitle'), Number($(this).data('status')));
    });
    $('#courseActions').on('click', '.js-delete-course', function () {
        onDeleteCourse($(this).data('courseId'), $(this).data('courseTitle'));
    });
});

async function onSubmitEditCourse(submitEvent) {
    submitEvent.preventDefault();
    const response = await submitAjaxForm($(this), 'Đang lưu khóa học...');
    if (response) {
        await notifySuccess(response.message);
        window.location.assign(response.data.redirectUrl);
    }
}

async function onUpdateCourseStatus(courseId, courseTitle, status) {
    const response = await updateCourseStatus(courseId, courseTitle, status);
    if (response) {
        await notifySuccess(response.message);
        window.location.reload();
    }
}

async function onDeleteCourse(courseId, courseTitle) {
    const response = await deleteCourse(courseId, courseTitle);
    if (response) {
        await notifySuccess(response.message);
        window.location.assign(COURSE_BASE_URL);
    }
}

function onChangeCourseThumbnail() {
    const $courseForm = $('#editCourseForm');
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
