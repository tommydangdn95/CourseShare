window.CourseShare = window.CourseShare || {};

(function (CourseShare) {
  'use strict';

  const formFeedback = CourseShare.formFeedback;

  function clearErrorWhenFieldChanges(form) {
    form.addEventListener('input', (inputEvent) => {
      const field = inputEvent.target;
      if (field && field.name) {
        formFeedback.clearFieldError(form, field);
      }
    });
  }

  function hasErrors(fieldErrors) {
    return Object.keys(fieldErrors).length > 0;
  }

  async function submit(form, submitHandler, settings) {
    formFeedback.clearErrors(form);

    const clientErrors = settings.validate === false ? {} : CourseShare.formValidation.validate(form);
    if (hasErrors(clientErrors)) {
      formFeedback.showErrors(form, clientErrors);
      return;
    }

    formFeedback.setBusy(form, true);
    try {
      await submitHandler(CourseShare.formData.serialize(form), form);
    } catch (error) {
      if (!CourseShare.isAbortError(error)) {
        formFeedback.showErrors(form, error && error.fieldErrors, error && error.message);
      }
    } finally {
      formFeedback.setBusy(form, false);
    }
  }

  function handle(form, submitHandler, options) {
    if (!form) {
      return;
    }

    const settings = options || {};
    clearErrorWhenFieldChanges(form);

    form.addEventListener('submit', (submitEvent) => {
      submitEvent.preventDefault();
      if (!formFeedback.isBusy(form)) {
        submit(form, submitHandler, settings);
      }
    });
  }

  CourseShare.form = {
    handle
  };
})(window.CourseShare);
