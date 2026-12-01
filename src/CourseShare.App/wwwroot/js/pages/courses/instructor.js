$(function () {
  const INSTRUCTOR_FRAGMENT_URL_PREFIX = '/fragments/instructors/';
  const $profileContainer = $('#instructorProfile');
  const instructorFragmentUrl = INSTRUCTOR_FRAGMENT_URL_PREFIX + encodeURIComponent($profileContainer.attr('data-instructor-id'));

  loadFragment($profileContainer, instructorFragmentUrl).catch(() => $profileContainer.empty());
});
