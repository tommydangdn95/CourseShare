var CHANGE_PASSWORD_RULES = {
    CurrentPassword: {
        required: true
    },
    NewPassword: {
        required: true,
        rangelength: [8, 100],
        passwordPattern: true
    },
    ConfirmNewPassword: {
        required: true,
        equalTo: '#NewPassword'
    }
};

var CHANGE_PASSWORD_MESSAGES = {
    CurrentPassword: {
        required: 'Vui lòng nhập mật khẩu hiện tại.'
    },
    NewPassword: {
        required: 'Vui lòng nhập mật khẩu mới.',
        rangelength: 'Mật khẩu phải có từ 8 đến 100 ký tự.',
        passwordPattern: 'Mật khẩu phải có chữ hoa, chữ thường và chữ số.'
    },
    ConfirmNewPassword: {
        required: 'Vui lòng nhập lại mật khẩu mới.',
        equalTo: 'Mật khẩu nhập lại không khớp.'
    }
};

$(function () {
    setupFormValidation($('#changePasswordForm'), CHANGE_PASSWORD_RULES, CHANGE_PASSWORD_MESSAGES);
    $('#changePasswordForm').on('submit', onSubmitChangePasswordForm);
});

async function onSubmitChangePasswordForm(submitEvent) {
    submitEvent.preventDefault();
    const $changePasswordForm = $(this);
    const response = await submitAjaxForm($changePasswordForm, 'Đang đổi mật khẩu...');
    if (response) {
        $changePasswordForm[0].reset();
        notifySuccess(response.message);
    }
}
