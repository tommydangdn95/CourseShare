$(function () {
  const DETAIL_FRAGMENT_URL_PREFIX = '/fragments/courses/';
  const ENROLLMENTS_API_URL = '/api/enrollments';
  const LESSON_VIDEO_URL_PREFIX = '/media/lessons/';

  const $detailContainer = $('#courseDetail');
  const $previewDialog = $('#previewDialog');
  const $previewVideo = $('#previewVideo');
  const detailFragmentUrl = DETAIL_FRAGMENT_URL_PREFIX + encodeURIComponent($detailContainer.attr('data-slug'));

  function reloadDetail() {
    return loadFragment($detailContainer, detailFragmentUrl);
  }

  async function enroll($button) {
    $button.prop('disabled', true);
    try {
      const response = await ajaxPost(ENROLLMENTS_API_URL, { courseId: Number($button.data('courseId')) });
      showToast(response.message, 'success');
      await reloadDetail();
    } catch {
      $button.prop('disabled', false);
    }
  }

  async function cancelEnrollment($button) {
    const isConfirmed = await openConfirmDialog({
      title: 'Hủy đăng ký khóa học?',
      message: 'Tiến độ học của bạn trong khóa "' + $button.attr('data-course-title') + '" sẽ bị xóa. Bạn có thể đăng ký lại sau.',
      confirmText: 'Hủy đăng ký',
      isDangerous: true
    });
    if (!isConfirmed) {
      return;
    }

    $button.prop('disabled', true);
    try {
      const response = await ajaxDelete(ENROLLMENTS_API_URL + '/' + $button.data('courseId'));
      showToast(response.message, 'success');
      await reloadDetail();
    } catch {
      $button.prop('disabled', false);
    }
  }

  function openPreview($button) {
    $('#previewDialogTitle').text('Xem thử: ' + $button.attr('data-lesson-title'));
    $previewVideo.attr('src', LESSON_VIDEO_URL_PREFIX + $button.data('lessonId') + '/video');
    bootstrap.Modal.getOrCreateInstance($previewDialog[0]).show();
  }

  function stopPreview() {
    const video = $previewVideo[0];
    video.pause();
    $previewVideo.removeAttr('src');
    video.load();
  }

  onFragmentAction($detailContainer, 'enroll', enroll);
  onFragmentAction($detailContainer, 'cancel-enrollment', cancelEnrollment);
  onFragmentAction($detailContainer, 'preview-lesson', openPreview);
  $previewDialog.on('hidden.bs.modal', stopPreview);

  reloadDetail();
});
