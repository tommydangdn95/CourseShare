var PROFILE_IMAGE_EXTENSIONS = ['.jpg', '.jpeg', '.png', '.webp'];

var PROFILE_RULES = {
    FullName: {
        required: true,
        maxlength: 100
    },
    Bio: {
        maxlength: 1000
    }
};

var PROFILE_MESSAGES = {
    FullName: {
        required: 'Vui lòng nhập họ tên.',
        maxlength: 'Họ tên tối đa 100 ký tự.'
    },
    Bio: {
        maxlength: 'Giới thiệu tối đa 1000 ký tự.'
    }
};

$(function () {
    setupFormValidation($('#profileForm'), PROFILE_RULES, PROFILE_MESSAGES);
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
