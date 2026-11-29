(function (CourseShare) {
  'use strict';

  const INSTRUCTORS_URL_PREFIX = '/api/instructors/';
  const SKELETON_CARD_COUNT = 4;

  const templates = CourseShare.templates;
  const page = document.getElementById('instructorProfile');
  const coursesContainer = document.getElementById('instructorCourses');

  function initialsOf(fullName) {
    const nameParts = fullName.split(' ').filter(Boolean);
    if (nameParts.length === 0) {
      return '?';
    }
    const firstInitial = nameParts[0].charAt(0);
    const lastInitial = nameParts.length > 1 ? nameParts[nameParts.length - 1].charAt(0) : '';
    return (firstInitial + lastInitial).toUpperCase();
  }

  function renderProfile(profile) {
    templates.setText(page, 'name', profile.fullName);
    templates.setText(page, 'bio', profile.bio || 'Giảng viên chưa viết giới thiệu.');
    templates.setText(page, 'initials', initialsOf(profile.fullName));
    templates.setAttribute(page, 'avatar', 'src', profile.avatarUrl);
    templates.setVisible(page, 'avatar', Boolean(profile.avatarUrl));
    templates.setVisible(page, 'initials', !profile.avatarUrl);
    templates.setText(page, 'course-count', '(' + profile.courses.length + ')');
  }

  async function loadProfile() {
    CourseShare.courseCard.renderSkeleton(coursesContainer, SKELETON_CARD_COUNT);
    try {
      const response = await CourseShare.api.get(INSTRUCTORS_URL_PREFIX + encodeURIComponent(page.dataset.instructorId));
      renderProfile(response.data);
      CourseShare.courseCard.renderGrid(coursesContainer, response.data.courses, {
        message: 'Giảng viên chưa có khóa học nào được xuất bản.',
        actionText: 'Xem các khóa học khác',
        actionUrl: '/courses'
      });
    } catch {
      coursesContainer.replaceChildren();
    } finally {
      CourseShare.courseCard.finishLoading(coursesContainer);
    }
  }

  loadProfile();
})(window.CourseShare);
