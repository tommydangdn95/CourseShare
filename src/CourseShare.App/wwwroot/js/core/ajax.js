window.CourseShare = window.CourseShare || {};

(function (CourseShare) {
  'use strict';

  const METHODS_WITHOUT_BODY = new Set(['GET', 'HEAD']);
  const DEFAULT_TIMEOUT_MILLISECONDS = 30000;
  const NETWORK_FAILURE_STATUS = 0;
  const LOGIN_URL = '/account/login';

  const DEFAULT_MESSAGE_BY_STATUS = {
    0: 'Không kết nối được máy chủ. Vui lòng kiểm tra mạng rồi thử lại.',
    400: 'Yêu cầu không hợp lệ. Vui lòng tải lại trang rồi thử lại.',
    403: 'Bạn không có quyền thực hiện thao tác này.',
    404: 'Không tìm thấy dữ liệu.',
    409: 'Dữ liệu đã thay đổi. Vui lòng tải lại trang.',
    413: 'File quá lớn.'
  };
  const FALLBACK_MESSAGE = 'Đã xảy ra lỗi. Vui lòng thử lại.';
  const TIMEOUT_MESSAGE = 'Máy chủ phản hồi quá lâu. Vui lòng thử lại.';
  const ABORTED_MESSAGE = 'Đã hủy';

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
    const tokenElement = document.querySelector('meta[name="csrf-token"]');
    return tokenElement ? tokenElement.getAttribute('content') || '' : '';
  }

  function appendQueryString(url, queryValues) {
    const parameters = new URLSearchParams();

    Object.entries(queryValues).forEach(([name, value]) => {
      if (value === null || value === undefined || value === '') {
        return;
      }

      const values = Array.isArray(value) ? value : [value];
      values.forEach((singleValue) => parameters.append(name, singleValue));
    });

    const queryString = parameters.toString();
    if (!queryString) {
      return url;
    }

    return url + (url.includes('?') ? '&' : '?') + queryString;
  }

  function buildRequestParts(url, method, data) {
    const headers = {};

    if (data === undefined || data === null) {
      return { url, body: null, headers };
    }

    if (METHODS_WITHOUT_BODY.has(method)) {
      return { url: appendQueryString(url, data), body: null, headers };
    }

    if (data instanceof FormData) {
      return { url, body: data, headers };
    }

    headers['Content-Type'] = 'application/json; charset=utf-8';
    return { url, body: JSON.stringify(data), headers };
  }

  function buildHeaders(method, responseType, contentHeaders, customHeaders) {
    const headers = {
      'X-Requested-With': 'XMLHttpRequest',
      Accept: responseType === 'html' ? 'text/html' : 'application/json'
    };

    if (!METHODS_WITHOUT_BODY.has(method)) {
      headers.RequestVerificationToken = readAntiforgeryToken();
    }

    return Object.assign(headers, contentHeaders, customHeaders);
  }

  function parseJsonResponse(request) {
    const contentType = request.getResponseHeader('Content-Type') || '';
    if (!contentType.includes('application/json') || !request.responseText) {
      return null;
    }

    try {
      return JSON.parse(request.responseText);
    } catch {
      return null;
    }
  }

  function isSuccessfulStatus(status) {
    return status >= 200 && status < 300;
  }

  function redirectToLogin() {
    const returnUrl = window.location.pathname + window.location.search;
    window.location.assign(LOGIN_URL + '?returnUrl=' + encodeURIComponent(returnUrl));
  }

  function createAbortError() {
    return new DOMException(ABORTED_MESSAGE, 'AbortError');
  }

  function attachUploadProgress(request, onUploadProgress) {
    if (typeof onUploadProgress !== 'function') {
      return;
    }

    request.upload.addEventListener('progress', (progressEvent) => {
      if (!progressEvent.lengthComputable) {
        return;
      }

      onUploadProgress({
        loaded: progressEvent.loaded,
        total: progressEvent.total,
        percent: Math.round((progressEvent.loaded / progressEvent.total) * 100)
      });
    });
  }

  function ajax(url, options) {
    const settings = options || {};
    const method = (settings.method || 'GET').toUpperCase();
    const responseType = settings.responseType || 'json';

    return new Promise((resolve, reject) => {
      if (settings.signal && settings.signal.aborted) {
        reject(createAbortError());
        return;
      }

      const requestParts = buildRequestParts(url, method, settings.data);
      const headers = buildHeaders(method, responseType, requestParts.headers, settings.headers);
      const request = new XMLHttpRequest();

      request.open(method, requestParts.url, true);
      request.timeout = settings.timeout ?? DEFAULT_TIMEOUT_MILLISECONDS;
      Object.entries(headers).forEach(([name, value]) => request.setRequestHeader(name, value));
      attachUploadProgress(request, settings.onUploadProgress);

      function rejectWithError(status, payload) {
        const message = (payload && payload.message) || DEFAULT_MESSAGE_BY_STATUS[status] || FALLBACK_MESSAGE;
        if (!settings.silent) {
          CourseShare.toast.show(message, 'error');
        }
        reject(new AjaxError(message, status, payload));
      }

      function handleLoad() {
        if (request.status === 401) {
          redirectToLogin();
          return;
        }

        if (responseType === 'html') {
          if (isSuccessfulStatus(request.status)) {
            resolve(request.responseText);
          } else {
            rejectWithError(request.status, parseJsonResponse(request));
          }
          return;
        }

        const payload = parseJsonResponse(request);
        const reportsFailure = payload !== null && payload.success === false;
        if (isSuccessfulStatus(request.status) && !reportsFailure) {
          resolve(payload || { success: true });
        } else {
          rejectWithError(request.status, payload);
        }
      }

      request.addEventListener('load', handleLoad);
      request.addEventListener('error', () => rejectWithError(NETWORK_FAILURE_STATUS, null));
      request.addEventListener('timeout', () => rejectWithError(NETWORK_FAILURE_STATUS, { message: TIMEOUT_MESSAGE }));
      request.addEventListener('abort', () => reject(createAbortError()));

      if (settings.signal) {
        settings.signal.addEventListener('abort', () => request.abort(), { once: true });
      }

      request.send(requestParts.body);
    });
  }

  function createShortcut(method) {
    return (url, data, options) => ajax(url, Object.assign({}, options, { method, data }));
  }

  function isAbortError(error) {
    return Boolean(error) && error.name === 'AbortError';
  }

  CourseShare.AjaxError = AjaxError;
  CourseShare.ajax = ajax;
  CourseShare.isAbortError = isAbortError;
  CourseShare.api = {
    get: createShortcut('GET'),
    post: createShortcut('POST'),
    put: createShortcut('PUT'),
    delete: createShortcut('DELETE'),
    html: (url, queryValues, options) =>
      ajax(url, Object.assign({}, options, { method: 'GET', data: queryValues, responseType: 'html' }))
  };
})(window.CourseShare);
