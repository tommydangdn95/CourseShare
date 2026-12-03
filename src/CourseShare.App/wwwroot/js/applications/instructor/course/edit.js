var COURSE_IMAGE_EXTENSIONS = ['.jpg', '.jpeg', '.png', '.webp'];

$(function () {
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
