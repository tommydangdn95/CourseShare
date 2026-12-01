$(function () {
  const REGISTER_API_URL = '/api/account/register';
  const returnUrl = getQueryParameter('returnUrl');

  handleFormSubmit($('#registerForm'), async (formValues) => {
    const response = await ajaxPost(REGISTER_API_URL, { ...formValues, returnUrl }, { silent: true });
    showToastOnNextPage(response.message, 'success');
    return navigateTo(response.data.redirectUrl);
  });
});
