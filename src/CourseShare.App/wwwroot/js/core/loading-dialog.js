const LOADING_DIALOG_SELECTOR = '#loading-dialog';
const LOADING_DIALOG_DEFAULT_MESSAGE = 'Đang xử lý, vui lòng chờ...';
const LOADING_OPEN_BODY_CLASS = 'cs-loading-open';

let loadingDialogPreviousFocus = null;
let loadingDialogCancelHandler = null;

function showLoadingDialog(message) {
  const $dialog = $(LOADING_DIALOG_SELECTOR);
  if ($dialog.prop('hidden')) {
    loadingDialogPreviousFocus = document.activeElement;
  }

  $dialog.find('[data-loading-message]').text(message || LOADING_DIALOG_DEFAULT_MESSAGE);
  $dialog.find('[data-loading-cancel]').prop('hidden', true);
  loadingDialogCancelHandler = null;
  $dialog.prop('hidden', false);
  $('body').addClass(LOADING_OPEN_BODY_CLASS);
  $dialog.find('[data-loading-box]').trigger('focus');
}

function allowLoadingCancel(handler) {
  loadingDialogCancelHandler = handler;
  $(LOADING_DIALOG_SELECTOR).find('[data-loading-cancel]').prop('hidden', false);
}

function hideLoadingDialog() {
  $(LOADING_DIALOG_SELECTOR).prop('hidden', true);
  loadingDialogCancelHandler = null;
  $('body').removeClass(LOADING_OPEN_BODY_CLASS);

  if (loadingDialogPreviousFocus && typeof loadingDialogPreviousFocus.focus === 'function') {
    loadingDialogPreviousFocus.focus();
  }
  loadingDialogPreviousFocus = null;
}

$(function () {
  $(LOADING_DIALOG_SELECTOR).on('click', '[data-loading-cancel]', () => {
    if (loadingDialogCancelHandler) {
      loadingDialogCancelHandler();
    }
  });
});
