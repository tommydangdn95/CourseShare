$(function () {
  const DASHBOARD_FRAGMENT_URL = '/fragments/admin/dashboard';
  const $summaryContainer = $('#dashboardSummary');

  loadFragment($summaryContainer, DASHBOARD_FRAGMENT_URL).catch(() => $summaryContainer.empty());
});
