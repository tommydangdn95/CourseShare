$(function () {
    getHomeSections();
});

async function getHomeSections() {
    const $homeSections = $('#homeSections');

    try {
        $homeSections.html(await loadHtml('/home/getlist'));
    } catch (error) {
        $homeSections.empty();
        notifyError('Không tải được khóa học', getErrorMessage(error));
    }
}
