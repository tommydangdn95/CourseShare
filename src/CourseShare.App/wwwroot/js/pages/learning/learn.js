(function (CourseShare) {
  'use strict';

  const LEARN_URL_PREFIX = '/api/learn/';
  const COMPLETE_URL_PREFIX = '/api/learn/lessons/';

  const templates = CourseShare.templates;
  const format = CourseShare.format;

  const page = document.getElementById('learningPage');
  const courseSlug = page.dataset.courseSlug;
  const main = page.querySelector('main');
  const lessonList = document.getElementById('lessonList');
  const video = document.getElementById('lessonVideo');
  const completeButton = document.getElementById('completeButton');

  let learning = null;
  let completedLessonIds = new Set();

  function lessonIdFromUrl() {
    const pathParts = window.location.pathname.split('/').filter(Boolean);
    const lastPart = pathParts[pathParts.length - 1];
    return /^\d+$/.test(lastPart) ? Number(lastPart) : null;
  }

  function lessonUrl(lessonId) {
    return '/learn/' + encodeURIComponent(courseSlug) + '/' + lessonId;
  }

  function isCurrentLessonCompleted() {
    return completedLessonIds.has(learning.currentLesson.id);
  }

  function renderProgress(progress) {
    completedLessonIds = new Set(progress.completedLessonIds);
    templates.setVisible(page, 'progress', learning.canTrackProgress);
    templates.find(page, 'progress-bar').style.width = progress.progressPercent + '%';
    templates.setAttribute(page, 'progress-track', 'aria-valuenow', progress.progressPercent);
    templates.setText(page, 'progress-text', progress.completedLessonCount + '/' + progress.lessonCount + ' bài');
  }

  function renderLessonList() {
    const items = learning.lessons.map((lesson) => {
      const item = templates.clone('learning-lesson-template');
      const link = templates.find(item, 'link');
      const isCurrent = lesson.id === learning.currentLesson.id;
      const isCompleted = completedLessonIds.has(lesson.id);

      link.href = lessonUrl(lesson.id);
      link.classList.toggle('is-current', isCurrent);
      link.classList.toggle('is-completed', isCompleted);
      if (isCurrent) {
        link.setAttribute('aria-current', 'page');
      }
      templates.setText(item, 'title', lesson.orderIndex + '. ' + lesson.title);
      templates.setText(item, 'duration', format.clock(lesson.durationSeconds));
      templates.setText(item, 'status', isCompleted ? '✓' : '');
      templates.setAttribute(item, 'link', 'aria-label', lesson.title + (isCompleted ? ' (đã học)' : ''));
      return item;
    });

    lessonList.replaceChildren(...items);
  }

  function renderPagerLink(fieldName, lessonId) {
    const link = templates.find(page, fieldName);
    const hasLesson = lessonId !== null && lessonId !== undefined;
    link.classList.toggle('disabled', !hasLesson);
    link.setAttribute('aria-disabled', String(!hasLesson));
    if (hasLesson) {
      link.href = lessonUrl(lessonId);
    } else {
      link.removeAttribute('href');
    }
  }

  function renderCompleteButton() {
    completeButton.hidden = !learning.canTrackProgress;
    const isCompleted = isCurrentLessonCompleted();
    completeButton.className = 'btn ' + (isCompleted ? 'btn-outline-secondary' : 'btn-primary');
    completeButton.replaceChildren();

    const icon = document.createElement('i');
    icon.className = 'bi ' + (isCompleted ? 'bi-check-circle-fill' : 'bi-check-circle');
    icon.setAttribute('aria-hidden', 'true');
    completeButton.append(icon, document.createTextNode(isCompleted ? ' Đã học · Bỏ đánh dấu' : ' Đánh dấu đã học'));
  }

  function renderLesson() {
    const lesson = learning.currentLesson;
    document.title = lesson.title + ' · ' + learning.course.title + ' · CourseShare';
    templates.setText(page, 'course-title', learning.course.title);
    templates.setText(page, 'lesson-title', lesson.title);
    templates.setText(page, 'lesson-meta', 'Thời lượng ' + format.clock(lesson.durationSeconds));
    templates.setText(page, 'lesson-content', lesson.content || '');
    video.src = lesson.videoUrl;
    renderPagerLink('previous-link', learning.previousLessonId);
    renderPagerLink('next-link', learning.nextLessonId);
  }

  function renderAll() {
    renderProgress(learning.progress);
    renderLesson();
    renderLessonList();
    renderCompleteButton();
  }

  async function setCompletion(isCompleted, isAutomatic) {
    const url = COMPLETE_URL_PREFIX + learning.currentLesson.id + '/complete';
    completeButton.disabled = true;
    try {
      const response = isCompleted ? await CourseShare.api.post(url) : await CourseShare.api.delete(url);
      renderProgress(response.data);
      renderLessonList();
      renderCompleteButton();
      if (!isAutomatic) {
        CourseShare.toast.show(response.message, 'success');
      }
    } finally {
      completeButton.disabled = false;
    }
  }

  function handleVideoEnded() {
    if (learning.canTrackProgress && !isCurrentLessonCompleted()) {
      setCompletion(true, true);
    }
  }

  async function loadLearningPage() {
    const lessonId = lessonIdFromUrl();
    const url = LEARN_URL_PREFIX + encodeURIComponent(courseSlug) + (lessonId ? '/' + lessonId : '');

    try {
      const response = await CourseShare.api.get(url);
      learning = response.data;
      renderAll();
      if (!lessonId) {
        window.history.replaceState(null, '', lessonUrl(learning.currentLesson.id));
      }
    } finally {
      main.setAttribute('aria-busy', 'false');
    }
  }

  completeButton.addEventListener('click', () => setCompletion(!isCurrentLessonCompleted(), false));
  video.addEventListener('ended', handleVideoEnded);
  loadLearningPage();
})(window.CourseShare);
