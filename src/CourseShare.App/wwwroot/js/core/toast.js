window.CourseShare = window.CourseShare || {};

(function (CourseShare) {
  'use strict';

  const AUTO_HIDE_DELAY_MILLISECONDS = 4000;
  const PENDING_TOAST_STORAGE_KEY = 'courseshare:pending-toast';
  const ICON_CLASS_BY_TYPE = {
    success: 'bi-check-circle',
    error: 'bi-exclamation-circle',
    info: 'bi-info-circle'
  };

  function resolveType(type) {
    return ICON_CLASS_BY_TYPE[type] ? type : 'info';
  }

  function createIcon(type) {
    const icon = document.createElement('i');
    icon.className = 'bi ' + ICON_CLASS_BY_TYPE[type];
    icon.setAttribute('aria-hidden', 'true');
    return icon;
  }

  function createMessageText(message) {
    const text = document.createElement('span');
    text.className = 'flex-grow-1';
    text.textContent = message;
    return text;
  }

  function createCloseButton() {
    const closeButton = document.createElement('button');
    closeButton.type = 'button';
    closeButton.className = 'btn-close btn-close-white';
    closeButton.setAttribute('data-bs-dismiss', 'toast');
    closeButton.setAttribute('aria-label', 'Đóng');
    return closeButton;
  }

  function createToastElement(message, type) {
    const toastElement = document.createElement('div');
    toastElement.className = 'toast cs-toast cs-toast-' + type;
    toastElement.setAttribute('role', type === 'error' ? 'alert' : 'status');

    const body = document.createElement('div');
    body.className = 'toast-body';
    body.append(createIcon(type), createMessageText(message), createCloseButton());

    toastElement.appendChild(body);
    return toastElement;
  }

  function showToast(message, type) {
    const container = document.getElementById('toast-root');
    if (!container || !message) {
      return;
    }

    const toastElement = createToastElement(message, resolveType(type));
    container.appendChild(toastElement);
    toastElement.addEventListener('hidden.bs.toast', () => toastElement.remove());
    new bootstrap.Toast(toastElement, { delay: AUTO_HIDE_DELAY_MILLISECONDS, autohide: true }).show();
  }

  function showOnNextPage(message, type) {
    try {
      sessionStorage.setItem(PENDING_TOAST_STORAGE_KEY, JSON.stringify({ message, type: type || 'success' }));
    } catch {
      return;
    }
  }

  function showServerToast() {
    const container = document.getElementById('toast-root');
    const serverMessage = container && container.getAttribute('data-initial-toast');
    if (serverMessage) {
      showToast(serverMessage, 'success');
    }
  }

  function showStoredToast() {
    try {
      const storedToast = sessionStorage.getItem(PENDING_TOAST_STORAGE_KEY);
      if (!storedToast) {
        return;
      }

      sessionStorage.removeItem(PENDING_TOAST_STORAGE_KEY);
      const { message, type } = JSON.parse(storedToast);
      showToast(message, type);
    } catch {
      sessionStorage.removeItem(PENDING_TOAST_STORAGE_KEY);
    }
  }

  function showPending() {
    showServerToast();
    showStoredToast();
  }

  CourseShare.toast = {
    show: showToast,
    showOnNextPage,
    showPending
  };
})(window.CourseShare);
