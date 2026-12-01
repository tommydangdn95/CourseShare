$(function () {
  const LEARN_FRAGMENT_URL_PREFIX = '/fragments/learn/';
  const COMPLETE_API_URL_PREFIX = '/api/learn/lessons/';
  const LEARN_PAGE_URL_PREFIX = '/learn/';
  const COMPLETED_LABEL = 'Đã học · Bỏ đánh dấu';
  const NOT_COMPLETED_LABEL = 'Đánh dấu đã học';

  const $contentContainer = $('#learningContent');
  const courseSlug = $contentContainer.attr('data-course-slug');

  function lessonIdFromUrl() {
    const pathParts = window.location.pathname.split('/').filter(Boolean);
    const lastPart = pathParts[pathParts.length - 1];
    return /^\d+$/.test(lastPart) ? lastPart : null;
  }

  function findCompleteButton() {
    return $contentContainer.find('[data-action="toggle-complete"]');
  }

  function isLessonCompleted($button) {
    return $button.attr('data-completed') === 'true';
  }

  function renderCompleteButton($button, isCompleted) {
    $button
      .attr('data-completed', String(isCompleted))
      .toggleClass('btn-primary', !isCompleted)
      .toggleClass('btn-outline-secondary', isCompleted);
    $button.find('[data-complete-label]').text(isCompleted ? COMPLETED_LABEL : NOT_COMPLETED_LABEL);
  }

  function renderProgress(progress) {
    $contentContainer.find('[data-progress-bar]').css('width', progress.progressPercent + '%');
    $contentContainer.find('[data-progress-track]').attr('aria-valuenow', String(progress.progressPercent));
    $contentContainer.find('[data-progress-text]').text(progress.completedLessonCount + '/' + progress.lessonCount + ' bài');

    const completedLessonIds = new Set(progress.completedLessonIds.map(String));
    $contentContainer.find('.cs-learn-lesson[data-lesson-id]').each((index, lessonLink) => {
      const $lessonLink = $(lessonLink);
      $lessonLink.toggleClass('is-completed', completedLessonIds.has($lessonLink.attr('data-lesson-id')));
    });
  }

  async function setCompletion($button, isCompleted, isAutomatic) {
    const url = COMPLETE_API_URL_PREFIX + $button.attr('data-lesson-id') + '/complete';
    $button.prop('disabled', true);
    try {
      const response = isCompleted ? await ajaxPost(url) : await ajaxDelete(url);
      renderProgress(response.data);
      renderCompleteButton($button, isCompleted);
      if (!isAutomatic) {
        showToast(response.message, 'success');
      }
    } finally {
      $button.prop('disabled', false);
    }
  }

  function completeWhenVideoEnds() {
    $contentContainer.find('[data-lesson-video]').on('ended', () => {
      const $button = findCompleteButton();
      if ($button.length > 0 && !isLessonCompleted($button)) {
        setCompletion($button, true, true);
      }
    });
  }

  function syncPageWithLesson(requestedLessonId) {
    const $layout = $contentContainer.find('[data-current-lesson-id]');
    document.title = $layout.attr('data-lesson-title') + ' · ' + $layout.attr('data-course-title') + ' · CourseShare';

    if (!requestedLessonId) {
      const lessonUrl = LEARN_PAGE_URL_PREFIX + encodeURIComponent(courseSlug) + '/' + $layout.attr('data-current-lesson-id');
      window.history.replaceState(null, '', lessonUrl);
    }
  }

  async function loadLesson() {
    const requestedLessonId = lessonIdFromUrl();
    const fragmentUrl = LEARN_FRAGMENT_URL_PREFIX + encodeURIComponent(courseSlug) + (requestedLessonId ? '/' + requestedLessonId : '');

    await loadFragment($contentContainer, fragmentUrl);
    syncPageWithLesson(requestedLessonId);
    completeWhenVideoEnds();
  }

  onFragmentAction($contentContainer, 'toggle-complete', ($button) => setCompletion($button, !isLessonCompleted($button), false));

  loadLesson();
});
