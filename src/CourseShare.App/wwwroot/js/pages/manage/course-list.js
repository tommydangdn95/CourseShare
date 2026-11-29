(function (CourseShare) {
  'use strict';

  const COURSES_URL = '/api/manage/courses';
  const INSTRUCTORS_URL = '/api/manage/instructors';
  const SEARCH_DEBOUNCE_MILLISECONDS = 300;

  const templates = CourseShare.templates;
  const format = CourseShare.format;

  const page = document.getElementById('courseManagement');
  const areaBasePath = page.dataset.areaBasePath;
  const isAdminArea = page.dataset.isAdminArea === 'true';
  const filterForm = document.getElementById('courseFilters');
  const rowsContainer = document.getElementById('courseRows');
  const paginationContainer = document.getElementById('coursePagination');
  const summary = document.getElementById('courseSummary');
  const columnCount = page.querySelectorAll('thead th').length;

  let currentPage = 1;

  function readFilters() {
    const filters = {};
    Array.from(filterForm.elements).forEach((field) => {
      if (field.name && field.value.trim() !== '') {
        filters[field.name] = field.value.trim();
      }
    });
    return filters;
  }

  function renderStatusButton(row, course) {
    const button = templates.find(row, 'status-button');
    const label = CourseShare.courseActions.statusActionLabel(course.status);
    const icon = document.createElement('i');
    icon.className = 'bi ' + CourseShare.courseActions.statusActionIcon(course.status);
    icon.setAttribute('aria-hidden', 'true');

    button.replaceChildren(icon);
    button.setAttribute('aria-label', label);
    button.setAttribute('title', label);
    button.addEventListener('click', async () => {
      button.disabled = true;
      try {
        await CourseShare.courseActions.changeStatus(course);
        await loadCourses();
      } catch {
        button.disabled = false;
      }
    });
  }

  function renderDeleteButton(row, course) {
    templates.find(row, 'delete-button').addEventListener('click', async () => {
      if (await CourseShare.courseActions.confirmAndDelete(course)) {
        await loadCourses();
      }
    });
  }

  function renderRow(course) {
    const row = templates.clone('course-row-template');
    const status = templates.find(row, 'status');

    templates.setAttribute(row, 'thumbnail', 'src', course.thumbnailUrl);
    templates.setVisible(row, 'thumbnail', Boolean(course.thumbnailUrl));
    templates.setText(row, 'title', course.title);
    templates.setAttribute(row, 'edit-link', 'href', areaBasePath + '/courses/' + course.id + '/edit');
    templates.setAttribute(row, 'lessons-link', 'href', areaBasePath + '/courses/' + course.id + '/lessons');
    templates.setAttribute(row, 'view-link', 'href', '/courses/' + encodeURIComponent(course.slug));
    templates.setText(row, 'category', course.categoryName);
    templates.setText(row, 'instructor', course.instructorName);
    status.textContent = format.statusLabel(course.status);
    status.classList.add(format.statusBadgeClass(course.status));
    templates.setText(row, 'lesson-count', course.lessonCount);
    templates.setText(row, 'enrollment-count', format.number(course.enrollmentCount));
    templates.setText(row, 'updated-at', format.date(course.updatedAt));

    renderStatusButton(row, course);
    renderDeleteButton(row, course);

    if (!isAdminArea) {
      templates.find(row, 'instructor').remove();
    }
    return row;
  }

  function renderEmptyRow() {
    const row = templates.clone('empty-row-template');
    const cell = templates.find(row, 'message');
    cell.colSpan = columnCount;
    cell.textContent = 'Không có khóa học nào phù hợp.';
    return row;
  }

  function initializeTooltips() {
    rowsContainer.querySelectorAll('[data-bs-toggle="tooltip"]').forEach((element) => new bootstrap.Tooltip(element));
  }

  async function loadCourses() {
    rowsContainer.setAttribute('aria-busy', 'true');
    try {
      const response = await CourseShare.api.get(COURSES_URL, { ...readFilters(), page: currentPage });
      const pagedResult = response.data;

      summary.textContent = format.number(pagedResult.totalCount) + ' khóa học';
      const rows = pagedResult.items.length > 0 ? pagedResult.items.map(renderRow) : [renderEmptyRow()];
      rowsContainer.replaceChildren(...rows);
      initializeTooltips();
      CourseShare.pagination.render(paginationContainer, pagedResult, (page) => {
        currentPage = page;
        loadCourses();
      });
    } finally {
      rowsContainer.setAttribute('aria-busy', 'false');
    }
  }

  async function loadInstructorOptions() {
    const instructorSelect = filterForm.elements.namedItem('instructorId');
    if (!instructorSelect) {
      return;
    }

    const response = await CourseShare.api.get(INSTRUCTORS_URL, null, { silent: true });
    response.data.forEach((instructor) => instructorSelect.add(new Option(instructor.fullName, instructor.id)));
  }

  function reloadFromFirstPage() {
    currentPage = 1;
    loadCourses();
  }

  filterForm.addEventListener('submit', (submitEvent) => {
    submitEvent.preventDefault();
    reloadFromFirstPage();
  });
  filterForm.elements.namedItem('q').addEventListener('input',
    CourseShare.timing.debounce(reloadFromFirstPage, SEARCH_DEBOUNCE_MILLISECONDS));
  filterForm.querySelectorAll('select').forEach((select) => select.addEventListener('change', reloadFromFirstPage));

  loadInstructorOptions().catch(() => undefined);
  loadCourses();
})(window.CourseShare);
