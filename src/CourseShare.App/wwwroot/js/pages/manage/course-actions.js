const MANAGE_COURSES_API_URL = '/api/manage/courses/';
const CONFLICT_STATUS = 409;

async function changeCourseStatus(courseId, nextStatus) {
  const response = await ajaxPost(MANAGE_COURSES_API_URL + courseId + '/status', { status: Number(nextStatus) });
  showToast(response.message, 'success');
  return response.data;
}

function isConflictError(error) {
  return error instanceof AjaxError && error.status === CONFLICT_STATUS;
}

function requestCourseDeletion(courseId, isConfirmed) {
  const url = MANAGE_COURSES_API_URL + courseId + (isConfirmed ? '?confirmed=true' : '');
  return ajaxDelete(url, null, { silent: true });
}

function confirmFirstCourseDeletion(courseTitle) {
  return openConfirmDialog({
    title: 'Xóa khóa học?',
    message: 'Khóa học "' + courseTitle + '" sẽ bị xóa khỏi danh sách. Bài giảng và tiến độ học vẫn được lưu lại trong hệ thống.',
    confirmText: 'Xóa khóa học',
    isDangerous: true
  });
}

function confirmCourseDeletionWithStudents(conflictMessage) {
  return openConfirmDialog({
    title: 'Khóa học đang có học viên',
    message: conflictMessage + ' Bạn vẫn muốn xóa?',
    confirmText: 'Vẫn xóa',
    isDangerous: true
  });
}

async function deleteCourseWithStudentCheck(courseId) {
  try {
    return await requestCourseDeletion(courseId, false);
  } catch (error) {
    if (!isConflictError(error)) {
      throw error;
    }

    const isConfirmedAgain = await confirmCourseDeletionWithStudents(error.message);
    return isConfirmedAgain ? requestCourseDeletion(courseId, true) : null;
  }
}

async function confirmAndDeleteCourse(courseId, courseTitle) {
  if (!await confirmFirstCourseDeletion(courseTitle)) {
    return false;
  }

  try {
    const response = await deleteCourseWithStudentCheck(courseId);
    if (!response) {
      return false;
    }

    showToast(response.message, 'success');
    return true;
  } catch (error) {
    showToast(error.message, 'error');
    return false;
  }
}
