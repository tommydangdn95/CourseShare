$(function () {
  const LOGIN_API_URL = '/api/account/login';
  const returnUrl = getQueryParameter('returnUrl');

  handleFormSubmit($('#loginForm'), async (formValues) => {
    const response = await ajaxPost(LOGIN_API_URL, { ...formValues, returnUrl }, { silent: true });
    return navigateTo(response.data.redirectUrl);
  });
});
