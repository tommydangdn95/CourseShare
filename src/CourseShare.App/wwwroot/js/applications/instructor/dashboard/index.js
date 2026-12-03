$(function () {
    getDashboardSummary();
});

async function getDashboardSummary() {
    const $dashboardSummary = $('#dashboardSummary');
    addLoadingSpin($dashboardSummary);

    try {
        $dashboardSummary.html(await loadHtml('/instructor/dashboard/getsummary'));
    } catch (error) {
        $dashboardSummary.empty();
        notifyError('Không tải được số liệu', getErrorMessage(error));
    }
}
