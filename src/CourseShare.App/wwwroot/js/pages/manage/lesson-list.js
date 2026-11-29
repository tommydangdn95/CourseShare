(function (CourseShare) {
  'use strict';

  const MANAGE_URL = '/api/manage';

  const templates = CourseShare.templates;
  const format = CourseShare.format;

  const page = document.getElementById('lessonManagement');
  const areaBasePath = page.dataset.areaBasePath;
  const courseId = Number(page.dataset.courseId);
  const rowsContainer = document.getElementById('lessonRows');
  const reorderHint = document.getElementById('reorderHint');

  let lessons = [];

  function renderCourse(course) {
    const statusBadge = templates.find(page, 'status');
    statusBadge.className = 'cs-badge ' + format.statusBadgeClass(course.status);
    statusBadge.textContent = format.statusLabel(course.status);
    templates.setText(page, 'course-title', course.title);
  }

  function renderSummary() {
    const totalSeconds = lessons.reduce((total, lesson) => total + lesson.durationSeconds, 0);
    templates.setText(page, 'summary', ' · ' + lessons.length + ' bài · ' + format.duration(totalSeconds));
  }

  function renderRow(lesson, index) {
    const row = templates.clone('lesson-row-template');
    const editUrl = areaBasePath + '/lessons/' + lesson.id + '/edit';

    row.dataset.lessonId = String(lesson.id);
    templates.setText(row, 'order', index + 1);
    templates.setText(row, 'title', lesson.title);
    templates.setAttribute(row, 'edit-link', 'href', editUrl);
    templates.setAttribute(row, 'edit-button', 'href', editUrl);
    templates.setVisible(row, 'preview', lesson.isPreview);
    templates.setText(row, 'duration', format.clock(lesson.durationSeconds));
    templates.setText(row, 'size', format.fileSize(lesson.fileSizeBytes));
    templates.find(row, 'delete-button').addEventListener('click', () => deleteLesson(lesson));

    return row;
  }

  function renderEmptyRow() {
    const row = templates.clone('empty-row-template');
    templates.setText(row, 'message', 'Khóa học chưa có bài giảng. Bấm "Thêm bài giảng" để tải video đầu tiên lên.');
    return row;
  }

  function renderLessons() {
    const rows = lessons.length > 0 ? lessons.map(renderRow) : [renderEmptyRow()];
    rowsContainer.replaceChildren(...rows);
    reorderHint.hidden = lessons.length < 2;
    rowsContainer.querySelectorAll('[data-bs-toggle="tooltip"]').forEach((element) => new bootstrap.Tooltip(element));
    renderSummary();
  }

  function renumberRows() {
    Array.from(rowsContainer.children).forEach((row, index) => templates.setText(row, 'order', index + 1));
  }

  async function saveOrder() {
    const orderedLessonIds = Array.from(rowsContainer.children).map((row) => Number(row.dataset.lessonId));
    renumberRows();

    try {
      const response = await CourseShare.api.put(MANAGE_URL + '/courses/' + courseId + '/lessons/order',
        { lessonIds: orderedLessonIds });
      lessons = orderedLessonIds.map((lessonId) => lessons.find((lesson) => lesson.id === lessonId));
      CourseShare.toast.show(response.message, 'success');
    } catch {
      renderLessons();
    }
  }

  async function deleteLesson(lesson) {
    const isConfirmed = await CourseShare.confirmDialog.open({
      title: 'Xóa bài giảng?',
      message: 'Bài "' + lesson.title + '" sẽ bị xóa khỏi khóa học. Tiến độ học của bài này cũng bị xóa.',
      confirmText: 'Xóa bài giảng',
      isDangerous: true
    });
    if (!isConfirmed) {
      return;
    }

    try {
      const response = await CourseShare.api.delete(MANAGE_URL + '/lessons/' + lesson.id);
      CourseShare.toast.show(response.message, 'success');
      await loadLessons();
    } catch {
      return;
    }
  }

  async function loadLessons() {
    rowsContainer.setAttribute('aria-busy', 'true');
    try {
      const response = await CourseShare.api.get(MANAGE_URL + '/courses/' + courseId + '/lessons');
      lessons = response.data.lessons;
      renderCourse(response.data.course);
      renderLessons();
    } finally {
      rowsContainer.setAttribute('aria-busy', 'false');
    }
  }

  Sortable.create(rowsContainer, {
    handle: '.cs-drag-handle',
    animation: 120,
    onEnd: (sortEvent) => {
      if (sortEvent.oldIndex !== sortEvent.newIndex) {
        saveOrder();
      }
    }
  });

  loadLessons();
})(window.CourseShare);
