const CONFIRM_DIALOG_SELECTOR = '#confirm-dialog';
const CONFIRM_DIALOG_EVENT_NAMESPACE = '.confirmDialog';

function openConfirmDialog(options) {
  const $dialog = $(CONFIRM_DIALOG_SELECTOR);
  const settings = Object.assign({ title: 'Xác nhận', confirmText: 'Đồng ý', isDangerous: false }, options);

  $dialog.find('[data-confirm-title]').text(settings.title);
  $dialog.find('[data-confirm-message]').text(settings.message);

  const $confirmButton = $dialog.find('[data-confirm-accept]');
  $confirmButton
    .text(settings.confirmText)
    .attr('class', 'btn ' + (settings.isDangerous ? 'btn-danger' : 'btn-primary'));

  const modal = bootstrap.Modal.getOrCreateInstance($dialog[0]);

  return new Promise((resolve) => {
    let isConfirmed = false;

    $confirmButton.on('click' + CONFIRM_DIALOG_EVENT_NAMESPACE, () => {
      isConfirmed = true;
      modal.hide();
    });

    $dialog.one('hidden.bs.modal', () => {
      $confirmButton.off(CONFIRM_DIALOG_EVENT_NAMESPACE);
      resolve(isConfirmed);
    });

    modal.show();
  });
}
