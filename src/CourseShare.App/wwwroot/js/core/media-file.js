const VIDEO_METADATA_TIMEOUT_MILLISECONDS = 10000;
const ALLOWED_VIDEO_TYPES = { '.mp4': 'video/mp4', '.webm': 'video/webm' };
const ALLOWED_IMAGE_TYPES = { '.jpg': 'image/jpeg', '.jpeg': 'image/jpeg', '.png': 'image/png', '.webp': 'image/webp' };

function fileExtensionOf(fileName) {
  const dotIndex = fileName.lastIndexOf('.');
  return dotIndex < 0 ? '' : fileName.slice(dotIndex).toLowerCase();
}

function checkCommonFileRules(file, allowedTypes, maximumBytes, messages) {
  const expectedType = allowedTypes[fileExtensionOf(file.name)];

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
    return messages.tooLarge(toMegabytes(maximumBytes), toMegabytes(file.size));
  }

  return null;
}

function readVideoDuration(file) {
  return new Promise((resolve, reject) => {
    const objectUrl = URL.createObjectURL(file);
    const $video = $('<video>', { preload: 'metadata' });
    const video = $video[0];

    const timerId = window.setTimeout(() => finish(null), VIDEO_METADATA_TIMEOUT_MILLISECONDS);

    function finish(durationSeconds) {
      window.clearTimeout(timerId);
      $video.off();
      video.removeAttribute('src');
      video.load();
      URL.revokeObjectURL(objectUrl);

      if (durationSeconds === null || !Number.isFinite(durationSeconds)) {
        reject(new Error('File video bị lỗi hoặc trình duyệt không đọc được.'));
      } else {
        resolve(Math.round(durationSeconds));
      }
    }

    $video.one('loadedmetadata', () => finish(video.duration));
    $video.one('error', () => finish(null));
    video.src = objectUrl;
  });
}

async function inspectVideoFile(file, maximumBytes) {
  const ruleError = checkCommonFileRules(file, ALLOWED_VIDEO_TYPES, maximumBytes, {
    unsupportedType: 'Chỉ hỗ trợ video MP4 hoặc WebM.',
    tooLarge: (limit, actual) => 'Video vượt quá ' + limit + 'MB (file của bạn: ' + actual + 'MB).'
  });

  if (ruleError) {
    throw new Error(ruleError);
  }

  const durationSeconds = await readVideoDuration(file);
  return { durationSeconds };
}

function checkImageFile(file, maximumBytes) {
  return checkCommonFileRules(file, ALLOWED_IMAGE_TYPES, maximumBytes, {
    unsupportedType: 'Chỉ hỗ trợ ảnh JPG, PNG hoặc WebP.',
    tooLarge: (limit, actual) => 'Ảnh vượt quá ' + limit + 'MB (file của bạn: ' + actual + 'MB).'
  });
}
