(function (CourseShare) {
  'use strict';

  const DASHBOARD_URL = '/api/admin/dashboard';

  const templates = CourseShare.templates;
  const format = CourseShare.format;
  const page = document.getElementById('dashboard');

  function renderSummary(summary) {
    templates.setText(page, 'user-count', format.number(summary.userCount));
    templates.setText(page, 'user-breakdown',
      format.number(summary.studentCount) + ' học viên · ' + format.number(summary.instructorCount) + ' giảng viên');
    templates.setText(page, 'course-count', format.number(summary.courseCount));
    templates.setText(page, 'course-breakdown', format.number(summary.publishedCourseCount) + ' đang xuất bản');
    templates.setText(page, 'lesson-count', format.number(summary.lessonCount));
    templates.setText(page, 'enrollment-count', format.number(summary.enrollmentCount));
    templates.setText(page, 'category-count', '(' + summary.categoryCount + ')');
  }

  async function loadSummary() {
    try {
      const response = await CourseShare.api.get(DASHBOARD_URL);
      renderSummary(response.data);
    } finally {
      page.setAttribute('aria-busy', 'false');
    }
  }

  loadSummary();
})(window.CourseShare);
