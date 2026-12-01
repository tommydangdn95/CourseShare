const TOAST_AUTO_HIDE_MILLISECONDS = 4000;
const PENDING_TOAST_STORAGE_KEY = 'courseshare:pending-toast';
const TOAST_ICON_CLASS_BY_TYPE = {
  success: 'bi-check-circle',
  error: 'bi-exclamation-circle',
  info: 'bi-info-circle'
};

function resolveToastType(type) {
  return TOAST_ICON_CLASS_BY_TYPE[type] ? type : 'info';
}

function createToastElement(message, toastType) {
  const $icon = $('<i>', { class: 'bi ' + TOAST_ICON_CLASS_BY_TYPE[toastType], 'aria-hidden': 'true' });
  const $text = $('<span>', { class: 'flex-grow-1' }).text(message);
  const $closeButton = $('<button>', {
    type: 'button',
    class: 'btn-close btn-close-white',
    'data-bs-dismiss': 'toast',
    'aria-label': 'Đóng'
  });
  const $body = $('<div>', { class: 'toast-body' }).append($icon, $text, $closeButton);

  return $('<div>', {
    class: 'toast cs-toast cs-toast-' + toastType,
    role: toastType === 'error' ? 'alert' : 'status'
  }).append($body);
}

function showToast(message, type) {
  const $container = $('#toast-root');
  if ($container.length === 0 || !message) {
    return;
  }

  const $toast = createToastElement(message, resolveToastType(type));
  $container.append($toast);
  $toast.on('hidden.bs.toast', () => $toast.remove());
  bootstrap.Toast.getOrCreateInstance($toast[0], { delay: TOAST_AUTO_HIDE_MILLISECONDS, autohide: true }).show();
}

function showToastOnNextPage(message, type) {
  try {
    sessionStorage.setItem(PENDING_TOAST_STORAGE_KEY, JSON.stringify({ message, type: type || 'success' }));
  } catch {
    return;
  }
}

function showServerToast() {
  const serverMessage = $('#toast-root').attr('data-initial-toast');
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

function showPendingToasts() {
  showServerToast();
  showStoredToast();
}
