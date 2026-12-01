$(function () {
  const MANAGE_API_URL = '/api/manage';
  const NO_TIMEOUT = 0;
  const UPLOADING_MESSAGE = 'Đang tải video lên, vui lòng không đóng trang...';

  const $editor = $('#lessonEditor');
  const areaBasePath = $editor.attr('data-area-base-path');
  const courseId = Number($editor.attr('data-course-id'));
  const lessonId = $editor.attr('data-lesson-id') ? Number($editor.attr('data-lesson-id')) : null;
  const $lessonForm = $('#lessonForm');
  const $videoInput = $('#video');
  const $durationInput = $('#durationSeconds');
  const $videoPreviewFrame = $('#videoPreviewFrame');
  const $videoPreview = $('#videoPreview');
  const $videoInfo = $('#videoInfo');
  const $currentVideo = $('#currentVideo');
  const $submitButton = $('#submitLessonButton');
  const $courseTitleLink = $('#courseTitleLink');
  const isVideoRequired = $videoInput.prop('required');

  let selectedVideoIsValid = !isVideoRequired;
  let previewObjectUrl = null;

  function lessonListUrl() {
    return areaBasePath + '/courses/' + courseId + '/lessons';
  }

  function showVideoPreview(videoUrl) {
    $videoPreviewFrame.prop('hidden', !videoUrl);
    if (videoUrl) {
      $videoPreview.attr('src', videoUrl);
    } else {
      $videoPreview.removeAttr('src');
    }
  }

  function updateSubmitAvailability() {
    $submitButton.prop('disabled', !selectedVideoIsValid);
  }

  function resetSelectedVideo(errorMessage) {
    $videoInput.val('');
    $durationInput.val('0');
    $videoInfo.text('');
    selectedVideoIsValid = !isVideoRequired;
    showVideoPreview(lessonId ? $videoPreview.attr('data-current-url') : null);
    showFormErrors($lessonForm, { video: [errorMessage] });
    updateSubmitAvailability();
  }

  async function inspectSelectedVideo() {
    clearFieldError($lessonForm, $videoInput[0]);
    const file = $videoInput[0].files[0];
    if (!file) {
      selectedVideoIsValid = !isVideoRequired;
      updateSubmitAvailability();
      return;
    }

    selectedVideoIsValid = false;
    updateSubmitAvailability();
    $videoInfo.text('Đang đọc thông tin video...');

    try {
      const inspection = await inspectVideoFile(file, Number($videoInput.data('maxSize')));
      $durationInput.val(String(inspection.durationSeconds));
      $videoInfo.text(file.name + ' · ' + formatFileSize(file.size) + ' · ' + formatClock(inspection.durationSeconds));

      if (previewObjectUrl) {
        URL.revokeObjectURL(previewObjectUrl);
      }
      previewObjectUrl = URL.createObjectURL(file);
      showVideoPreview(previewObjectUrl);

      selectedVideoIsValid = true;
      updateSubmitAvailability();
    } catch (error) {
      resetSelectedVideo(error.message);
    }
  }

  async function saveLesson() {
    const hasNewVideo = $videoInput[0].files.length > 0;
    const formData = buildFormData($lessonForm);
    const url = lessonId ? MANAGE_API_URL + '/lessons/' + lessonId : MANAGE_API_URL + '/courses/' + courseId + '/lessons';

    const uploadController = new AbortController();
    if (hasNewVideo) {
      showLoadingDialog(UPLOADING_MESSAGE);
      allowLoadingCancel(() => uploadController.abort());
    }

    try {
      const response = await sendAjax(url, {
        method: lessonId ? 'PUT' : 'POST',
        data: formData,
        silent: true,
        timeout: NO_TIMEOUT,
        signal: uploadController.signal
      });

      showToastOnNextPage(response.message, 'success');
      return navigateTo(lessonListUrl());
    } catch (error) {
      if (isAbortError(error)) {
        showToast('Đã hủy tải lên.', 'info');
      }
      throw error;
    }
  }

  async function loadLesson() {
    try {
      const response = await ajaxGet(MANAGE_API_URL + '/lessons/' + lessonId);
      const lesson = response.data;

      $lessonForm.find('[name="title"]').val(lesson.title);
      $lessonForm.find('[name="content"]').val(lesson.content || '');
      $lessonForm.find('[name="isPreview"]').prop('checked', lesson.isPreview);
      $durationInput.val(String(lesson.durationSeconds));
      $courseTitleLink.text(lesson.course.title);

      $currentVideo.prop('hidden', false).text('Video hiện tại: ' + lesson.originalFileName + ' · ' +
        formatFileSize(lesson.fileSizeBytes) + ' · ' + formatClock(lesson.durationSeconds));
      $videoPreview.attr('data-current-url', lesson.videoUrl);
      showVideoPreview(lesson.videoUrl);
    } finally {
      $lessonForm.attr('aria-busy', 'false');
    }
  }

  async function loadCourseTitle() {
    const response = await ajaxGet(MANAGE_API_URL + '/courses/' + courseId);
    $courseTitleLink.text(response.data.title);
  }

  $videoInput.on('change', inspectSelectedVideo);
  handleFormSubmit($lessonForm, saveLesson);
  updateSubmitAvailability();

  if (lessonId) {
    loadLesson();
  } else {
    loadCourseTitle();
  }
});
