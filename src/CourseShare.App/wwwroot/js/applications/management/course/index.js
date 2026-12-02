let currentCoursePage = 1;

$(function () {
    getListCourse();

    $('#courseFilter').on('submit', onSearchCourse);
    $('#courseFilter').on('click', '.js-clear-filter', onClearCourseFilter);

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

function onSearchCourse(submitEvent) {
    submitEvent.preventDefault();
    getListCourse(1);
}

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
    const response = await updateCourseStatus(getCourseBaseUrl(), courseId, courseTitle, status);
    if (response) {
        notifySuccess(response.message);
        await getListCourse(currentCoursePage);
    }
}

async function onDeleteCourse(courseId, courseTitle) {
    const response = await deleteCourse(getCourseBaseUrl(), courseId, courseTitle);
    if (response) {
        notifySuccess(response.message);
        await getListCourse(currentCoursePage);
    }
}

function onClearCourseFilter() {
    resetFilterForm($('#courseFilter'));
    getListCourse(1);
}
