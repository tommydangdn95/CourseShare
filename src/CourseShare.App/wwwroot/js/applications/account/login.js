$(function () {
    $('#loginForm').on('submit', onSubmitLoginForm);
});

async function onSubmitLoginForm(submitEvent) {
    submitEvent.preventDefault();
    const response = await submitAjaxForm($(this), 'Đang đăng nhập...');
    if (response) {
        window.location.assign(response.data.redirectUrl);
    }
}
