window.CourseShare = window.CourseShare || {};

(function (CourseShare) {
  'use strict';

  const SECONDS_PER_MINUTE = 60;
  const SECONDS_PER_HOUR = 3600;
  const BYTES_PER_KILOBYTE = 1024;
  const FILE_SIZE_UNITS = ['B', 'KB', 'MB', 'GB'];

  const LEVEL_LABELS = ['Cơ bản', 'Trung cấp', 'Nâng cao'];
  const STATUS_LABELS = ['Nháp', 'Đang xuất bản', 'Đã ẩn'];
  const STATUS_BADGE_CLASSES = ['cs-badge-draft', 'cs-badge-published', 'cs-badge-hidden'];
  const ROLE_LABELS = { Admin: 'Admin', Instructor: 'Giảng viên', Student: 'Học viên' };

  const numberFormatter = new Intl.NumberFormat('vi-VN');
  const decimalFormatter = new Intl.NumberFormat('vi-VN', { maximumFractionDigits: 1 });
  const dateFormatter = new Intl.DateTimeFormat('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' });

  function duration(totalSeconds) {
    const seconds = Math.max(0, Math.round(totalSeconds || 0));
    const hours = Math.floor(seconds / SECONDS_PER_HOUR);
    const minutes = Math.floor((seconds % SECONDS_PER_HOUR) / SECONDS_PER_MINUTE);

    if (hours > 0) {
      return minutes > 0 ? hours + ' giờ ' + minutes + ' phút' : hours + ' giờ';
    }

    if (minutes > 0) {
      return minutes + ' phút';
    }

    return seconds + ' giây';
  }

  function clock(totalSeconds) {
    const seconds = Math.max(0, Math.round(totalSeconds || 0));
    const hours = Math.floor(seconds / SECONDS_PER_HOUR);
    const minutes = Math.floor((seconds % SECONDS_PER_HOUR) / SECONDS_PER_MINUTE);
    const remainingSeconds = seconds % SECONDS_PER_MINUTE;
    const paddedSeconds = String(remainingSeconds).padStart(2, '0');

    if (hours > 0) {
      return hours + ':' + String(minutes).padStart(2, '0') + ':' + paddedSeconds;
    }

    return minutes + ':' + paddedSeconds;
  }

  function fileSize(bytes) {
    let size = Math.max(0, bytes || 0);
    let unitIndex = 0;

    while (size >= BYTES_PER_KILOBYTE && unitIndex < FILE_SIZE_UNITS.length - 1) {
      size /= BYTES_PER_KILOBYTE;
      unitIndex++;
    }

    return decimalFormatter.format(size) + ' ' + FILE_SIZE_UNITS[unitIndex];
  }

  function megabytes(bytes) {
    return Math.ceil((bytes || 0) / (BYTES_PER_KILOBYTE * BYTES_PER_KILOBYTE));
  }

  function date(isoDate) {
    return isoDate ? dateFormatter.format(new Date(isoDate)) : '';
  }

  function number(value) {
    return numberFormatter.format(value || 0);
  }

  function levelLabel(level) {
    return LEVEL_LABELS[level] || '';
  }

  function statusLabel(status) {
    return STATUS_LABELS[status] || '';
  }

  function statusBadgeClass(status) {
    return STATUS_BADGE_CLASSES[status] || STATUS_BADGE_CLASSES[0];
  }

  function roleLabel(role) {
    return ROLE_LABELS[role] || role;
  }

  function courseMeta(course) {
    return [course.lessonCount + ' bài', duration(course.totalDurationSeconds), levelLabel(course.level)].join(' · ');
  }

  CourseShare.format = {
    duration,
    clock,
    fileSize,
    megabytes,
    date,
    number,
    levelLabel,
    statusLabel,
    statusBadgeClass,
    roleLabel,
    courseMeta
  };
})(window.CourseShare);
