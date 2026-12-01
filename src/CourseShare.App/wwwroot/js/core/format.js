const SECONDS_PER_MINUTE = 60;
const SECONDS_PER_HOUR = 3600;
const BYTES_PER_KILOBYTE = 1024;
const FILE_SIZE_UNITS = ['B', 'KB', 'MB', 'GB'];
const COURSE_STATUS_LABELS = ['Nháp', 'Đang xuất bản', 'Đã ẩn'];
const COURSE_STATUS_BADGE_CLASSES = ['cs-badge-draft', 'cs-badge-published', 'cs-badge-hidden'];
const ROLE_LABELS = { Admin: 'Admin', Instructor: 'Giảng viên', Student: 'Học viên' };
const DECIMAL_FORMATTER = new Intl.NumberFormat('vi-VN', { maximumFractionDigits: 1 });

function formatClock(totalSeconds) {
  const seconds = Math.max(0, Math.round(totalSeconds || 0));
  const hours = Math.floor(seconds / SECONDS_PER_HOUR);
  const minutes = Math.floor((seconds % SECONDS_PER_HOUR) / SECONDS_PER_MINUTE);
  const paddedSeconds = String(seconds % SECONDS_PER_MINUTE).padStart(2, '0');

  if (hours > 0) {
    return hours + ':' + String(minutes).padStart(2, '0') + ':' + paddedSeconds;
  }

  return minutes + ':' + paddedSeconds;
}

function formatFileSize(bytes) {
  let size = Math.max(0, bytes || 0);
  let unitIndex = 0;

  while (size >= BYTES_PER_KILOBYTE && unitIndex < FILE_SIZE_UNITS.length - 1) {
    size /= BYTES_PER_KILOBYTE;
    unitIndex++;
  }

  return DECIMAL_FORMATTER.format(size) + ' ' + FILE_SIZE_UNITS[unitIndex];
}

function toMegabytes(bytes) {
  return Math.ceil((bytes || 0) / (BYTES_PER_KILOBYTE * BYTES_PER_KILOBYTE));
}

function courseStatusLabel(status) {
  return COURSE_STATUS_LABELS[status] || '';
}

function courseStatusBadgeClass(status) {
  return COURSE_STATUS_BADGE_CLASSES[status] || COURSE_STATUS_BADGE_CLASSES[0];
}

function roleLabel(role) {
  return ROLE_LABELS[role] || role;
}
