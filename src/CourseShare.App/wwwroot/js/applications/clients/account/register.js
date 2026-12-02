$(function () {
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
