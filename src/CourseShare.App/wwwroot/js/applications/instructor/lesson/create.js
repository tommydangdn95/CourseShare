var LESSON_VIDEO_EXTENSIONS = ['.mp4', '.webm'];
var LESSON_VIDEO_CONTENT_TYPES = ['video/mp4', 'video/webm'];
var VIDEO_METADATA_TIMEOUT_MILLISECONDS = 10000;

let lessonPreviewObjectUrl = null;

var CREATE_LESSON_RULES = {
    Title: {
        required: true,
        maxlength: 200
    },
    Content: {
        maxlength: 20000
    },
    Video: {
        required: true
    }
};

var CREATE_LESSON_MESSAGES = {
    Title: {
        required: 'Vui lòng nhập tên bài giảng.',
        maxlength: 'Tên bài giảng tối đa 200 ký tự.'
    },
    Content: {
        maxlength: 'Nội dung tối đa 20000 ký tự.'
    },
    Video: {
        required: 'Vui lòng chọn file video.'
    }
};

$(function () {
    setupFormValidation($('#createLessonForm'), CREATE_LESSON_RULES, CREATE_LESSON_MESSAGES);
    $('#createLessonForm').on('submit', onSubmitCreateLesson);
    $('#Video').on('change', onChangeLessonVideo);
});

async function onSubmitCreateLesson(submitEvent) {
    submitEvent.preventDefault();
    const $lessonForm = $(this);
    const response = await submitAjaxForm($lessonForm, 'Đang tải video lên...');
    if (response) {
        await notifySuccess(response.message);
        window.location.assign(response.data.redirectUrl);
    }
}

async function onChangeLessonVideo() {
    const $lessonForm = $('#createLessonForm');
    const $videoInput = $(this);
    const file = this.files[0];
    clearFieldError($lessonForm, 'Video');
    $('#videoInfo').text('');

    if (!file) {
        showLessonVideoPreview(null);
        return;
    }

    const errorMessage = validateLessonVideoFile(file, Number($videoInput.data('maxMegabytes')));
    if (errorMessage) {
        resetLessonVideo(errorMessage);
        return;
    }

    setLessonSubmitEnabled(false);
    $('#videoInfo').text('Đang đọc thông tin video...');

    try {
        const durationSeconds = await readVideoDuration(file);
        $('#DurationSeconds').val(String(durationSeconds));
        $('#videoInfo').text(file.name + ' · ' + formatFileSize(file.size) + ' · ' + formatClock(durationSeconds));
        showLessonVideoPreview(createLessonPreviewUrl(file));
    } catch (error) {
        resetLessonVideo(error.message);
    } finally {
        setLessonSubmitEnabled(true);
    }
}

function validateLessonVideoFile(file, maximumMegabytes) {
    const errorMessage = validateSelectedFile(file, LESSON_VIDEO_EXTENSIONS, maximumMegabytes, 'Chỉ hỗ trợ video MP4 hoặc WebM.');
    if (errorMessage) {
        return errorMessage;
    }

    return LESSON_VIDEO_CONTENT_TYPES.includes(file.type) ? null : 'Chỉ hỗ trợ video MP4 hoặc WebM.';
}

function readVideoDuration(file) {
    return new Promise(function (resolve, reject) {
        const objectUrl = URL.createObjectURL(file);
        const $probe = $('<video>', { preload: 'metadata' });
        const timeoutId = setTimeout(function () {
            finish(new Error('File video bị lỗi hoặc trình duyệt không đọc được.'));
        }, VIDEO_METADATA_TIMEOUT_MILLISECONDS);

        function finish(error, durationSeconds) {
            clearTimeout(timeoutId);
            URL.revokeObjectURL(objectUrl);
            $probe.off().removeAttr('src');
            if (error) {
                reject(error);
                return;
            }

            resolve(durationSeconds);
        }

        $probe.on('loadedmetadata', function () {
            const duration = $probe[0].duration;
            if (!Number.isFinite(duration) || duration <= 0) {
                finish(new Error('File video bị lỗi hoặc trình duyệt không đọc được.'));
                return;
            }

            finish(null, Math.round(duration));
        });
        $probe.on('error', function () {
            finish(new Error('File video bị lỗi hoặc trình duyệt không đọc được.'));
        });
        $probe.attr('src', objectUrl);
    });
}

function createLessonPreviewUrl(file) {
    if (lessonPreviewObjectUrl) {
        URL.revokeObjectURL(lessonPreviewObjectUrl);
    }

    lessonPreviewObjectUrl = URL.createObjectURL(file);
    return lessonPreviewObjectUrl;
}

function showLessonVideoPreview(videoUrl) {
    const $videoPreview = $('#videoPreview');
    $('#videoPreviewFrame').prop('hidden', !videoUrl);
    if (videoUrl) {
        $videoPreview.attr('src', videoUrl);
    } else {
        $videoPreview.removeAttr('src');
    }
}

function resetLessonVideo(errorMessage) {
    $('#Video').val('');
    $('#videoInfo').text('');
    showLessonVideoPreview(null);
    showFieldError($('#createLessonForm'), 'Video', errorMessage);
}

function setLessonSubmitEnabled(isEnabled) {
    $('#submitLessonButton').prop('disabled', !isEnabled);
}
