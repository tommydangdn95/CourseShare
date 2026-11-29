(function (CourseShare) {
  'use strict';

  const COURSES_URL = '/api/courses';
  const CATEGORIES_URL = '/api/categories';
  const SEARCH_DEBOUNCE_MILLISECONDS = 300;
  const SKELETON_CARD_COUNT = 8;
  const FILTER_NAMES = ['q', 'categoryId', 'level', 'sort'];

  const filterForm = document.getElementById('courseFilters');
  const keywordInput = document.getElementById('filterKeyword');
  const categorySelect = document.getElementById('filterCategory');
  const grid = document.getElementById('courseGrid');
  const paginationContainer = document.getElementById('coursePagination');
  const resultSummary = document.getElementById('resultSummary');

  let currentPage = 1;
  let activeRequest = null;

  function readFiltersFromUrl() {
    const parameters = new URLSearchParams(window.location.search);
    FILTER_NAMES.forEach((name) => {
      const field = filterForm.elements.namedItem(name);
      if (field && parameters.has(name)) {
        field.value = parameters.get(name);
      }
    });
    currentPage = Math.max(1, Number(parameters.get('page')) || 1);
  }

  function readFilters() {
    const filters = {};
    FILTER_NAMES.forEach((name) => {
      const value = filterForm.elements.namedItem(name).value.trim();
      if (value !== '') {
        filters[name] = value;
      }
    });
    return filters;
  }

  function updateUrl(filters) {
    const parameters = new URLSearchParams(filters);
    if (currentPage > 1) {
      parameters.set('page', String(currentPage));
    }
    const queryString = parameters.toString();
    window.history.replaceState(null, '', window.location.pathname + (queryString ? '?' + queryString : ''));
  }

  function renderSummary(pagedResult, filters) {
    if (pagedResult.totalCount === 0) {
      resultSummary.textContent = 'Không có khóa học phù hợp.';
      return;
    }

    const keywordText = filters.q ? ' cho "' + filters.q + '"' : '';
    resultSummary.textContent = CourseShare.format.number(pagedResult.totalCount) + ' khóa học' + keywordText;
  }

  async function loadCourses() {
    const filters = readFilters();
    updateUrl(filters);

    if (activeRequest) {
      activeRequest.abort();
    }
    activeRequest = new AbortController();

    CourseShare.courseCard.renderSkeleton(grid, SKELETON_CARD_COUNT);
    try {
      const response = await CourseShare.api.get(COURSES_URL, { ...filters, page: currentPage }, { signal: activeRequest.signal });
      const pagedResult = response.data;

      renderSummary(pagedResult, filters);
      CourseShare.courseCard.renderGrid(grid, pagedResult.items, {
        message: 'Không tìm thấy khóa học nào. Thử bỏ bớt bộ lọc hoặc dùng từ khóa khác.',
        actionText: 'Xem tất cả khóa học',
        actionUrl: '/courses'
      });
      CourseShare.pagination.render(paginationContainer, pagedResult, goToPage);
      CourseShare.courseCard.finishLoading(grid);
    } catch (error) {
      if (!CourseShare.isAbortError(error)) {
        grid.replaceChildren();
        CourseShare.courseCard.finishLoading(grid);
        resultSummary.textContent = 'Không tải được danh sách khóa học.';
      }
    }
  }

  function goToPage(page) {
    currentPage = page;
    loadCourses();
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  function reloadFromFirstPage() {
    currentPage = 1;
    loadCourses();
  }

  async function loadCategoryOptions() {
    try {
      const response = await CourseShare.api.get(CATEGORIES_URL, null, { silent: true });
      const selectedCategoryId = new URLSearchParams(window.location.search).get('categoryId');

      response.data.forEach((category) => {
        const option = new Option(category.name, String(category.id));
        option.selected = String(category.id) === selectedCategoryId;
        categorySelect.add(option);
      });
    } catch {
      categorySelect.disabled = true;
    }
  }

  filterForm.addEventListener('submit', (submitEvent) => {
    submitEvent.preventDefault();
    reloadFromFirstPage();
  });
  keywordInput.addEventListener('input', CourseShare.timing.debounce(reloadFromFirstPage, SEARCH_DEBOUNCE_MILLISECONDS));
  filterForm.querySelectorAll('select').forEach((select) => select.addEventListener('change', reloadFromFirstPage));

  async function initialize() {
    CourseShare.courseCard.renderSkeleton(grid, SKELETON_CARD_COUNT);
    await loadCategoryOptions();
    readFiltersFromUrl();
    await loadCourses();
  }

  initialize();
})(window.CourseShare);
