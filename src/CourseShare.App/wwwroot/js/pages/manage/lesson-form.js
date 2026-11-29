(function (CourseShare) {
  'use strict';

  const MANAGE_URL = '/api/manage';
  const NO_TIMEOUT = 0;

  const templates = CourseShare.templates;
  const format = CourseShare.format;

  const page = document.getElementById('lessonEditor');
  const areaBasePath = page.dataset.areaBasePath;
  const courseId = Number(page.dataset.courseId);
  const lessonId = page.dataset.lessonId ? Number(page.dataset.lessonId) : null;
  const lessonForm = document.getElementById('lessonForm');
  const videoInput = document.getElementById('video');
  const durationInput = document.getElementById('durationSeconds');
  const videoPreviewFrame = document.getElementById('videoPreviewFrame');
  const videoPreview = document.getElementById('videoPreview');
  const videoInfo = document.getElementById('videoInfo');
  const currentVideo = document.getElementById('currentVideo');
  const submitButton = document.getElementById('submitLessonButton');
  const uploadProgress = document.getElementById('uploadProgress');
  const uploadProgressText = document.getElementById('uploadProgressText');
  const uploadProgressTrack = document.getElementById('uploadProgressTrack');
  const uploadProgressBar = document.getElementById('uploadProgressBar');
  const cancelUploadButton = document.getElementById('cancelUploadButton');

  let selectedVideoIsValid = !videoInput.required;
  let previewObjectUrl = null;
  let uploadController = null;

  function lessonListUrl() {
    return areaBasePath + '/courses/' + courseId + '/lessons';
  }

  function showVideoPreview(videoUrl) {
    videoPreviewFrame.hidden = !videoUrl;
    if (videoUrl) {
      videoPreview.src = videoUrl;
    } else {
      videoPreview.removeAttribute('src');
    }
  }

  function updateSubmitAvailability() {
    submitButton.disabled = !selectedVideoIsValid;
  }

  function resetSelectedVideo(errorMessage) {
    videoInput.value = '';
    durationInput.value = '0';
    videoInfo.textContent = '';
    selectedVideoIsValid = !videoInput.required;
    showVideoPreview(lessonId ? videoPreview.dataset.currentUrl : null);
    CourseShare.formFeedback.showErrors(lessonForm, { video: [errorMessage] });
    updateSubmitAvailability();
  }

  async function inspectSelectedVideo() {
    CourseShare.formFeedback.clearFieldError(lessonForm, videoInput);
    const file = videoInput.files[0];
    if (!file) {
      selectedVideoIsValid = !videoInput.required;
      updateSubmitAvailability();
      return;
    }

    selectedVideoIsValid = false;
    updateSubmitAvailability();
    videoInfo.textContent = 'Đang đọc thông tin video...';

    try {
      const inspection = await CourseShare.mediaFile.inspectVideo(file, Number(videoInput.dataset.maxSize));
      durationInput.value = String(inspection.durationSeconds);
      videoInfo.textContent = file.name + ' · ' + format.fileSize(file.size) + ' · ' + format.clock(inspection.durationSeconds);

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

  function showUploadProgress(progress) {
    uploadProgress.hidden = false;
    uploadProgressBar.style.width = progress.percent + '%';
    uploadProgressTrack.setAttribute('aria-valuenow', String(progress.percent));
    uploadProgressText.textContent = progress.percent + '% · ' + format.fileSize(progress.loaded) + ' / ' + format.fileSize(progress.total);
  }

  function hideUploadProgress() {
    uploadProgress.hidden = true;
    uploadController = null;
  }

  async function saveLesson() {
    const hasNewVideo = videoInput.files.length > 0;
    const formData = CourseShare.formData.toFormData(lessonForm);
    const url = lessonId ? MANAGE_URL + '/lessons/' + lessonId : MANAGE_URL + '/courses/' + courseId + '/lessons';

    uploadController = new AbortController();
    if (hasNewVideo) {
      showUploadProgress({ percent: 0, loaded: 0, total: videoInput.files[0].size });
    }

    try {
      const response = await CourseShare.ajax(url, {
        method: lessonId ? 'PUT' : 'POST',
        data: formData,
        silent: true,
        timeout: NO_TIMEOUT,
        signal: uploadController.signal,
        onUploadProgress: hasNewVideo ? showUploadProgress : null
      });

      CourseShare.toast.showOnNextPage(response.message, 'success');
      window.location.assign(lessonListUrl());
    } catch (error) {
      if (CourseShare.isAbortError(error)) {
        CourseShare.toast.show('Đã hủy tải lên.', 'info');
      }
      throw error;
    } finally {
      hideUploadProgress();
    }
  }

  async function loadLesson() {
    try {
      const response = await CourseShare.api.get(MANAGE_URL + '/lessons/' + lessonId);
      const lesson = response.data;

      lessonForm.elements.namedItem('title').value = lesson.title;
      lessonForm.elements.namedItem('content').value = lesson.content || '';
      lessonForm.elements.namedItem('isPreview').checked = lesson.isPreview;
      durationInput.value = String(lesson.durationSeconds);
      templates.setText(page, 'course-title', lesson.course.title);

      currentVideo.hidden = false;
      currentVideo.textContent = 'Video hiện tại: ' + lesson.originalFileName + ' · ' +
        format.fileSize(lesson.fileSizeBytes) + ' · ' + format.clock(lesson.durationSeconds);
      videoPreview.dataset.currentUrl = lesson.videoUrl;
      showVideoPreview(lesson.videoUrl);
    } finally {
      lessonForm.setAttribute('aria-busy', 'false');
    }
  }

  videoInput.addEventListener('change', inspectSelectedVideo);
  cancelUploadButton.addEventListener('click', () => {
    if (uploadController) {
      uploadController.abort();
    }
  });

  CourseShare.form.handle(lessonForm, saveLesson);
  updateSubmitAvailability();

  async function loadCourseTitle() {
    const response = await CourseShare.api.get(MANAGE_URL + '/courses/' + courseId);
    templates.setText(page, 'course-title', response.data.title);
  }

  if (lessonId) {
    loadLesson();
  } else {
    loadCourseTitle();
  }
})(window.CourseShare);
