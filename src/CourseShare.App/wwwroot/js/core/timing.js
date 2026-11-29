window.CourseShare = window.CourseShare || {};

(function (CourseShare) {
  'use strict';

  function debounce(callback, delayMilliseconds) {
    let timerId = null;

    return function (...callbackArguments) {
      window.clearTimeout(timerId);
      timerId = window.setTimeout(() => callback.apply(this, callbackArguments), delayMilliseconds);
    };
  }

  CourseShare.timing = {
    debounce
  };
})(window.CourseShare);
