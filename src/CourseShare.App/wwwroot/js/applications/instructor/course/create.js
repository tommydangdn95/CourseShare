var COURSE_IMAGE_EXTENSIONS = ['.jpg', '.jpeg', '.png', '.webp'];

$(function () {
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
