const NAVIGATION_STARTED = Symbol('navigation-started');

function navigateTo(url) {
  window.location.assign(url);
  return NAVIGATION_STARTED;
}

function hasFieldErrors(fieldErrors) {
  return Object.keys(fieldErrors).length > 0;
}

async function submitForm($form, submitHandler, settings) {
  clearFormErrors($form);

  const clientErrors = settings.validate === false ? {} : validateForm($form);
  if (hasFieldErrors(clientErrors)) {
    showFormErrors($form, clientErrors);
    return;
  }

  setFormBusy($form, true);
  showLoadingDialog($form.attr('data-loading-message'));
  let outcome = null;
  try {
    outcome = await submitHandler(serializeForm($form), $form);
  } catch (error) {
    if (!isAbortError(error)) {
      showFormErrors($form, error && error.fieldErrors, error && error.message);
    }
  } finally {
    if (outcome !== NAVIGATION_STARTED) {
      hideLoadingDialog();
      setFormBusy($form, false);
    }
  }
}

function handleFormSubmit($form, submitHandler, options) {
  if ($form.length === 0) {
    return;
  }

  const settings = options || {};

  $form.on('input', '[name]', (inputEvent) => clearFieldError($form, inputEvent.currentTarget));

  $form.on('submit', (submitEvent) => {
    submitEvent.preventDefault();
    if (!isFormBusy($form)) {
      submitForm($form, submitHandler, settings);
    }
  });
}
