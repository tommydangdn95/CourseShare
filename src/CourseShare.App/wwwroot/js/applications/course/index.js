let currentCoursePage = 1;

$(function () {
    getListCourse();

    $('#courseFilter').on('submit', (submitEvent) => submitEvent.preventDefault());
    $('#courseKeyword').on('input', debounce(() => getListCourse(1), SEARCH_DEBOUNCE_MILLISECONDS));
    $('#courseStatus, #courseInstructor').on('change', () => getListCourse(1));

    $('#listCourse').on('click', '[data-page]', function () {
        getListCourse(Number($(this).data('page')));
    });
    $('#listCourse').on('click', '.js-update-course-status', function () {
        onUpdateCourseStatus($(this).data('courseId'), $(this).data('courseTitle'), Number($(this).data('status')));
    });
    $('#listCourse').on('click', '.js-delete-course', function () {
        onDeleteCourse($(this).data('courseId'), $(this).data('courseTitle'));
    });
});

function getCourseBaseUrl() {
    return $('#listCourse').data('baseUrl');
}

async function getListCourse(page = 1) {
    currentCoursePage = page;
    const $listCourse = $('#listCourse');
    addLoadingSpin($listCourse);

    try {
        const request = {
            Keyword: $('#courseKeyword').val(),
            Status: $('#courseStatus').val(),
            InstructorId: $('#courseInstructor').val(),
            Page: page
        };
        $listCourse.html(await loadHtml(getCourseBaseUrl() + '/getlist', request));
    } catch (error) {
        $listCourse.empty();
        notifyError('Không tải được khóa học', getErrorMessage(error));
    }
}

async function onUpdateCourseStatus(courseId, courseTitle, status) {
    const isPublishing = status === COURSE_STATUS.PUBLISHED;
    const isConfirmed = await confirmAction(
        isPublishing ? 'Xuất bản khóa học?' : 'Ẩn khóa học?',
        isPublishing
            ? '"' + courseTitle + '" sẽ hiện ở danh sách công khai.'
            : '"' + courseTitle + '" sẽ không hiện công khai và học viên đã đăng ký tạm thời không học được.',
        isPublishing ? 'Xuất bản' : 'Ẩn khóa học',
        !isPublishing);
    if (!isConfirmed) {
        return;
    }

    try {
        const response = await sendApiRequest(getCourseBaseUrl() + '/updatestatus', { CourseId: courseId, Status: status });
        notifySuccess(response.message);
        await getListCourse(currentCoursePage);
    } catch (error) {
        notifyError('Không đổi được trạng thái', getErrorMessage(error));
    }
}

async function onDeleteCourse(courseId, courseTitle) {
    const isConfirmed = await confirmAction('Xóa khóa học?', '"' + courseTitle + '" sẽ bị xóa khỏi hệ thống.', 'Xóa');
    if (!isConfirmed) {
        return;
    }

    try {
        await deleteCourseRequest(courseId, false);
    } catch (error) {
        await onDeleteCourseFailed(courseId, error);
    }
}

async function onDeleteCourseFailed(courseId, error) {
    if (error.status !== 409) {
        notifyError('Không xóa được khóa học', getErrorMessage(error));
        return;
    }

    const isConfirmedAgain = await confirmAction('Khóa học đang có học viên', error.message, 'Vẫn xóa');
    if (!isConfirmedAgain) {
        return;
    }

    try {
        await deleteCourseRequest(courseId, true);
    } catch (secondError) {
        notifyError('Không xóa được khóa học', getErrorMessage(secondError));
    }
}

async function deleteCourseRequest(courseId, isConfirmed) {
    const response = await sendApiRequest(getCourseBaseUrl() + '/delete', { CourseId: courseId, IsConfirmed: isConfirmed });
    notifySuccess(response.message);
    await getListCourse(currentCoursePage);
}
