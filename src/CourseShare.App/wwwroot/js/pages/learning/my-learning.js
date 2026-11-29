(function (CourseShare) {
  'use strict';

  const MY_LEARNING_URL = '/api/my-learning';
  const LEARNING_STATUS = 0;

  const templates = CourseShare.templates;
  const format = CourseShare.format;

  const page = document.getElementById('myLearning');
  const coursesContainer = document.getElementById('myCourses');
  const tabButtons = Array.from(page.querySelectorAll('[data-status]'));

  let selectedStatus = LEARNING_STATUS;

  function renderCourse(course) {
    const card = templates.clone('my-course-template');
    const courseUrl = '/courses/' + encodeURIComponent(course.slug);
    const learnUrl = '/learn/' + encodeURIComponent(course.slug);

    templates.setAttribute(card, 'course-link', 'href', courseUrl);
    templates.setAttribute(card, 'thumbnail', 'src', course.thumbnailUrl);
    templates.setVisible(card, 'thumbnail', Boolean(course.thumbnailUrl));
    templates.setVisible(card, 'thumbnail-placeholder', !course.thumbnailUrl);
    templates.setText(card, 'title', course.title);
    templates.setText(card, 'instructor', course.instructorName);
    templates.setText(card, 'enrolled-at', format.date(course.enrolledAt));
    templates.find(card, 'progress-bar').style.width = course.progressPercent + '%';
    templates.setAttribute(card, 'progress-track', 'aria-valuenow', course.progressPercent);
    templates.setAttribute(card, 'progress-track', 'aria-label', 'Tiến độ ' + course.title);
    templates.setText(card, 'progress-text', course.completedLessonCount + '/' + course.lessonCount + ' bài');
    templates.setAttribute(card, 'learn-link', 'href', learnUrl);
    templates.setText(card, 'learn-link', course.completedAt ? 'Xem lại' : course.completedLessonCount > 0 ? 'Học tiếp' : 'Vào học');

    return card;
  }

  function renderCounts(counts) {
    templates.setText(page, 'learning-count', '(' + counts.learningCount + ')');
    templates.setText(page, 'completed-count', '(' + counts.completedCount + ')');
  }

  function renderEmptyState() {
    const message = selectedStatus === LEARNING_STATUS
      ? 'Bạn chưa đăng ký khóa học nào.'
      : 'Bạn chưa hoàn thành khóa học nào.';
    coursesContainer.replaceChildren(
      CourseShare.courseCard.renderEmptyState(message, 'Xem danh sách khóa học', '/courses'));
  }

  function selectTab(status) {
    selectedStatus = status;
    tabButtons.forEach((button) => {
      const isSelected = Number(button.dataset.status) === status;
      button.classList.toggle('active', isSelected);
      button.setAttribute('aria-selected', String(isSelected));
    });
    loadCourses();
  }

  async function loadCourses() {
    coursesContainer.setAttribute('aria-busy', 'true');
    try {
      const response = await CourseShare.api.get(MY_LEARNING_URL, { status: selectedStatus });
      renderCounts(response.data.counts);

      if (response.data.courses.length === 0) {
        renderEmptyState();
      } else {
        coursesContainer.replaceChildren(...response.data.courses.map(renderCourse));
      }
    } finally {
      coursesContainer.setAttribute('aria-busy', 'false');
    }
  }

  tabButtons.forEach((button) => button.addEventListener('click', () => selectTab(Number(button.dataset.status))));
  loadCourses();
})(window.CourseShare);
