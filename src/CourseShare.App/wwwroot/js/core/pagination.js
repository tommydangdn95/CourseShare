window.CourseShare = window.CourseShare || {};

(function (CourseShare) {
  'use strict';

  const VISIBLE_PAGE_RADIUS = 2;

  function createPageButton(label, page, options) {
    const item = document.createElement('li');
    item.className = 'page-item' + (options.isActive ? ' active' : '') + (options.isDisabled ? ' disabled' : '');

    const button = document.createElement('button');
    button.type = 'button';
    button.className = 'page-link';
    button.textContent = label;
    button.dataset.page = String(page);
    button.disabled = Boolean(options.isDisabled);
    if (options.ariaLabel) {
      button.setAttribute('aria-label', options.ariaLabel);
    }
    if (options.isActive) {
      button.setAttribute('aria-current', 'page');
    }

    item.appendChild(button);
    return item;
  }

  function pageNumbers(currentPage, totalPages) {
    const firstPage = Math.max(1, currentPage - VISIBLE_PAGE_RADIUS);
    const lastPage = Math.min(totalPages, currentPage + VISIBLE_PAGE_RADIUS);
    return Array.from({ length: lastPage - firstPage + 1 }, (unused, index) => firstPage + index);
  }

  function render(container, pagedResult, onPageChange) {
    const totalPages = pagedResult.totalPages;
    if (totalPages <= 1) {
      container.replaceChildren();
      return;
    }

    const currentPage = pagedResult.page;
    const list = document.createElement('ul');
    list.className = 'pagination cs-pagination';

    list.appendChild(createPageButton('‹', currentPage - 1, { isDisabled: currentPage <= 1, ariaLabel: 'Trang trước' }));
    pageNumbers(currentPage, totalPages).forEach((page) => {
      list.appendChild(createPageButton(String(page), page, { isActive: page === currentPage, ariaLabel: 'Trang ' + page }));
    });
    list.appendChild(createPageButton('›', currentPage + 1, { isDisabled: currentPage >= totalPages, ariaLabel: 'Trang sau' }));

    list.addEventListener('click', (clickEvent) => {
      const button = clickEvent.target.closest('button[data-page]');
      if (button && !button.disabled) {
        onPageChange(Number(button.dataset.page));
      }
    });

    const navigation = document.createElement('nav');
    navigation.setAttribute('aria-label', 'Phân trang');
    navigation.appendChild(list);
    container.replaceChildren(navigation);
  }

  CourseShare.pagination = {
    render
  };
})(window.CourseShare);
