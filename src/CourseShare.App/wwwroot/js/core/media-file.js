window.CourseShare = window.CourseShare || {};

(function (CourseShare) {
  'use strict';

  const METADATA_TIMEOUT_MILLISECONDS = 10000;
  const VIDEO_TYPES = { '.mp4': 'video/mp4', '.webm': 'video/webm' };
  const IMAGE_TYPES = { '.jpg': 'image/jpeg', '.jpeg': 'image/jpeg', '.png': 'image/png', '.webp': 'image/webp' };

  function extensionOf(fileName) {
    const dotIndex = fileName.lastIndexOf('.');
    return dotIndex < 0 ? '' : fileName.slice(dotIndex).toLowerCase();
  }

  function checkCommonRules(file, allowedTypes, maximumBytes, messages) {
    const extension = extensionOf(file.name);
    const expectedType = allowedTypes[extension];

    if (!expectedType) {
      return messages.unsupportedType;
    }

    if (file.type && file.type !== expectedType) {
      return messages.unsupportedType;
    }

    if (file.size === 0) {
      return 'File rỗng.';
    }

    if (file.size > maximumBytes) {
      return messages.tooLarge(CourseShare.format.megabytes(maximumBytes), CourseShare.format.megabytes(file.size));
    }

    return null;
  }

  function readVideoDuration(file) {
    return new Promise((resolve, reject) => {
      const objectUrl = URL.createObjectURL(file);
      const video = document.createElement('video');
      video.preload = 'metadata';

      const timerId = window.setTimeout(() => finish(null), METADATA_TIMEOUT_MILLISECONDS);

      function finish(durationSeconds) {
        window.clearTimeout(timerId);
        video.removeAttribute('src');
        video.load();
        URL.revokeObjectURL(objectUrl);

        if (durationSeconds === null || !Number.isFinite(durationSeconds)) {
          reject(new Error('File video bị lỗi hoặc trình duyệt không đọc được.'));
        } else {
          resolve(Math.round(durationSeconds));
        }
      }

      video.addEventListener('loadedmetadata', () => finish(video.duration), { once: true });
      video.addEventListener('error', () => finish(null), { once: true });
      video.src = objectUrl;
    });
  }

  async function inspectVideo(file, maximumBytes) {
    const ruleError = checkCommonRules(file, VIDEO_TYPES, maximumBytes, {
      unsupportedType: 'Chỉ hỗ trợ video MP4 hoặc WebM.',
      tooLarge: (limit, actual) => 'Video vượt quá ' + limit + 'MB (file của bạn: ' + actual + 'MB).'
    });

    if (ruleError) {
      throw new Error(ruleError);
    }

    const durationSeconds = await readVideoDuration(file);
    return { durationSeconds };
  }

  function checkImage(file, maximumBytes) {
    return checkCommonRules(file, IMAGE_TYPES, maximumBytes, {
      unsupportedType: 'Chỉ hỗ trợ ảnh JPG, PNG hoặc WebP.',
      tooLarge: (limit, actual) => 'Ảnh vượt quá ' + limit + 'MB (file của bạn: ' + actual + 'MB).'
    });
  }

  CourseShare.mediaFile = {
    inspectVideo,
    checkImage
  };
})(window.CourseShare);
