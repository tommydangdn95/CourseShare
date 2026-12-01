$(function () {
  const RESULTS_FRAGMENT_URL = '/fragments/courses';
  const CATEGORIES_API_URL = '/api/categories';
  const SEARCH_DEBOUNCE_MILLISECONDS = 300;
  const FILTER_NAMES = ['q', 'categoryId', 'level', 'sort'];

  const $filterForm = $('#courseFilters');
  const $categorySelect = $('#filterCategory');
  const $resultsContainer = $('#courseResults');
  const $skeleton = $('#courseResultsSkeleton');

  let currentPage = 1;
  let activeRequest = null;

  function filterField(name) {
    return $filterForm.find('[name="' + name + '"]');
  }

  function readFiltersFromUrl() {
    FILTER_NAMES.forEach((name) => {
      const value = getQueryParameter(name);
      if (value !== null) {
        filterField(name).val(value);
      }
    });
    currentPage = Math.max(1, Number(getQueryParameter('page')) || 1);
  }

  function readCourseFilters() {
    const filters = {};
    FILTER_NAMES.forEach((name) => {
      const value = (filterField(name).val() || '').trim();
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

  function showSkeleton(isVisible) {
    $skeleton.prop('hidden', !isVisible);
    $resultsContainer.prop('hidden', isVisible);
  }

  async function loadCourses() {
    const filters = readCourseFilters();
    updateUrl(filters);

    if (activeRequest) {
      activeRequest.abort();
    }
    activeRequest = new AbortController();

    showSkeleton(true);
    try {
      await loadFragment($resultsContainer, RESULTS_FRAGMENT_URL, { ...filters, page: currentPage },
        { signal: activeRequest.signal });
      showSkeleton(false);
    } catch (error) {
      if (!isAbortError(error)) {
        showSkeleton(false);
      }
    }
  }

  function reloadFromFirstPage() {
    currentPage = 1;
    loadCourses();
  }

  async function loadCategoryOptions() {
    try {
      const response = await ajaxGet(CATEGORIES_API_URL, null, { silent: true });
      response.data.forEach((category) => {
        $categorySelect.append($('<option>', { value: String(category.id) }).text(category.name));
      });
    } catch {
      $categorySelect.prop('disabled', true);
    }
  }

  onFragmentAction($resultsContainer, 'go-to-page', ($button) => {
    currentPage = Number($button.data('page'));
    loadCourses();
    window.scrollTo({ top: 0, behavior: 'smooth' });
  });

  $filterForm.on('submit', (submitEvent) => {
    submitEvent.preventDefault();
    reloadFromFirstPage();
  });
  $('#filterKeyword').on('input', debounce(reloadFromFirstPage, SEARCH_DEBOUNCE_MILLISECONDS));
  $filterForm.find('select').on('change', reloadFromFirstPage);

  async function initializeCourseList() {
    showSkeleton(true);
    await loadCategoryOptions();
    readFiltersFromUrl();
    await loadCourses();
  }

  initializeCourseList();
});
