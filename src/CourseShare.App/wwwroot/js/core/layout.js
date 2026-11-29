window.CourseShare = window.CourseShare || {};

(function (CourseShare) {
  'use strict';

  const LOGOUT_URL = '/api/account/logout';
  const HOME_URL = '/';

  async function logout(button) {
    button.disabled = true;
    try {
      const response = await CourseShare.api.post(LOGOUT_URL);
      window.location.assign(response.data.redirectUrl || HOME_URL);
    } catch {
      button.disabled = false;
    }
  }

  function initializeTooltips() {
    document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach((element) => new bootstrap.Tooltip(element));
  }

  function initializeLogoutButtons() {
    document.addEventListener('click', (clickEvent) => {
      const logoutButton = clickEvent.target.closest('[data-action="logout"]');
      if (!logoutButton) {
        return;
      }

      clickEvent.preventDefault();
      logout(logoutButton);
    });
  }

  document.addEventListener('DOMContentLoaded', () => {
    CourseShare.toast.showPending();
    initializeTooltips();
    initializeLogoutButtons();
  });
})(window.CourseShare);
