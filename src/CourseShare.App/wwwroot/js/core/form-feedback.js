const FORM_LEVEL_ERROR_KEY = '';

function findErrorElement($form, fieldName) {
  return $form.find('[data-error-for="' + CSS.escape(fieldName) + '"]');
}

function findNamedField($form, fieldName) {
  return $form.find('[name="' + CSS.escape(fieldName) + '"]').first();
}

function toInputName(key) {
  return key ? key.charAt(0).toLowerCase() + key.slice(1) : FORM_LEVEL_ERROR_KEY;
}

function markFieldInvalid($field) {
  $field.addClass('is-invalid').attr('aria-invalid', 'true');
}

function markFieldValid($field) {
  $field.removeClass('is-invalid').removeAttr('aria-invalid');
}

function clearFieldError($form, field) {
  findErrorElement($form, field.name).text('');
  markFieldValid($(field));
}

function clearFormErrors($form) {
  $form.find('[data-error-for]').text('');
  markFieldValid($form.find('.is-invalid'));
  $form.find('[data-form-alert]').text('').prop('hidden', true);
}

function showFormLevelMessages($form, messages) {
  const uniqueMessages = [...new Set(messages)].join(' ');
  const $alert = $form.find('[data-form-alert]');

  if ($alert.length > 0) {
    $alert.text(uniqueMessages).prop('hidden', false);
  } else {
    showToast(uniqueMessages, 'error');
  }
}

function showFormErrors($form, fieldErrors, fallbackMessage) {
  const formLevelMessages = [];
  let $firstInvalidField = null;

  Object.entries(fieldErrors || {}).forEach(([key, value]) => {
    const messages = Array.isArray(value) ? value : [value];
    const inputName = toInputName(key);
    const $errorElement = inputName ? findErrorElement($form, inputName) : $();

    if ($errorElement.length === 0) {
      formLevelMessages.push(...messages);
      return;
    }

    $errorElement.text(messages.join(' '));
    const $field = findNamedField($form, inputName);
    if ($field.length > 0) {
      markFieldInvalid($field);
      $firstInvalidField = $firstInvalidField || $field;
    }
  });

  if (formLevelMessages.length === 0 && !$firstInvalidField && fallbackMessage) {
    formLevelMessages.push(fallbackMessage);
  }

  if (formLevelMessages.length > 0) {
    showFormLevelMessages($form, formLevelMessages);
  }

  if ($firstInvalidField) {
    $firstInvalidField.trigger('focus');
  }
}

function setFormBusy($form, isBusy) {
  $form.attr('aria-busy', isBusy ? 'true' : 'false');
  $form.find('button[type="submit"], button:not([type])').prop('disabled', isBusy);
}

function isFormBusy($form) {
  return $form.attr('aria-busy') === 'true';
}
