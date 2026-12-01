const ANTIFORGERY_FIELD_NAME = '__RequestVerificationToken';

function getFormFields($form) {
  return $form.find('input[name], select[name], textarea[name]')
    .toArray()
    .filter((field) => field.name !== ANTIFORGERY_FIELD_NAME && !field.disabled);
}

function readFieldValue(field) {
  if (field.type === 'number') {
    return field.value === '' ? null : Number(field.value);
  }

  if (field.type === 'password') {
    return field.value;
  }

  return field.value.trim();
}

function readCheckboxGroup(checkboxes) {
  const isSingleToggle = checkboxes.length === 1 && !checkboxes[0].hasAttribute('value');
  if (isSingleToggle) {
    return checkboxes[0].checked;
  }

  return checkboxes.filter((checkbox) => checkbox.checked).map((checkbox) => checkbox.value);
}

function serializeForm($form) {
  const values = {};
  const checkboxesByName = {};

  getFormFields($form).forEach((field) => {
    if (field.type === 'checkbox') {
      checkboxesByName[field.name] = checkboxesByName[field.name] || [];
      checkboxesByName[field.name].push(field);
      return;
    }

    if (field.type === 'radio') {
      if (field.checked) {
        values[field.name] = field.value;
      }
      return;
    }

    if (field.type === 'file') {
      return;
    }

    values[field.name] = readFieldValue(field);
  });

  Object.entries(checkboxesByName).forEach(([name, checkboxes]) => {
    values[name] = readCheckboxGroup(checkboxes);
  });

  return values;
}

function appendFormDataValue(formData, name, value) {
  if (value === null || value === undefined) {
    return;
  }

  const values = Array.isArray(value) ? value : [value];
  values.forEach((singleValue) => formData.append(name, String(singleValue)));
}

function buildFormData($form, extraValues) {
  const formData = new FormData();
  const values = Object.assign(serializeForm($form), extraValues);

  Object.entries(values).forEach(([name, value]) => appendFormDataValue(formData, name, value));

  getFormFields($form)
    .filter((field) => field.type === 'file' && field.files.length > 0)
    .forEach((field) => formData.append(field.name, field.files[0]));

  return formData;
}
