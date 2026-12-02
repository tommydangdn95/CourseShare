$(function () {
    getListLesson();

    $('#listLesson').on('click', '.js-delete-lesson', function () {
        onDeleteLesson($(this).data('lessonId'), $(this).data('lessonTitle'));
    });
});

function getLessonBaseUrl() {
    return $('#listLesson').data('baseUrl');
}

function getLessonCourseId() {
    return $('#listLesson').data('courseId');
}

async function getListLesson() {
    const $listLesson = $('#listLesson');
    addLoadingSpin($listLesson);

    try {
        $listLesson.html(await loadHtml(getLessonBaseUrl() + '/getlist', { CourseId: getLessonCourseId() }));
        enableLessonReordering();
    } catch (error) {
        $listLesson.empty();
        notifyError('Không tải được bài giảng', getErrorMessage(error));
    }
}

function findLessonRows() {
    return $('#listLesson').find('tr[data-lesson-id]');
}

function enableLessonReordering() {
    const $sortableBody = $('#listLesson').find('.js-sortable-lessons');
    if ($sortableBody.length === 0 || findLessonRows().length < 2) {
        return;
    }

    Sortable.create($sortableBody[0], {
        handle: '.cs-drag-handle',
        animation: 120,
        onEnd: function (sortEvent) {
            if (sortEvent.oldIndex !== sortEvent.newIndex) {
                onReorderLesson();
            }
        }
    });
}

async function onReorderLesson() {
    const lessonIds = findLessonRows().toArray().map(function (row) {
        return $(row).data('lessonId');
    });
    findLessonRows().each(function (index, row) {
        $(row).find('.js-lesson-order').text(String(index + 1));
    });

    try {
        const response = await sendApiRequest(getLessonBaseUrl() + '/reorder', { CourseId: getLessonCourseId(), LessonIds: lessonIds });
        notifySuccess(response.message);
    } catch (error) {
        notifyError('Không lưu được thứ tự', getErrorMessage(error));
        await getListLesson();
    }
}

async function onDeleteLesson(lessonId, lessonTitle) {
    const isConfirmed = await confirmAction('Xóa bài giảng?',
        'Bài "' + lessonTitle + '" sẽ bị xóa khỏi khóa học. Tiến độ học của bài này cũng bị xóa.', 'Xóa bài giảng');
    if (!isConfirmed) {
        return;
    }

    try {
        const response = await sendApiRequest(getLessonBaseUrl() + '/delete', { LessonId: lessonId });
        notifySuccess(response.message);
        await getListLesson();
    } catch (error) {
        notifyError('Không xóa được bài giảng', getErrorMessage(error));
    }
}
