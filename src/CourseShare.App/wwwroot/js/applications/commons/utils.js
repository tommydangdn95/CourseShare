var COURSE_STATUS = { DRAFT: 0, PUBLISHED: 1, HIDDEN: 2 };
var COURSE_LEVEL = { BEGINNER: 0, INTERMEDIATE: 1, ADVANCED: 2 };
var LEARNING_STATUS = { LEARNING: 0, COMPLETED: 1 };

var SEARCH_DEBOUNCE_MILLISECONDS = 300;
var NOTIFY_SUCCESS_MILLISECONDS = 1600;
var LOGIN_URL = '/account/login';
var LOGOUT_URL = '/account/logout';
var HTTP_STATUS_UNAUTHORIZED = 401;
var BYTES_PER_KILOBYTE = 1024;
var BYTES_PER_MEGABYTE = 1024 * 1024;
var SECONDS_PER_MINUTE = 60;
var SECONDS_PER_HOUR = 3600;
var DEFAULT_ERROR_MESSAGE = 'Đã xảy ra lỗi. Vui lòng thử lại sau.';
var NETWORK_ERROR_MESSAGE = 'Không kết nối được máy chủ. Vui lòng kiểm tra mạng rồi thử lại.';
var STATUS_ERROR_MESSAGES = {
    400: 'Yêu cầu không hợp lệ hoặc phiên làm việc đã hết hạn. Vui lòng tải lại trang.',
    403: 'Bạn không có quyền thực hiện thao tác này.',
    404: 'Không tìm thấy dữ liệu.',
    413: 'File tải lên quá lớn.',
    500: 'Máy chủ gặp sự cố. Vui lòng thử lại sau.'
};
var DIALOG_CLASSES = {
    popup: 'cs-dialog',
    actions: 'cs-dialog-actions',
    confirmButton: 'btn btn-primary',
    cancelButton: 'btn btn-outline-secondary'
};
var DANGER_DIALOG_CLASSES = $.extend({}, DIALOG_CLASSES, { confirmButton: 'btn btn-danger' });

$(function () {
    configureFormValidation();
    $(document).on('click', '.js-logout', onLogout);
});

function configureFormValidation() {
    if (!$.validator || !$.validator.unobtrusive) {
        return;
    }

    $.validator.unobtrusive.options = { errorClass: 'is-invalid' };
}

function getAntiForgeryToken() {
    return $('meta[name="csrf-token"]').attr('content') || '';
}

function buildRequestHeaders() {
    return {
        RequestVerificationToken: getAntiForgeryToken(),
        'X-Requested-With': 'XMLHttpRequest'
    };
}

function sendApiRequest(url, request, dataType = 'json', method = 'POST') {
    const isGetRequest = method.toUpperCase() === 'GET';
    const ajaxOptions = { url, type: method, dataType, traditional: true, headers: buildRequestHeaders() };

    if (isGetRequest) {
        ajaxOptions.data = removeEmptyValues(request);
    } else {
        ajaxOptions.data = JSON.stringify(request || {});
        ajaxOptions.contentType = 'application/json; charset=utf-8';
    }

    return runAjaxRequest(ajaxOptions);
}

function sendFormRequest(url, formData, abortController) {
    const ajaxOptions = {
        url,
        type: 'POST',
        data: formData,
        processData: false,
        contentType: false,
        dataType: 'json',
        timeout: 0,
        headers: buildRequestHeaders()
    };

    return runAjaxRequest(ajaxOptions, abortController);
}

function loadHtml(url, request) {
    return sendApiRequest(url, request, 'html', 'GET');
}

function runAjaxRequest(ajaxOptions, abortController) {
    return new Promise((resolve, reject) => {
        const request = $.ajax(ajaxOptions);

        if (abortController) {
            abortController.signal.onabort = () => request.abort();
        }

        request
            .done((response) => resolve(response))
            .fail((failedRequest, textStatus) => {
                if (failedRequest.status === HTTP_STATUS_UNAUTHORIZED) {
                    redirectToLogin();
                    return;
                }

                reject(createRequestError(failedRequest, textStatus));
            });
    });
}

