var LESSON_COMPLETED_LABEL = 'Đã học · Bỏ đánh dấu';
var LESSON_NOT_COMPLETED_LABEL = 'Đánh dấu đã học';

$(function () {
    getLearningLesson();

    $('#learningLesson').on('click', '.js-toggle-lesson-complete', function () {
        onToggleLessonComplete($(this), false);
    });
});

async function getLearningLesson() {
    const $learningLesson = $('#learningLesson');
    const requestedLessonId = $learningLesson.data('lessonId');

    try {
        const request = { CourseSlug: $learningLesson.data('courseSlug'), LessonId: requestedLessonId };
        $learningLesson.html(await loadHtml('/learning/getlesson', request));
        syncLearningPage(requestedLessonId);
        $learningLesson.find('.js-lesson-video').on('ended', onLessonVideoEnded);
    } catch (error) {
        $learningLesson.empty();
        notifyError('Không tải được bài học', getErrorMessage(error));
    }
}

function syncLearningPage(requestedLessonId) {
    const $learningLesson = $('#learningLesson');
    const $layout = $learningLesson.find('[data-current-lesson-id]');
    document.title = $layout.data('lessonTitle') + ' · ' + $learningLesson.data('courseTitle') + ' · CourseShare';

    if (!requestedLessonId) {
        const lessonUrl = '/learning/learn/' + encodeURIComponent($learningLesson.data('courseSlug')) + '/' + $layout.data('currentLessonId');
        window.history.replaceState(null, '', lessonUrl);
    }
}

function onLessonVideoEnded() {
    const $completeButton = $('#learningLesson .js-toggle-lesson-complete');
    if ($completeButton.length > 0 && $completeButton.attr('data-completed') !== 'true') {
        onToggleLessonComplete($completeButton, true);
    }
}

async function onToggleLessonComplete($completeButton, isAutomatic) {
    const isCompleted = $completeButton.attr('data-completed') === 'true';
    const url = isCompleted ? '/learning/uncomplete' : '/learning/complete';
    $completeButton.prop('disabled', true);

    try {
        const response = await sendApiRequest(url, { LessonId: $completeButton.data('lessonId') });
        renderLessonProgress(response.data);
        renderLessonCompleteButton($completeButton, !isCompleted);
        if (!isAutomatic) {
            notifySuccess(response.message);
        }
    } catch (error) {
        notifyError('Không lưu được tiến độ', getErrorMessage(error));
    } finally {
        $completeButton.prop('disabled', false);
    }
}

function renderLessonCompleteButton($completeButton, isCompleted) {
    $completeButton
        .attr('data-completed', String(isCompleted))
        .toggleClass('btn-primary', !isCompleted)
        .toggleClass('btn-outline-secondary', isCompleted);
    $completeButton.find('.js-complete-label').text(isCompleted ? LESSON_COMPLETED_LABEL : LESSON_NOT_COMPLETED_LABEL);
}

function renderLessonProgress(progress) {
    const $learningLesson = $('#learningLesson');
    $learningLesson.find('.js-progress-bar').css('width', progress.progressPercent + '%');
    $learningLesson.find('.js-progress-track').attr('aria-valuenow', String(progress.progressPercent));
    $learningLesson.find('.js-progress-text').text(progress.completedLessonCount + '/' + progress.lessonCount + ' bài');

    const completedLessonIds = new Set(progress.completedLessonIds.map(String));
    $learningLesson.find('.cs-learn-lesson[data-lesson-id]').each(function (index, lessonLink) {
        const $lessonLink = $(lessonLink);
        $lessonLink.toggleClass('is-completed', completedLessonIds.has(String($lessonLink.data('lessonId'))));
    });
}
