$(function () {
  const HOME_FRAGMENT_URL = '/fragments/home';
  const $catalogContainer = $('#homeCatalog');

  loadFragment($catalogContainer, HOME_FRAGMENT_URL).catch(() => $catalogContainer.empty());
});