function createRequestError(failedRequest, textStatus) {
    const responseJson = failedRequest.responseJSON || parseJsonOrNull(failedRequest.responseText);
    return {
        xhr: failedRequest,
        status: failedRequest.status,
        isAborted: textStatus === 'abort',
        message: (responseJson && responseJson.message) || defaultMessageForStatus(failedRequest.status),
        errors: (responseJson && responseJson.errors) || null
    };
}

function parseJsonOrNull(text) {
    try {
        return text ? JSON.parse(text) : null;
    } catch (parseError) {
        return null;
    }
}

function defaultMessageForStatus(status) {
    if (status === 0) {
        return NETWORK_ERROR_MESSAGE;
    }

    return STATUS_ERROR_MESSAGES[status] || DEFAULT_ERROR_MESSAGE;
}

function getErrorMessage(error) {
    return (error && error.message) || DEFAULT_ERROR_MESSAGE;
}

function removeEmptyValues(request) {
    const cleanedRequest = {};
    $.each(request || {}, (key, value) => {
        if (value !== null && value !== undefined && value !== '') {
            cleanedRequest[key] = value;
        }
    });
    return cleanedRequest;
}

function redirectToLogin() {
    const returnUrl = window.location.pathname + window.location.search;
    window.location.assign(LOGIN_URL + '?returnUrl=' + encodeURIComponent(returnUrl));
}

function addLoadingSpin($element) {
    $element.attr('aria-busy', 'true').html(
        '<div class="cs-loading-spin"><span class="spinner-border spinner-border-sm" aria-hidden="true"></span> Đang tải...</div>');
}

function notifySuccess(title, text) {
    return Swal.fire({
        icon: 'success',
        title,
        text,
        showConfirmButton: false,
        timer: NOTIFY_SUCCESS_MILLISECONDS,
        customClass: DIALOG_CLASSES,
        buttonsStyling: false
    });
}

function notifyError(title, text) {
    return Swal.fire({
        icon: 'error',
        title,
        text,
        confirmButtonText: 'Đóng',
        customClass: DIALOG_CLASSES,
        buttonsStyling: false
    });
}

async function confirmAction(title, text, confirmButtonText = 'Đồng ý', isDangerous = true) {
    const result = await Swal.fire({
        icon: 'warning',
        title,
        text,
        showCancelButton: true,
        confirmButtonText,
        cancelButtonText: 'Hủy',
        focusCancel: true,
        reverseButtons: true,
        customClass: isDangerous ? DANGER_DIALOG_CLASSES : DIALOG_CLASSES,
        buttonsStyling: false
    });

    return result.isConfirmed;
}

function showLoading(title, onCancel) {
    Swal.fire({
        title,
        text: onCancel ? 'Vui lòng không đóng trang trong lúc tải lên.' : undefined,
        allowOutsideClick: false,
        allowEscapeKey: false,
        showConfirmButton: false,
        showCancelButton: Boolean(onCancel),
        cancelButtonText: 'Hủy tải lên',
        customClass: DIALOG_CLASSES,
        buttonsStyling: false,
        didOpen: () => Swal.showLoading()
    }).then((result) => {
        if (onCancel && result.dismiss === Swal.DismissReason.cancel) {
            onCancel();
        }
    });
}

function closeLoading() {
    Swal.close();
}

function showFieldErrors($form, errors) {
    if (!errors || $.isEmptyObject(errors)) {
        return false;
    }

    const generalMessages = [];
    $.each(errors, (fieldName, message) => {
        const $message = $form.find('[data-valmsg-for="' + fieldName + '"]');
        if (fieldName === '' || $message.length === 0) {
            generalMessages.push(message);
            return;
        }

        $message.text(message).removeClass('field-validation-valid').addClass('field-validation-error');
        $form.find('[name="' + fieldName + '"]').addClass('is-invalid');
    });

    if (generalMessages.length > 0) {
        showFormAlert($form, generalMessages.join(' '));
    }

    return true;
}

function clearFieldErrors($form) {
    $form.find('[data-form-alert]').text('').prop('hidden', true);
    $form.find('[data-valmsg-for]').text('').removeClass('field-validation-error').addClass('field-validation-valid');
    $form.find('.is-invalid').removeClass('is-invalid');
}

