$(function () {
  const MANAGE_API_URL = '/api/manage';
  const LESSONS_FRAGMENT_URL_PREFIX = '/fragments/manage/courses/';

  const $tableContainer = $('#lessonTable');
  const courseId = $tableContainer.attr('data-course-id');
  const areaName = $tableContainer.attr('data-area');

  function findLessonRows() {
    return $tableContainer.find('tr[data-lesson-id]');
  }

  function renumberRows() {
    findLessonRows().each((index, row) => {
      $(row).find('[data-lesson-order]').text(String(index + 1));
    });
  }

  async function saveOrder() {
    const orderedLessonIds = findLessonRows().toArray().map((row) => Number($(row).attr('data-lesson-id')));
    renumberRows();

    try {
      const response = await ajaxPut(MANAGE_API_URL + '/courses/' + courseId + '/lessons/order', { lessonIds: orderedLessonIds });
      showToast(response.message, 'success');
    } catch {
      await loadLessons();
    }
  }

  function enableReordering() {
    const $sortableBody = $tableContainer.find('[data-sortable-lessons]');
    if ($sortableBody.length === 0 || findLessonRows().length < 2) {
      return;
    }

    Sortable.create($sortableBody[0], {
      handle: '.cs-drag-handle',
      animation: 120,
      onEnd: (sortEvent) => {
        if (sortEvent.oldIndex !== sortEvent.newIndex) {
          saveOrder();
        }
      }
    });
  }

  function showCourseTitle() {
    const $titleSource = $tableContainer.find('[data-course-title]');
    if ($titleSource.length > 0) {
      $('#courseTitleLink').text($titleSource.attr('data-course-title'));
    }
  }

  async function loadLessons() {
    await loadFragment($tableContainer, LESSONS_FRAGMENT_URL_PREFIX + courseId + '/lessons', { area: areaName });
    showCourseTitle();
    enableReordering();
  }

  async function deleteLesson($button) {
    const isConfirmed = await openConfirmDialog({
      title: 'Xóa bài giảng?',
      message: 'Bài "' + $button.attr('data-lesson-title') + '" sẽ bị xóa khỏi khóa học. Tiến độ học của bài này cũng bị xóa.',
      confirmText: 'Xóa bài giảng',
      isDangerous: true
    });
    if (!isConfirmed) {
      return;
    }

    try {
      const response = await ajaxDelete(MANAGE_API_URL + '/lessons/' + $button.data('lessonId'));
      showToast(response.message, 'success');
      await loadLessons();
    } catch {
      return;
    }
  }

  onFragmentAction($tableContainer, 'delete-lesson', deleteLesson);

  loadLessons();
});
