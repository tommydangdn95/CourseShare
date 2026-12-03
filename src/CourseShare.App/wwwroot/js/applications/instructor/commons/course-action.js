var COURSE_BASE_URL = '/instructor/course';
var HTTP_STATUS_CONFLICT = 409;

async function updateCourseStatus(courseId, courseTitle, status) {
    const isPublishing = status === COURSE_STATUS.PUBLISHED;
    const isConfirmed = await confirmAction(
        isPublishing ? 'Xuất bản khóa học?' : 'Ẩn khóa học?',
        isPublishing
            ? '"' + courseTitle + '" sẽ hiện ở danh sách công khai.'
            : '"' + courseTitle + '" sẽ không hiện công khai và học viên đã đăng ký tạm thời không học được.',
        isPublishing ? 'Xuất bản' : 'Ẩn khóa học',
        !isPublishing);
    if (!isConfirmed) {
        return null;
    }

    try {
        return await sendApiRequest(COURSE_BASE_URL + '/updatestatus', { CourseId: courseId, Status: status });
    } catch (error) {
        notifyError('Không đổi được trạng thái', getErrorMessage(error));
        return null;
    }
}

async function deleteCourse(courseId, courseTitle) {
    const isConfirmed = await confirmAction('Xóa khóa học?', '"' + courseTitle + '" sẽ bị xóa khỏi hệ thống.', 'Xóa');
    if (!isConfirmed) {
        return null;
    }

    try {
        return await sendDeleteCourseRequest(courseId, false);
    } catch (error) {
        return await confirmDeleteCourseWithStudents(courseId, error);
    }
}

async function confirmDeleteCourseWithStudents(courseId, error) {
    if (error.status !== HTTP_STATUS_CONFLICT) {
        notifyError('Không xóa được khóa học', getErrorMessage(error));
        return null;
    }

    const isConfirmedAgain = await confirmAction('Khóa học đang có học viên', error.message, 'Vẫn xóa');
    if (!isConfirmedAgain) {
        return null;
    }

    try {
        return await sendDeleteCourseRequest(courseId, true);
    } catch (secondError) {
        notifyError('Không xóa được khóa học', getErrorMessage(secondError));
        return null;
    }
}

function sendDeleteCourseRequest(courseId, isConfirmed) {
    return sendApiRequest(COURSE_BASE_URL + '/delete', { CourseId: courseId, IsConfirmed: isConfirmed });
}
