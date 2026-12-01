$(function () {
  const MY_LEARNING_FRAGMENT_URL = '/fragments/my-learning';
  const LEARNING_STATUS = 0;
  const $listContainer = $('#myLearning');

  function loadMyCourses(status) {
    return loadFragment($listContainer, MY_LEARNING_FRAGMENT_URL, { status });
  }

  onFragmentAction($listContainer, 'select-status', ($tabButton) => loadMyCourses(Number($tabButton.data('status'))));

  loadMyCourses(LEARNING_STATUS);
});
