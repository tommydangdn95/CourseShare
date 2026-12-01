$(function () {
    getDashboardSummary();
});

async function getDashboardSummary() {
    const $dashboardSummary = $('#dashboardSummary');
    addLoadingSpin($dashboardSummary);

    try {
        $dashboardSummary.html(await loadHtml($dashboardSummary.data('summaryUrl')));
    } catch (error) {
        $dashboardSummary.empty();
        notifyError('Không tải được số liệu', getErrorMessage(error));
    }
}
