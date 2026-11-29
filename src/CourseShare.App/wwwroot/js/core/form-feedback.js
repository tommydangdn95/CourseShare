window.CourseShare = window.CourseShare || {};

(function (CourseShare) {
  'use strict';

  const FORM_LEVEL_KEY = '';

  function findErrorElement(form, fieldName) {
    return form.querySelector('[data-error-for="' + CSS.escape(fieldName) + '"]');
  }

  function findField(form, fieldName) {
    return form.querySelector('[name="' + CSS.escape(fieldName) + '"]');
  }

  function findAlert(form) {
    return form.querySelector('[data-form-alert]');
  }

  function toInputName(key) {
    return key ? key.charAt(0).toLowerCase() + key.slice(1) : FORM_LEVEL_KEY;
  }

  function markFieldInvalid(field) {
    field.classList.add('is-invalid');
    field.setAttribute('aria-invalid', 'true');
  }

  function markFieldValid(field) {
    field.classList.remove('is-invalid');
    field.removeAttribute('aria-invalid');
  }

  function clearFieldError(form, field) {
    const errorElement = findErrorElement(form, field.name);
    if (errorElement) {
      errorElement.textContent = '';
    }
    markFieldValid(field);
  }

  function clearErrors(form) {
    form.querySelectorAll('[data-error-for]').forEach((errorElement) => {
      errorElement.textContent = '';
    });
    form.querySelectorAll('.is-invalid').forEach(markFieldValid);

    const alert = findAlert(form);
    if (alert) {
      alert.textContent = '';
      alert.hidden = true;
    }
  }

  function showFormMessages(form, messages) {
    const uniqueMessages = [...new Set(messages)].join(' ');
    const alert = findAlert(form);

    if (alert) {
      alert.textContent = uniqueMessages;
      alert.hidden = false;
    } else {
      CourseShare.toast.show(uniqueMessages, 'error');
    }
  }

  function showErrors(form, fieldErrors, fallbackMessage) {
    const formLevelMessages = [];
    let firstInvalidField = null;

    Object.entries(fieldErrors || {}).forEach(([key, value]) => {
      const messages = Array.isArray(value) ? value : [value];
      const inputName = toInputName(key);
      const errorElement = inputName ? findErrorElement(form, inputName) : null;

      if (!errorElement) {
        formLevelMessages.push(...messages);
        return;
      }

      errorElement.textContent = messages.join(' ');
      const field = findField(form, inputName);
      if (field) {
        markFieldInvalid(field);
        firstInvalidField = firstInvalidField || field;
      }
    });

    if (formLevelMessages.length === 0 && !firstInvalidField && fallbackMessage) {
      formLevelMessages.push(fallbackMessage);
    }

    if (formLevelMessages.length > 0) {
      showFormMessages(form, formLevelMessages);
    }

    if (firstInvalidField) {
      firstInvalidField.focus();
    }
  }

  function addSpinner(button) {
    const spinner = document.createElement('span');
    spinner.className = 'spinner-border spinner-border-sm cs-button-spinner';
    spinner.setAttribute('aria-hidden', 'true');
    button.prepend(spinner);
  }

  function setBusy(form, isBusy) {
    form.setAttribute('aria-busy', isBusy ? 'true' : 'false');

    form.querySelectorAll('button[type="submit"], button:not([type])').forEach((button) => {
      button.disabled = isBusy;
      const spinner = button.querySelector('.cs-button-spinner');

      if (isBusy && !spinner) {
        addSpinner(button);
      } else if (!isBusy && spinner) {
        spinner.remove();
      }
    });
  }

  function isBusy(form) {
    return form.getAttribute('aria-busy') === 'true';
  }

  CourseShare.formFeedback = {
    clearErrors,
    clearFieldError,
    showErrors,
    setBusy,
    isBusy
  };
})(window.CourseShare);
