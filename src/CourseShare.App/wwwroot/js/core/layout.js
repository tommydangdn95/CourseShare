const LOGOUT_API_URL = '/api/account/logout';
const HOME_PAGE_URL = '/';

async function logout($button) {
  $button.prop('disabled', true);
  try {
    const response = await ajaxPost(LOGOUT_API_URL);
    window.location.assign(response.data.redirectUrl || HOME_PAGE_URL);
  } catch {
    $button.prop('disabled', false);
  }
}

$(function () {
  showPendingToasts();
  initializeTooltips($(document));

  $(document).on('click', '[data-action="logout"]', (clickEvent) => {
    clickEvent.preventDefault();
    logout($(clickEvent.currentTarget));
  });
});
