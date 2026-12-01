$(function () {
    getInstructorDetail();
});

async function getInstructorDetail() {
    const $instructorDetail = $('#instructorDetail');

    try {
        $instructorDetail.html(await loadHtml('/instructor/getdetail', { Id: $instructorDetail.data('instructorId') }));
    } catch (error) {
        $instructorDetail.empty();
        notifyError('Không tải được giảng viên', getErrorMessage(error));
    }
}
