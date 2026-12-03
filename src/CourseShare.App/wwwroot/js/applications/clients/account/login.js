var LOGIN_RULES = {
    Email: {
        required: true,
        email: true
    },
    Password: {
        required: true
    }
};

var LOGIN_MESSAGES = {
    Email: {
        required: 'Vui lòng nhập email.',
        email: 'Email không hợp lệ.'
    },
    Password: {
        required: 'Vui lòng nhập mật khẩu.'
    }
};

$(function () {
    setupFormValidation($('#loginForm'), LOGIN_RULES, LOGIN_MESSAGES);
    $('#loginForm').on('submit', onSubmitLoginForm);
});

async function onSubmitLoginForm(submitEvent) {
    submitEvent.preventDefault();
    const response = await submitAjaxForm($(this), 'Đang đăng nhập...');
    if (response) {
        window.location.assign(response.data.redirectUrl);
    }
}
