var HTTP_STATUS_CONFLICT = 409;

async function getManagementSummary(summaryUrl) {
    const $dashboardSummary = $('#dashboardSummary');
    addLoadingSpin($dashboardSummary);

    try {
        $dashboardSummary.html(await loadHtml(summaryUrl));
    } catch (error) {
        $dashboardSummary.empty();
        notifyError('Không tải được số liệu', getErrorMessage(error));
    }
}

async function updateCourseStatus(courseBaseUrl, courseId, courseTitle, status) {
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
        return await sendApiRequest(courseBaseUrl + '/updatestatus', { CourseId: courseId, Status: status });
    } catch (error) {
        notifyError('Không đổi được trạng thái', getErrorMessage(error));
        return null;
    }
}

async function deleteCourse(courseBaseUrl, courseId, courseTitle) {
    const isConfirmed = await confirmAction('Xóa khóa học?', '"' + courseTitle + '" sẽ bị xóa khỏi hệ thống.', 'Xóa');
    if (!isConfirmed) {
        return null;
    }

    try {
        return await sendDeleteCourseRequest(courseBaseUrl, courseId, false);
    } catch (error) {
        return await confirmDeleteCourseWithStudents(courseBaseUrl, courseId, error);
    }
}

async function confirmDeleteCourseWithStudents(courseBaseUrl, courseId, error) {
    if (error.status !== HTTP_STATUS_CONFLICT) {
        notifyError('Không xóa được khóa học', getErrorMessage(error));
        return null;
    }

    const isConfirmedAgain = await confirmAction('Khóa học đang có học viên', error.message, 'Vẫn xóa');
    if (!isConfirmedAgain) {
        return null;
    }

    try {
        return await sendDeleteCourseRequest(courseBaseUrl, courseId, true);
    } catch (secondError) {
        notifyError('Không xóa được khóa học', getErrorMessage(secondError));
        return null;
    }
}

function sendDeleteCourseRequest(courseBaseUrl, courseId, isConfirmed) {
    return sendApiRequest(courseBaseUrl + '/delete', { CourseId: courseId, IsConfirmed: isConfirmed });
}
