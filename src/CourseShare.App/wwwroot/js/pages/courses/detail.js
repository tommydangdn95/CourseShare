(function (CourseShare) {
  'use strict';

  const COURSE_URL_PREFIX = '/api/courses/';
  const ENROLLMENTS_URL = '/api/enrollments';

  const templates = CourseShare.templates;
  const format = CourseShare.format;

  const page = document.getElementById('courseDetail');
  const slug = page.dataset.slug;
  const manageBasePath = page.dataset.manageBasePath;
  const actionsContainer = document.getElementById('courseActions');
  const lessonOutline = document.getElementById('lessonOutline');
  const previewDialogElement = document.getElementById('previewDialog');

  let course = null;
  let viewer = null;

  function learnUrl() {
    return '/learn/' + encodeURIComponent(course.slug);
  }

  function renderCourse() {
    templates.setText(page, 'category', course.categoryName);
    templates.setText(page, 'title', course.title);
    templates.setText(page, 'short-description', course.shortDescription);
    templates.setText(page, 'meta', format.courseMeta(course));
    templates.setText(page, 'instructor', course.instructorName);
    templates.setAttribute(page, 'instructor-link', 'href', '/instructors/' + encodeURIComponent(course.instructorId));
    templates.setText(page, 'description', course.description);
    templates.setVisible(page, 'description-section', Boolean(course.description));
    templates.setAttribute(page, 'thumbnail', 'src', course.thumbnailUrl);
    templates.setVisible(page, 'thumbnail', Boolean(course.thumbnailUrl));
    templates.setVisible(page, 'thumbnail-placeholder', !course.thumbnailUrl);
    templates.setText(page, 'lesson-count', course.lessonCount + ' bài');
    templates.setText(page, 'duration', format.duration(course.totalDurationSeconds));
    templates.setText(page, 'level', format.levelLabel(course.level));
    renderEnrollmentCount();
  }

  function renderEnrollmentCount() {
    templates.setText(page, 'enrollment-count', format.number(course.enrollmentCount));
  }

  function renderOutline() {
    const items = course.lessons.map((lesson, index) => {
      const item = templates.clone('lesson-outline-template');
      templates.setText(item, 'index', String(index + 1).padStart(2, '0'));
      templates.setText(item, 'title', lesson.title);
      templates.setText(item, 'duration', format.clock(lesson.durationSeconds));
      templates.setVisible(item, 'preview', lesson.isPreview);
      templates.setAttribute(item, 'preview', 'aria-label', 'Xem thử bài ' + lesson.title);
      templates.find(item, 'preview').addEventListener('click', () => openPreview(lesson));
      return item;
    });

    if (items.length === 0) {
      const emptyItem = document.createElement('li');
      emptyItem.className = 'cs-small';
      emptyItem.textContent = 'Khóa học chưa có bài giảng.';
      items.push(emptyItem);
    }

    lessonOutline.replaceChildren(...items);
  }

  function openPreview(lesson) {
    const video = templates.find(previewDialogElement, 'video');
    templates.setText(previewDialogElement, 'title', 'Xem thử: ' + lesson.title);
    video.src = '/media/lessons/' + lesson.id + '/video';
    bootstrap.Modal.getOrCreateInstance(previewDialogElement).show();
  }

  function stopPreviewWhenClosed() {
    previewDialogElement.addEventListener('hidden.bs.modal', () => {
      const video = templates.find(previewDialogElement, 'video');
      video.pause();
      video.removeAttribute('src');
      video.load();
    });
  }

  function chooseActionsTemplate() {
    if (viewer.canManage) {
      return 'course-actions-manage-template';
    }
    if (!viewer.isAuthenticated) {
      return 'course-actions-guest-template';
    }
    if (viewer.isEnrolled) {
      return 'course-actions-enrolled-template';
    }
    return viewer.isStudent ? 'course-actions-enroll-template' : 'course-actions-not-student-template';
  }

  function renderActions() {
    const actions = templates.clone(chooseActionsTemplate());
    const returnUrl = encodeURIComponent(window.location.pathname);

    templates.setAttribute(actions, 'login-link', 'href', '/account/login?returnUrl=' + returnUrl);
    templates.setAttribute(actions, 'manage-link', 'href', manageBasePath + '/courses/' + course.id + '/edit');
    templates.setAttribute(actions, 'learn-link', 'href', learnUrl());
    templates.setText(actions, 'learn-link', viewer.hasStartedLearning ? 'Học tiếp' : 'Vào học');

    const enrollButton = templates.find(actions, 'enroll-button');
    if (enrollButton) {
      enrollButton.addEventListener('click', () => enroll(enrollButton));
    }

    const cancelButton = templates.find(actions, 'cancel-button');
    if (cancelButton) {
      cancelButton.addEventListener('click', () => cancelEnrollment(cancelButton));
    }

    actionsContainer.replaceChildren(actions);
  }

  async function enroll(button) {
    button.disabled = true;
    try {
      const response = await CourseShare.api.post(ENROLLMENTS_URL, { courseId: course.id });
      course.enrollmentCount = response.data.enrollmentCount;
      viewer.isEnrolled = true;
      viewer.hasStartedLearning = false;
      renderEnrollmentCount();
      renderActions();
      CourseShare.toast.show(response.message, 'success');
    } catch {
      button.disabled = false;
    }
  }

  async function cancelEnrollment(button) {
    const isConfirmed = await CourseShare.confirmDialog.open({
      title: 'Hủy đăng ký khóa học?',
      message: 'Tiến độ học của bạn trong khóa "' + course.title + '" sẽ bị xóa. Bạn có thể đăng ký lại sau.',
      confirmText: 'Hủy đăng ký',
      isDangerous: true
    });
    if (!isConfirmed) {
      return;
    }

    button.disabled = true;
    try {
      const response = await CourseShare.api.delete(ENROLLMENTS_URL + '/' + course.id);
      course.enrollmentCount = response.data.enrollmentCount;
      viewer.isEnrolled = false;
      renderEnrollmentCount();
      renderActions();
      CourseShare.toast.show(response.message, 'success');
    } catch {
      button.disabled = false;
    }
  }

  async function loadCourse() {
    try {
      const response = await CourseShare.api.get(COURSE_URL_PREFIX + encodeURIComponent(slug));
      course = response.data.course;
      viewer = response.data.viewer;
      renderCourse();
      renderOutline();
      renderActions();
    } finally {
      page.setAttribute('aria-busy', 'false');
    }
  }

  stopPreviewWhenClosed();
  loadCourse();
})(window.CourseShare);
