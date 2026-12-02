$(function () {
    getListLearning(LEARNING_STATUS.LEARNING);

    $('#listLearning').on('click', '.js-select-learning-status', function () {
        getListLearning(Number($(this).data('status')));
    });
});

async function getListLearning(status) {
    const $listLearning = $('#listLearning');
    addLoadingSpin($listLearning);

    try {
        $listLearning.html(await loadHtml('/learning/getlist', { Status: status }));
    } catch (error) {
        $listLearning.empty();
        notifyError('Không tải được khóa học của bạn', getErrorMessage(error));
    }
}
