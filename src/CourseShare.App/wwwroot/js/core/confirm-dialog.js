window.CourseShare = window.CourseShare || {};

(function (CourseShare) {
  'use strict';

  const DIALOG_ID = 'confirm-dialog';

  function open(options) {
    const dialogElement = document.getElementById(DIALOG_ID);
    const settings = Object.assign({ title: 'Xác nhận', confirmText: 'Đồng ý', isDangerous: false }, options);

    const templates = CourseShare.templates;
    templates.setText(dialogElement, 'title', settings.title);
    templates.setText(dialogElement, 'message', settings.message);

    const confirmButton = templates.find(dialogElement, 'confirm');
    confirmButton.textContent = settings.confirmText;
    confirmButton.className = 'btn ' + (settings.isDangerous ? 'btn-danger' : 'btn-primary');

    const dialog = bootstrap.Modal.getOrCreateInstance(dialogElement);

    return new Promise((resolve) => {
      let isConfirmed = false;

      function handleConfirm() {
        isConfirmed = true;
        dialog.hide();
      }

      function handleHidden() {
        confirmButton.removeEventListener('click', handleConfirm);
        dialogElement.removeEventListener('hidden.bs.modal', handleHidden);
        resolve(isConfirmed);
      }

      confirmButton.addEventListener('click', handleConfirm);
      dialogElement.addEventListener('hidden.bs.modal', handleHidden);
      dialog.show();
    });
  }

  CourseShare.confirmDialog = {
    open
  };
})(window.CourseShare);
