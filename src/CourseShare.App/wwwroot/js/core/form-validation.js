const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
const VALIDATION_SKIPPED_FIELD_TYPES = new Set(['checkbox', 'radio', 'hidden']);

function readFieldLabel($form, field) {
  const $label = field.id ? $form.find('label[for="' + CSS.escape(field.id) + '"]') : $();
  return $label.length > 0 ? $label.first().text().trim() : field.name;
}

function readValidatedValue(field) {
  return field.type === 'password' ? field.value : field.value.trim();
}

function isFieldEmpty(field, value) {
  return field.type === 'file' ? field.files.length === 0 : value === '';
}

function readIntegerAttribute(field, attributeName) {
  const attributeValue = parseInt($(field).attr(attributeName), 10);
  return Number.isNaN(attributeValue) ? null : attributeValue;
}

function readCustomValidationMessage(field, ruleName) {
  return $(field).attr('data-message-' + ruleName);
}

const VALIDATION_RULES = [
  {
    name: 'required',
    appliesTo: (field) => field.required,
    checksEmptyValues: true,
    isValid: (field, value) => !isFieldEmpty(field, value),
    message: (field, label) => 'Vui lòng nhập ' + label.toLowerCase() + '.'
  },
  {
    name: 'email',
    appliesTo: (field) => field.type === 'email',
    isValid: (field, value) => EMAIL_PATTERN.test(value),
    message: () => 'Email không hợp lệ.'
  },
  {
    name: 'minlength',
    appliesTo: (field) => readIntegerAttribute(field, 'minlength') !== null,
    isValid: (field, value) => value.length >= readIntegerAttribute(field, 'minlength'),
    message: (field, label) => label + ' phải có ít nhất ' + readIntegerAttribute(field, 'minlength') + ' ký tự.'
  },
  {
    name: 'maxlength',
    appliesTo: (field) => readIntegerAttribute(field, 'maxlength') !== null,
    isValid: (field, value) => value.length <= readIntegerAttribute(field, 'maxlength'),
    message: (field, label) => label + ' tối đa ' + readIntegerAttribute(field, 'maxlength') + ' ký tự.'
  },
  {
    name: 'pattern',
    appliesTo: (field) => field.hasAttribute('pattern'),
    isValid: (field, value) => new RegExp('^(?:' + $(field).attr('pattern') + ')$').test(value),
    message: (field, label) => label + ' không đúng định dạng.'
  },
  {
    name: 'match',
    appliesTo: (field) => field.hasAttribute('data-match'),
    isValid: (field, value, $form) => {
      const $otherField = $form.find('[name="' + CSS.escape($(field).attr('data-match')) + '"]');
      return $otherField.length === 0 || $otherField.val() === field.value;
    },
    message: (field, label) => label + ' không khớp.'
  }
];

function addValidationRule(rule) {
  VALIDATION_RULES.push(rule);
}

function findFailedValidationRule($form, field, value) {
  const valueIsEmpty = isFieldEmpty(field, value);

  return VALIDATION_RULES.find((rule) => {
    if (!rule.appliesTo(field)) {
      return false;
    }

    if (valueIsEmpty && !rule.checksEmptyValues) {
      return false;
    }

    return !rule.isValid(field, value, $form);
  });
}

function validateForm($form) {
  const fieldErrors = {};

  getFormFields($form)
    .filter((field) => !VALIDATION_SKIPPED_FIELD_TYPES.has(field.type))
    .forEach((field) => {
      const failedRule = findFailedValidationRule($form, field, readValidatedValue(field));
      if (!failedRule) {
        return;
      }

      const message = readCustomValidationMessage(field, failedRule.name) || failedRule.message(field, readFieldLabel($form, field));
      fieldErrors[field.name] = [message];
    });

  return fieldErrors;
}
