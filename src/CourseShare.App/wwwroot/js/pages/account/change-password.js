(function (CourseShare) {
  'use strict';

  const PASSWORD_URL = '/api/account/password';
  const PROFILE_PAGE_URL = '/account/profile';

  const changePasswordForm = document.getElementById('changePasswordForm');

  CourseShare.form.handle(changePasswordForm, async (formValues) => {
    const response = await CourseShare.api.put(PASSWORD_URL, formValues, { silent: true });
    CourseShare.toast.showOnNextPage(response.message, 'success');
    window.location.assign(PROFILE_PAGE_URL);
  });
})(window.CourseShare);
