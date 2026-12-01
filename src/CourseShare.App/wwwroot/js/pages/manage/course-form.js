$(function () {
  const COURSES_API_URL = '/api/manage/courses';
  const CATEGORIES_API_URL = '/api/categories';
  const INSTRUCTORS_API_URL = '/api/manage/instructors';
  const PUBLISHED_STATUS = 1;
  const HIDDEN_STATUS = 2;

  const $editor = $('#courseEditor');
  const areaBasePath = $editor.attr('data-area-base-path');
  const courseId = $editor.attr('data-course-id') ? Number($editor.attr('data-course-id')) : null;
  const isAdminArea = $editor.attr('data-is-admin-area') === 'true';
  const $courseForm = $('#courseForm');
  const $thumbnailInput = $('#thumbnail');
  const $thumbnailPreview = $('#thumbnailPreview');
  const $thumbnailPlaceholder = $('#thumbnailPlaceholder');
  const $statusButton = $('#statusButton');
  const $deleteButton = $('#deleteButton');

  let course = null;
  let thumbnailObjectUrl = null;

  function showThumbnail(imageUrl) {
    $thumbnailPreview.prop('hidden', !imageUrl);
    $thumbnailPlaceholder.prop('hidden', Boolean(imageUrl));
    if (imageUrl) {
      $thumbnailPreview.attr('src', imageUrl);
    }
  }

  function previewSelectedThumbnail() {
    const file = $thumbnailInput[0].files[0];
    if (!file) {
      showThumbnail(course ? course.thumbnailUrl : null);
      return;
    }

    const imageError = checkImageFile(file, Number($thumbnailInput.data('maxSize')));
    if (imageError) {
      $thumbnailInput.val('');
      showFormErrors($courseForm, { thumbnail: [imageError] });
      return;
    }

    if (thumbnailObjectUrl) {
      URL.revokeObjectURL(thumbnailObjectUrl);
    }
    thumbnailObjectUrl = URL.createObjectURL(file);
    showThumbnail(thumbnailObjectUrl);
  }

  function fillSelect(selectName, options, readValue, readLabel) {
    const $select = $courseForm.find('[name="' + selectName + '"]');
    options.forEach((option) => {
      $select.append($('<option>', { value: String(readValue(option)) }).text(readLabel(option)));
    });
  }

  function setFieldValue(name, value) {
    $courseForm.find('[name="' + name + '"]').val(value === null || value === undefined ? '' : String(value));
  }

  function isPublished() {
    return course.status === PUBLISHED_STATUS;
  }

  function renderHeader() {
    $editor.find('[data-course-status]')
      .attr('class', 'cs-badge ' + courseStatusBadgeClass(course.status))
      .text(courseStatusLabel(course.status));
    $editor.find('[data-lesson-count]').text(String(course.lessonCount));
    $editor.find('[data-view-link]').attr('href', '/courses/' + encodeURIComponent(course.slug));

    $statusButton.find('i').attr('class', 'bi ' + (isPublished() ? 'bi-eye-slash' : 'bi-send'));
    $statusButton.find('[data-status-action-label]').text(isPublished() ? 'Ẩn khóa học' : 'Xuất bản');
  }

  function fillCourseForm() {
    setFieldValue('title', course.title);
    setFieldValue('categoryId', course.categoryId);
    setFieldValue('level', course.level);
    setFieldValue('instructorId', course.instructorId);
    setFieldValue('shortDescription', course.shortDescription);
    setFieldValue('description', course.description);
    showThumbnail(course.thumbnailUrl);
    renderHeader();
  }

  async function loadOptions() {
    const categoriesResponse = await ajaxGet(CATEGORIES_API_URL);
    fillSelect('categoryId', categoriesResponse.data, (category) => category.id, (category) => category.name);

    if (isAdminArea) {
      const instructorsResponse = await ajaxGet(INSTRUCTORS_API_URL);
      fillSelect('instructorId', instructorsResponse.data, (instructor) => instructor.id,
        (instructor) => instructor.fullName + ' (' + instructor.email + ')');
    }
  }

  async function loadCourse() {
    const response = await ajaxGet(COURSES_API_URL + '/' + courseId);
    course = response.data;
    fillCourseForm();
  }

  async function saveCourse() {
    const formData = buildFormData($courseForm);
    const response = courseId
      ? await ajaxPut(COURSES_API_URL + '/' + courseId, formData, { silent: true })
      : await ajaxPost(COURSES_API_URL, formData, { silent: true });

    if (!courseId) {
      showToastOnNextPage(response.message + ' Hãy thêm bài giảng đầu tiên.', 'success');
      return navigateTo(areaBasePath + '/courses/' + response.data.id + '/lessons');
    }

    course = response.data;
    $thumbnailInput.val('');
    fillCourseForm();
    showToast(response.message, 'success');
    return null;
  }

  async function toggleStatus() {
    $statusButton.prop('disabled', true);
    try {
      const outcome = await changeCourseStatus(course.id, isPublished() ? HIDDEN_STATUS : PUBLISHED_STATUS);
      course.status = outcome.status;
      renderHeader();
    } finally {
      $statusButton.prop('disabled', false);
    }
  }

  async function deleteCurrentCourse() {
    if (await confirmAndDeleteCourse(course.id, course.title)) {
      window.location.assign(areaBasePath + '/courses');
    }
  }

  async function initializeCourseForm() {
    try {
      await loadOptions();
      if (courseId) {
        await loadCourse();
        $statusButton.on('click', toggleStatus);
        $deleteButton.on('click', deleteCurrentCourse);
      }
    } finally {
      $courseForm.attr('aria-busy', 'false');
    }
  }

  $thumbnailInput.on('change', previewSelectedThumbnail);
  handleFormSubmit($courseForm, saveCourse);
  initializeCourseForm();
});
