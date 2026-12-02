var PROFILE_IMAGE_EXTENSIONS = ['.jpg', '.jpeg', '.png', '.webp'];

$(function () {
    $('#profileForm').on('submit', onSubmitProfileForm);
    $('#Avatar').on('change', onChangeProfileAvatar);
});

async function onSubmitProfileForm(submitEvent) {
    submitEvent.preventDefault();
    const response = await submitAjaxForm($(this), 'Đang lưu hồ sơ...');
    if (response) {
        await notifySuccess(response.message);
        window.location.assign(response.data.redirectUrl);
    }
}

function onChangeProfileAvatar() {
    const $profileForm = $('#profileForm');
    const $avatarInput = $(this);
    const file = this.files[0];
    clearFieldError($profileForm, 'Avatar');

    if (!file) {
        return;
    }

    const errorMessage = validateSelectedFile(file, PROFILE_IMAGE_EXTENSIONS, Number($avatarInput.data('maxMegabytes')),
        'Chỉ hỗ trợ ảnh JPG, PNG hoặc WebP.');
    if (errorMessage) {
        $avatarInput.val('');
        showFieldError($profileForm, 'Avatar', errorMessage);
        return;
    }

    showProfileAvatarPreview(file);
}

function showProfileAvatarPreview(file) {
    const $avatarPreview = $('#avatarPreview');
    const previousUrl = $avatarPreview.data('objectUrl');
    if (previousUrl) {
        URL.revokeObjectURL(previousUrl);
    }

    const objectUrl = URL.createObjectURL(file);
    $avatarPreview.data('objectUrl', objectUrl).attr('src', objectUrl).prop('hidden', false);
    $('#avatarInitials').prop('hidden', true);
}