function showFormAlert($form, message) {
    const $alert = $form.find('[data-form-alert]');
    if ($alert.length === 0) {
        notifyError('Không lưu được', message);
        return;
    }

    $alert.text(message).prop('hidden', false);
}

function focusFirstInvalidField($form) {
    $form.find('.is-invalid').first().trigger('focus');
}

async function submitAjaxForm($form, loadingTitle, abortController) {
    clearFieldErrors($form);
    if ($.fn.valid && !$form.valid()) {
        focusFirstInvalidField($form);
        return null;
    }

    showLoading(loadingTitle, abortController ? () => abortController.abort() : null);
    try {
        const response = await sendFormRequest($form.attr('action'), new FormData($form[0]), abortController);
        closeLoading();
        return response;
    } catch (error) {
        closeLoading();
        showFormRequestError($form, error);
        return null;
    }
}

function showFormRequestError($form, error) {
    if (error.isAborted) {
        return;
    }

    if (showFieldErrors($form, error.errors)) {
        focusFirstInvalidField($form);
        return;
    }

    showFormAlert($form, getErrorMessage(error));
}

async function onLogout() {
    try {
        const response = await sendApiRequest(LOGOUT_URL, {});
        window.location.assign(response.data.redirectUrl);
    } catch (error) {
        notifyError('Không đăng xuất được', getErrorMessage(error));
    }
}

function getQueryParameter(name) {
    const searchParameters = new URLSearchParams(window.location.search);
    const lowerCaseName = name.toLowerCase();
    for (const [key, value] of searchParameters) {
        if (key.toLowerCase() === lowerCaseName) {
            return value;
        }
    }

    return null;
}

function formatClock(totalSeconds) {
    const seconds = Math.max(0, Math.round(totalSeconds || 0));
    const hours = Math.floor(seconds / SECONDS_PER_HOUR);
    const minutes = Math.floor((seconds % SECONDS_PER_HOUR) / SECONDS_PER_MINUTE);
    const remainingSeconds = String(seconds % SECONDS_PER_MINUTE).padStart(2, '0');

    return hours > 0
        ? hours + ':' + String(minutes).padStart(2, '0') + ':' + remainingSeconds
        : minutes + ':' + remainingSeconds;
}

function formatFileSize(bytes) {
    const units = ['B', 'KB', 'MB', 'GB'];
    let size = Math.max(0, bytes || 0);
    let unitIndex = 0;
    while (size >= BYTES_PER_KILOBYTE && unitIndex < units.length - 1) {
        size /= BYTES_PER_KILOBYTE;
        unitIndex++;
    }

    return size.toLocaleString('vi-VN', { maximumFractionDigits: 1 }) + ' ' + units[unitIndex];
}

function getFileExtension(fileName) {
    const dotIndex = fileName.lastIndexOf('.');
    return dotIndex < 0 ? '' : fileName.substring(dotIndex).toLowerCase();
}

function validateSelectedFile(file, allowedExtensions, maximumMegabytes, unsupportedMessage) {
    if (!allowedExtensions.includes(getFileExtension(file.name))) {
        return unsupportedMessage;
    }

    if (file.size <= 0) {
        return 'File rỗng.';
    }

    if (file.size > maximumMegabytes * BYTES_PER_MEGABYTE) {
        return 'File vượt quá ' + maximumMegabytes + 'MB (file của bạn: ' + formatFileSize(file.size) + ').';
    }

    return null;
}

function showFieldError($form, fieldName, message) {
    const errors = {};
    errors[fieldName] = message;
    showFieldErrors($form, errors);
}

function clearFieldError($form, fieldName) {
    $form.find('[data-valmsg-for="' + fieldName + '"]').text('');
    $form.find('[name="' + fieldName + '"]').removeClass('is-invalid');
}

function debounce(callback, delayMilliseconds) {
    let timerId = null;
    return function (...callbackArguments) {
        clearTimeout(timerId);
        timerId = setTimeout(() => callback.apply(this, callbackArguments), delayMilliseconds);
    };
}
