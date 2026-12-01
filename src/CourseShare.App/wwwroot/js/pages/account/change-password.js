$(function () {
  const PASSWORD_API_URL = '/api/account/password';
  const PROFILE_PAGE_URL = '/account/profile';

  handleFormSubmit($('#changePasswordForm'), async (formValues) => {
    const response = await ajaxPut(PASSWORD_API_URL, formValues, { silent: true });
    showToastOnNextPage(response.message, 'success');
    return navigateTo(PROFILE_PAGE_URL);
  });
});
