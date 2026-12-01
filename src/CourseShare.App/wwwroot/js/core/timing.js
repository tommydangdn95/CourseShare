function debounce(callback, delayMilliseconds) {
  let timerId = null;

  return (...callbackArguments) => {
    window.clearTimeout(timerId);
    timerId = window.setTimeout(() => callback(...callbackArguments), delayMilliseconds);
  };
}
