(function (CourseShare) {
  'use strict';

  const LOGIN_URL = '/api/account/login';

  const loginForm = document.getElementById('loginForm');
  const returnUrl = new URLSearchParams(window.location.search).get('returnUrl');

  CourseShare.form.handle(loginForm, async (formValues) => {
    const response = await CourseShare.api.post(LOGIN_URL, { ...formValues, returnUrl }, { silent: true });
    window.location.assign(response.data.redirectUrl);
  });
})(window.CourseShare);
