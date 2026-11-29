(function (CourseShare) {
  'use strict';

  const REGISTER_URL = '/api/account/register';

  const registerForm = document.getElementById('registerForm');
  const returnUrl = new URLSearchParams(window.location.search).get('returnUrl');

  CourseShare.form.handle(registerForm, async (formValues) => {
    const response = await CourseShare.api.post(REGISTER_URL, { ...formValues, returnUrl }, { silent: true });
    CourseShare.toast.showOnNextPage(response.message, 'success');
    window.location.assign(response.data.redirectUrl);
  });
})(window.CourseShare);
