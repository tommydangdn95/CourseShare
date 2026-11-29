window.CourseShare = window.CourseShare || {};

(function (CourseShare) {
  'use strict';

  function clone(templateId) {
    const template = document.getElementById(templateId);
    if (!template) {
      throw new Error('Missing template: ' + templateId);
    }

    return template.content.firstElementChild.cloneNode(true);
  }

  function findAll(root, fieldName) {
    const matches = Array.from(root.querySelectorAll('[data-field="' + fieldName + '"]'));
    if (root.matches && root.matches('[data-field="' + fieldName + '"]')) {
      matches.unshift(root);
    }
    return matches;
  }

  function find(root, fieldName) {
    return findAll(root, fieldName)[0] || null;
  }

  function setText(root, fieldName, text) {
    findAll(root, fieldName).forEach((element) => {
      element.textContent = text === null || text === undefined ? '' : String(text);
    });
  }

  function setAttribute(root, fieldName, attributeName, value) {
    findAll(root, fieldName).forEach((element) => {
      if (value === null || value === undefined || value === false) {
        element.removeAttribute(attributeName);
      } else {
        element.setAttribute(attributeName, value === true ? '' : String(value));
      }
    });
  }

  function setVisible(root, fieldName, isVisible) {
    findAll(root, fieldName).forEach((element) => {
      element.hidden = !isVisible;
    });
  }

  function replaceChildren(container, children) {
    container.replaceChildren(...children);
  }

  CourseShare.templates = {
    clone,
    find,
    findAll,
    setText,
    setAttribute,
    setVisible,
    replaceChildren
  };
})(window.CourseShare);
