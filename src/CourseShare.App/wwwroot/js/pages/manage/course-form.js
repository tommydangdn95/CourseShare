(function (CourseShare) {
  'use strict';

  const COURSES_URL = '/api/manage/courses';
  const CATEGORIES_URL = '/api/categories';
  const INSTRUCTORS_URL = '/api/manage/instructors';

  const templates = CourseShare.templates;
  const format = CourseShare.format;

  const page = document.getElementById('courseEditor');
  const areaBasePath = page.dataset.areaBasePath;
  const courseId = page.dataset.courseId ? Number(page.dataset.courseId) : null;
  const isAdminArea = page.dataset.isAdminArea === 'true';
  const courseForm = document.getElementById('courseForm');
  const thumbnailInput = document.getElementById('thumbnail');
  const thumbnailPreview = document.getElementById('thumbnailPreview');
  const thumbnailPlaceholder = document.getElementById('thumbnailPlaceholder');
  const statusButton = document.getElementById('statusButton');
  const deleteButton = document.getElementById('deleteButton');

  let course = null;
  let thumbnailObjectUrl = null;

  function showThumbnail(imageUrl) {
    thumbnailPreview.hidden = !imageUrl;
    thumbnailPlaceholder.hidden = Boolean(imageUrl);
    if (imageUrl) {
      thumbnailPreview.src = imageUrl;
    }
  }

  function previewSelectedThumbnail() {
    const file = thumbnailInput.files[0];
    if (!file) {
      showThumbnail(course ? course.thumbnailUrl : null);
      return;
    }

    const imageError = CourseShare.mediaFile.checkImage(file, Number(thumbnailInput.dataset.maxSize));
    if (imageError) {
      thumbnailInput.value = '';
      CourseShare.formFeedback.showErrors(courseForm, { thumbnail: [imageError] });
      return;
    }

    if (thumbnailObjectUrl) {
      URL.revokeObjectURL(thumbnailObjectUrl);
    }
    thumbnailObjectUrl = URL.createObjectURL(file);
    showThumbnail(thumbnailObjectUrl);
  }

  function fillSelect(selectName, options, readValue, readLabel) {
    const select = courseForm.elements.namedItem(selectName);
    if (!select) {
      return;
    }
    options.forEach((option) => select.add(new Option(readLabel(option), String(readValue(option)))));
  }

  function setFieldValue(name, value) {
    const field = courseForm.elements.namedItem(name);
    if (field) {
      field.value = value === null || value === undefined ? '' : String(value);
    }
  }

  function renderHeader() {
    const statusBadge = templates.find(page, 'status');
    statusBadge.className = 'cs-badge ' + format.statusBadgeClass(course.status);
    statusBadge.textContent = format.statusLabel(course.status);
    templates.setText(page, 'lesson-count', course.lessonCount);
    templates.setAttribute(page, 'view-link', 'href', '/courses/' + encodeURIComponent(course.slug));

    const icon = document.createElement('i');
    icon.className = 'bi ' + CourseShare.courseActions.statusActionIcon(course.status);
    icon.setAttribute('aria-hidden', 'true');
    statusButton.replaceChildren(icon, document.createTextNode(' ' + CourseShare.courseActions.statusActionLabel(course.status)));
  }

  function fillForm() {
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
    const categoriesResponse = await CourseShare.api.get(CATEGORIES_URL);
    fillSelect('categoryId', categoriesResponse.data, (category) => category.id, (category) => category.name);

    if (isAdminArea) {
      const instructorsResponse = await CourseShare.api.get(INSTRUCTORS_URL);
      fillSelect('instructorId', instructorsResponse.data, (instructor) => instructor.id,
        (instructor) => instructor.fullName + ' (' + instructor.email + ')');
    }
  }

  async function loadCourse() {
    const response = await CourseShare.api.get(COURSES_URL + '/' + courseId);
    course = response.data;
    fillForm();
  }

  async function saveCourse() {
    const formData = CourseShare.formData.toFormData(courseForm);
    const url = courseId ? COURSES_URL + '/' + courseId : COURSES_URL;
    const response = courseId
      ? await CourseShare.api.put(url, formData, { silent: true })
      : await CourseShare.api.post(url, formData, { silent: true });

    if (!courseId) {
      CourseShare.toast.showOnNextPage(response.message + ' Hãy thêm bài giảng đầu tiên.', 'success');
      window.location.assign(areaBasePath + '/courses/' + response.data.id + '/lessons');
      return;
    }

    course = response.data;
    thumbnailInput.value = '';
    fillForm();
    CourseShare.toast.show(response.message, 'success');
  }

  async function toggleStatus() {
    statusButton.disabled = true;
    try {
      const outcome = await CourseShare.courseActions.changeStatus(course);
      course.status = outcome.status;
      renderHeader();
    } finally {
      statusButton.disabled = false;
    }
  }

  async function deleteCourse() {
    if (await CourseShare.courseActions.confirmAndDelete(course)) {
      window.location.assign(areaBasePath + '/courses');
    }
  }

  async function initialize() {
    try {
      await loadOptions();
      if (courseId) {
        await loadCourse();
        statusButton.addEventListener('click', toggleStatus);
        deleteButton.addEventListener('click', deleteCourse);
      }
    } finally {
      courseForm.setAttribute('aria-busy', 'false');
    }
  }

  thumbnailInput.addEventListener('change', previewSelectedThumbnail);
  CourseShare.form.handle(courseForm, saveCourse);
  initialize();
})(window.CourseShare);
