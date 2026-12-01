const AJAX_METHODS_WITHOUT_BODY = ['GET', 'HEAD'];
const AJAX_DEFAULT_TIMEOUT_MILLISECONDS = 30000;
const AJAX_UNAUTHORIZED_STATUS = 401;
const AJAX_NETWORK_FAILURE_STATUS = 0;
const LOGIN_PAGE_URL = '/account/login';
const AJAX_DEFAULT_MESSAGE_BY_STATUS = {
  0: 'Không kết nối được máy chủ. Vui lòng kiểm tra mạng rồi thử lại.',
  400: 'Yêu cầu không hợp lệ. Vui lòng tải lại trang rồi thử lại.',
  403: 'Bạn không có quyền thực hiện thao tác này.',
  404: 'Không tìm thấy dữ liệu.',
  409: 'Dữ liệu đã thay đổi. Vui lòng tải lại trang.',
  413: 'File quá lớn.'
};
const AJAX_FALLBACK_MESSAGE = 'Đã xảy ra lỗi. Vui lòng thử lại.';
const AJAX_TIMEOUT_MESSAGE = 'Máy chủ phản hồi quá lâu. Vui lòng thử lại.';
const AJAX_ABORTED_MESSAGE = 'Đã hủy';

class AjaxError extends Error {
  constructor(message, status, payload) {
    super(message);
    this.name = 'AjaxError';
    this.status = status;
    this.payload = payload || null;
    this.fieldErrors = (payload && payload.errors) || {};
  }
}

function readAntiforgeryToken() {
  return $('meta[name="csrf-token"]').attr('content') || '';
}

function isAbortError(error) {
  return Boolean(error) && error.name === 'AbortError';
}

function createAbortError() {
  return new DOMException(AJAX_ABORTED_MESSAGE, 'AbortError');
}

function redirectToLogin() {
  const returnUrl = window.location.pathname + window.location.search;
  window.location.assign(LOGIN_PAGE_URL + '?returnUrl=' + encodeURIComponent(returnUrl));
}

function removeEmptyQueryValues(queryValues) {
  const filledValues = {};
  Object.entries(queryValues).forEach(([name, value]) => {
    if (value !== null && value !== undefined && value !== '') {
      filledValues[name] = value;
    }
  });
  return filledValues;
}

function readJsonPayload(failedRequest) {
  if (failedRequest.responseJSON) {
    return failedRequest.responseJSON;
  }

  const contentType = failedRequest.getResponseHeader('Content-Type') || '';
  if (!contentType.includes('application/json') || !failedRequest.responseText) {
    return null;
  }

  try {
    return JSON.parse(failedRequest.responseText);
  } catch {
    return null;
  }
}

function createAjaxError(status, payload, isSilent) {
  const message = (payload && payload.message) || AJAX_DEFAULT_MESSAGE_BY_STATUS[status] || AJAX_FALLBACK_MESSAGE;
  if (!isSilent) {
    showToast(message, 'error');
  }
  return new AjaxError(message, status, payload);
}

function buildAjaxSettings(url, method, settings) {
  const ajaxSettings = {
    url,
    method,
    timeout: settings.timeout ?? AJAX_DEFAULT_TIMEOUT_MILLISECONDS,
    dataType: settings.responseType === 'html' ? 'html' : 'json',
    headers: { 'X-Requested-With': 'XMLHttpRequest' },
    traditional: true
  };

  const hasBody = !AJAX_METHODS_WITHOUT_BODY.includes(method);
  if (hasBody) {
    ajaxSettings.headers.RequestVerificationToken = readAntiforgeryToken();
  }

  if (settings.data === undefined || settings.data === null) {
    return ajaxSettings;
  }

  if (!hasBody) {
    ajaxSettings.data = removeEmptyQueryValues(settings.data);
  } else if (settings.data instanceof FormData) {
    ajaxSettings.data = settings.data;
    ajaxSettings.processData = false;
    ajaxSettings.contentType = false;
  } else {
    ajaxSettings.data = JSON.stringify(settings.data);
    ajaxSettings.contentType = 'application/json; charset=utf-8';
  }

  return ajaxSettings;
}

function sendAjax(url, options) {
  const settings = options || {};
  const method = (settings.method || 'GET').toUpperCase();

  return new Promise((resolve, reject) => {
    if (settings.signal && settings.signal.aborted) {
      reject(createAbortError());
      return;
    }

    const request = $.ajax(buildAjaxSettings(url, method, settings));
    if (settings.signal) {
      settings.signal.addEventListener('abort', () => request.abort(), { once: true });
    }

    request.done((payload) => {
      if (payload && payload.success === false) {
        reject(createAjaxError(request.status, payload, settings.silent));
        return;
      }
      resolve(payload ?? { success: true });
    });

    request.fail((failedRequest, textStatus) => {
      if (textStatus === 'abort') {
        reject(createAbortError());
        return;
      }

      if (failedRequest.status === AJAX_UNAUTHORIZED_STATUS) {
        redirectToLogin();
        return;
      }

      const payload = textStatus === 'timeout' ? { message: AJAX_TIMEOUT_MESSAGE } : readJsonPayload(failedRequest);
      const status = textStatus === 'timeout' ? AJAX_NETWORK_FAILURE_STATUS : failedRequest.status;
      reject(createAjaxError(status, payload, settings.silent));
    });
  });
}

function ajaxGet(url, queryValues, options) {
  return sendAjax(url, { ...options, method: 'GET', data: queryValues });
}

function ajaxPost(url, data, options) {
  return sendAjax(url, { ...options, method: 'POST', data });
}

function ajaxPut(url, data, options) {
  return sendAjax(url, { ...options, method: 'PUT', data });
}

function ajaxDelete(url, data, options) {
  return sendAjax(url, { ...options, method: 'DELETE', data });
}

function ajaxHtml(url, queryValues, options) {
  return sendAjax(url, { ...options, method: 'GET', data: queryValues, responseType: 'html' });
}
