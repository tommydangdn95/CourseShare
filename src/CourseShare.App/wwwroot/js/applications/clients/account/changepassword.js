$(function () {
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
