$(function () {
  const TABLE_FRAGMENT_URL = '/fragments/manage/courses';
  const INSTRUCTORS_API_URL = '/api/manage/instructors';
  const SEARCH_DEBOUNCE_MILLISECONDS = 300;

  const $filterForm = $('#courseFilters');
  const $tableContainer = $('#courseTable');
  const areaName = $filterForm.attr('data-area');

  let currentPage = 1;

  function readCourseFilters() {
    const filters = { area: areaName, page: currentPage };
    $filterForm.find('[name]').each((index, field) => {
      const value = $(field).val().trim();
      if (value !== '') {
        filters[field.name] = value;
      }
    });
    return filters;
  }

  function loadCourses() {
    return loadFragment($tableContainer, TABLE_FRAGMENT_URL, readCourseFilters());
  }

  function reloadFromFirstPage() {
    currentPage = 1;
    loadCourses();
  }

  async function changeStatusFromList($button) {
    $button.prop('disabled', true);
    try {
      await changeCourseStatus($button.data('courseId'), $button.data('nextStatus'));
      await loadCourses();
    } catch {
      $button.prop('disabled', false);
    }
  }

  async function deleteCourseFromList($button) {
    if (await confirmAndDeleteCourse($button.data('courseId'), $button.attr('data-course-title'))) {
      await loadCourses();
    }
  }

  async function loadInstructorOptions() {
    const $instructorSelect = $filterForm.find('[name="instructorId"]');
    if ($instructorSelect.length === 0) {
      return;
    }

    const response = await ajaxGet(INSTRUCTORS_API_URL, null, { silent: true });
    response.data.forEach((instructor) => {
      $instructorSelect.append($('<option>', { value: instructor.id }).text(instructor.fullName));
    });
  }

  onFragmentAction($tableContainer, 'change-status', changeStatusFromList);
  onFragmentAction($tableContainer, 'delete-course', deleteCourseFromList);
  onFragmentAction($tableContainer, 'go-to-page', ($button) => {
    currentPage = Number($button.data('page'));
    loadCourses();
  });

  $filterForm.on('submit', (submitEvent) => {
    submitEvent.preventDefault();
    reloadFromFirstPage();
  });
  $filterForm.find('[name="q"]').on('input', debounce(reloadFromFirstPage, SEARCH_DEBOUNCE_MILLISECONDS));
  $filterForm.find('select').on('change', reloadFromFirstPage);

  loadInstructorOptions().catch(() => undefined);
  loadCourses();
});
