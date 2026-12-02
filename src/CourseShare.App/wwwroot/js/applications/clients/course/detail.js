$(function () {
    getCourseDetail();

    $('#courseDetail').on('click', '.js-enroll-course', function () {
        onEnrollCourse($(this));
    });
    $('#courseDetail').on('click', '.js-cancel-enrollment', function () {
        onCancelEnrollment($(this).data('courseId'), $(this).data('courseTitle'));
    });
    $('#courseDetail').on('click', '.js-preview-lesson', function () {
        onPreviewLesson($(this).data('lessonId'), $(this).data('lessonTitle'));
    });
    $('#lessonPreviewModal').on('hidden.bs.modal', onCloseLessonPreview);
});

async function getCourseDetail() {
    const $courseDetail = $('#courseDetail');

    try {
        $courseDetail.html(await loadHtml('/course/getdetail', { Slug: $courseDetail.data('slug') }));
    } catch (error) {
        $courseDetail.empty();
        notifyError('Không tải được khóa học', getErrorMessage(error));
    }
}

async function onEnrollCourse($enrollButton) {
    $enrollButton.prop('disabled', true);

    try {
        const response = await sendApiRequest('/enrollment/create', { CourseId: $enrollButton.data('courseId') });
        notifySuccess(response.message);
        await getCourseDetail();
    } catch (error) {
        $enrollButton.prop('disabled', false);
        notifyError('Không đăng ký được khóa học', getErrorMessage(error));
    }
}

async function onCancelEnrollment(courseId, courseTitle) {
    const isConfirmed = await confirmAction('Hủy đăng ký?',
        'Tiến độ học "' + courseTitle + '" sẽ bị xóa. Nếu đăng ký lại, bạn sẽ học lại từ đầu.', 'Hủy đăng ký');
    if (!isConfirmed) {
        return;
    }

    try {
        const response = await sendApiRequest('/enrollment/delete', { CourseId: courseId });
        notifySuccess(response.message);
        await getCourseDetail();
    } catch (error) {
        notifyError('Không hủy được đăng ký', getErrorMessage(error));
    }
}

function onPreviewLesson(lessonId, lessonTitle) {
    $('#lessonPreviewModalTitle').text('Xem thử: ' + lessonTitle);
    $('#lessonPreviewVideo').attr('src', '/media/video/' + lessonId);
    bootstrap.Modal.getOrCreateInstance('#lessonPreviewModal').show();
}

function onCloseLessonPreview() {
    const previewVideo = $('#lessonPreviewVideo')[0];
    previewVideo.pause();
    $(previewVideo).removeAttr('src');
    previewVideo.load();
}
