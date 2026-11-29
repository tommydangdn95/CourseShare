window.CourseShare = window.CourseShare || {};

(function (CourseShare) {
  'use strict';

  const COURSES_URL = '/api/manage/courses/';
  const PUBLISHED = 1;
  const HIDDEN = 2;
  const CONFLICT_STATUS = 409;

  function nextStatusFor(currentStatus) {
    return currentStatus === PUBLISHED ? HIDDEN : PUBLISHED;
  }

  function statusActionLabel(currentStatus) {
    return currentStatus === PUBLISHED ? 'Ẩn khóa học' : 'Xuất bản';
  }

  function statusActionIcon(currentStatus) {
    return currentStatus === PUBLISHED ? 'bi-eye-slash' : 'bi-send';
  }

  async function changeStatus(course) {
    const response = await CourseShare.api.post(COURSES_URL + course.id + '/status', { status: nextStatusFor(course.status) });
    CourseShare.toast.show(response.message, 'success');
    return response.data;
  }

  function isConflict(error) {
    return error instanceof CourseShare.AjaxError && error.status === CONFLICT_STATUS;
  }

  function requestDeletion(course, isConfirmed) {
    const url = COURSES_URL + course.id + (isConfirmed ? '?confirmed=true' : '');
    return CourseShare.api.delete(url, null, { silent: true });
  }

  function confirmFirstDeletion(course) {
    return CourseShare.confirmDialog.open({
      title: 'Xóa khóa học?',
      message: 'Khóa học "' + course.title + '" sẽ bị xóa khỏi danh sách. Bài giảng và tiến độ học vẫn được lưu lại trong hệ thống.',
      confirmText: 'Xóa khóa học',
      isDangerous: true
    });
  }

  function confirmDeletionWithStudents(conflictMessage) {
    return CourseShare.confirmDialog.open({
      title: 'Khóa học đang có học viên',
      message: conflictMessage + ' Bạn vẫn muốn xóa?',
      confirmText: 'Vẫn xóa',
      isDangerous: true
    });
  }

  async function deleteWithStudentCheck(course) {
    try {
      return await requestDeletion(course, false);
    } catch (error) {
      if (!isConflict(error)) {
        throw error;
      }

      const isConfirmedAgain = await confirmDeletionWithStudents(error.message);
      return isConfirmedAgain ? requestDeletion(course, true) : null;
    }
  }

  async function confirmAndDelete(course) {
    if (!await confirmFirstDeletion(course)) {
      return false;
    }

    try {
      const response = await deleteWithStudentCheck(course);
      if (!response) {
        return false;
      }

      CourseShare.toast.show(response.message, 'success');
      return true;
    } catch (error) {
      CourseShare.toast.show(error.message, 'error');
      return false;
    }
  }

  CourseShare.courseActions = {
    statusActionLabel,
    statusActionIcon,
    changeStatus,
    confirmAndDelete
  };
})(window.CourseShare);
