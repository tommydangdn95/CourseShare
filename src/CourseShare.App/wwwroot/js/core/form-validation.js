window.CourseShare = window.CourseShare || {};

(function (CourseShare) {
  'use strict';

  const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  const SKIPPED_FIELD_TYPES = new Set(['checkbox', 'radio', 'hidden']);

  function readLabel(form, field) {
    const label = field.id ? form.querySelector('label[for="' + CSS.escape(field.id) + '"]') : null;
    return label ? label.textContent.trim() : field.name;
  }

  function readValue(field) {
    return field.type === 'password' ? field.value : field.value.trim();
  }

  function isEmpty(field, value) {
    return field.type === 'file' ? field.files.length === 0 : value === '';
  }

  function readIntegerAttribute(field, attributeName) {
    const attributeValue = parseInt(field.getAttribute(attributeName), 10);
    return Number.isNaN(attributeValue) ? null : attributeValue;
  }

  function customMessage(field, ruleName) {
    return field.getAttribute('data-message-' + ruleName);
  }

  const rules = [
    {
      name: 'required',
      appliesTo: (field) => field.required,
      checksEmptyValues: true,
      isValid: (field, value) => !isEmpty(field, value),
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
      isValid: (field, value) => new RegExp('^(?:' + field.getAttribute('pattern') + ')$').test(value),
      message: (field, label) => label + ' không đúng định dạng.'
    },
    {
      name: 'match',
      appliesTo: (field) => field.hasAttribute('data-match'),
      isValid: (field, value, form) => {
        const otherField = form.querySelector('[name="' + CSS.escape(field.getAttribute('data-match')) + '"]');
        return !otherField || otherField.value === field.value;
      },
      message: (field, label) => label + ' không khớp.'
    }
  ];

  function addRule(rule) {
    rules.push(rule);
  }

  function firstFailedRule(form, field, value) {
    const valueIsEmpty = isEmpty(field, value);

    return rules.find((rule) => {
      if (!rule.appliesTo(field)) {
        return false;
      }

      if (valueIsEmpty && !rule.checksEmptyValues) {
        return false;
      }

      return !rule.isValid(field, value, form);
    });
  }

  function validate(form) {
    const fieldErrors = {};

    CourseShare.formData.getFields(form)
      .filter((field) => !SKIPPED_FIELD_TYPES.has(field.type))
      .forEach((field) => {
        const failedRule = firstFailedRule(form, field, readValue(field));
        if (!failedRule) {
          return;
        }

        const message = customMessage(field, failedRule.name) || failedRule.message(field, readLabel(form, field));
        fieldErrors[field.name] = [message];
      });

    return fieldErrors;
  }

  CourseShare.formValidation = {
    addRule,
    validate
  };
})(window.CourseShare);
