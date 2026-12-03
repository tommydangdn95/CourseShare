var REGISTER_RULES = {
    FullName: {
        required: true,
        maxlength: 100
    },
    Email: {
        required: true,
        email: true,
        maxlength: 256
    },
    Password: {
        required: true,
        rangelength: [8, 100],
        passwordPattern: true
    },
    ConfirmPassword: {
        required: true,
        equalTo: '#Password'
    }
};

var REGISTER_MESSAGES = {
    FullName: {
        required: 'Vui lòng nhập họ tên.',
        maxlength: 'Họ tên tối đa 100 ký tự.'
    },
    Email: {
        required: 'Vui lòng nhập email.',
        email: 'Email không hợp lệ.',
        maxlength: 'Email tối đa 256 ký tự.'
    },
    Password: {
        required: 'Vui lòng nhập mật khẩu.',
        rangelength: 'Mật khẩu phải có từ 8 đến 100 ký tự.',
        passwordPattern: 'Mật khẩu phải có chữ hoa, chữ thường và chữ số.'
    },
    ConfirmPassword: {
        required: 'Vui lòng nhập lại mật khẩu.',
        equalTo: 'Mật khẩu nhập lại không khớp.'
    }
};

$(function () {
    setupFormValidation($('#registerForm'), REGISTER_RULES, REGISTER_MESSAGES);
    $('#registerForm').on('submit', onSubmitRegisterForm);
});

async function onSubmitRegisterForm(submitEvent) {
    submitEvent.preventDefault();
    const response = await submitAjaxForm($(this), 'Đang tạo tài khoản...');
    if (response) {
        await notifySuccess(response.message);
        window.location.assign(response.data.redirectUrl);
    }
}
