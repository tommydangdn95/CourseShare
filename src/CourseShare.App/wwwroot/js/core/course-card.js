window.CourseShare = window.CourseShare || {};

(function (CourseShare) {
  'use strict';

  const CARD_TEMPLATE_ID = 'course-card-template';
  const SKELETON_TEMPLATE_ID = 'course-card-skeleton-template';
  const EMPTY_TEMPLATE_ID = 'empty-state-template';
  const COURSE_URL_PREFIX = '/courses/';

  function render(course) {
    const templates = CourseShare.templates;
    const card = templates.clone(CARD_TEMPLATE_ID);

    templates.setAttribute(card, 'link', 'href', COURSE_URL_PREFIX + encodeURIComponent(course.slug));
    templates.setAttribute(card, 'thumbnail', 'src', course.thumbnailUrl);
    templates.setVisible(card, 'thumbnail', Boolean(course.thumbnailUrl));
    templates.setVisible(card, 'thumbnail-placeholder', !course.thumbnailUrl);
    templates.setText(card, 'category', course.categoryName);
    templates.setText(card, 'title', course.title);
    templates.setText(card, 'instructor', course.instructorName);
    templates.setText(card, 'meta', CourseShare.format.courseMeta(course));

    return card;
  }

  function renderEmptyState(message, actionText, actionUrl) {
    const templates = CourseShare.templates;
    const emptyState = templates.clone(EMPTY_TEMPLATE_ID);

    templates.setText(emptyState, 'message', message);
    templates.setText(emptyState, 'action', actionText);
    templates.setAttribute(emptyState, 'action', 'href', actionUrl);
    templates.setVisible(emptyState, 'action', Boolean(actionText && actionUrl));

    return emptyState;
  }

  function renderGrid(container, courses, emptyState) {
    if (courses.length === 0 && emptyState) {
      container.classList.remove('cs-course-grid');
      container.replaceChildren(renderEmptyState(emptyState.message, emptyState.actionText, emptyState.actionUrl));
      return;
    }

    container.classList.add('cs-course-grid');
    container.replaceChildren(...courses.map(render));
  }

  function renderSkeleton(container, cardCount) {
    const skeletons = Array.from({ length: cardCount }, () => CourseShare.templates.clone(SKELETON_TEMPLATE_ID));
    container.classList.add('cs-course-grid');
    container.setAttribute('aria-busy', 'true');
    container.replaceChildren(...skeletons);
  }

  function finishLoading(container) {
    container.setAttribute('aria-busy', 'false');
  }

  CourseShare.courseCard = {
    render,
    renderGrid,
    renderSkeleton,
    renderEmptyState,
    finishLoading
  };
})(window.CourseShare);
