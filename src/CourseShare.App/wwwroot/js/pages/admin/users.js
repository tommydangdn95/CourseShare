(function (CourseShare) {
  'use strict';

  const USERS_URL = '/api/admin/users';
  const ADMIN_ROLE = 'Admin';
  const SEARCH_DEBOUNCE_MILLISECONDS = 300;

  const templates = CourseShare.templates;
  const format = CourseShare.format;

  const filterForm = document.getElementById('userFilters');
  const rowsContainer = document.getElementById('userRows');
  const paginationContainer = document.getElementById('userPagination');
  const summary = document.getElementById('userSummary');

  let currentPage = 1;

  function readFilters() {
    return {
      q: filterForm.elements.namedItem('q').value.trim(),
      role: filterForm.elements.namedItem('role').value,
      status: filterForm.elements.namedItem('status').value
    };
  }

  function initialsOf(fullName) {
    const nameParts = fullName.split(' ').filter(Boolean);
    if (nameParts.length === 0) {
      return '?';
    }
    const lastInitial = nameParts.length > 1 ? nameParts[nameParts.length - 1].charAt(0) : '';
    return (nameParts[0].charAt(0) + lastInitial).toUpperCase();
  }

  function isChangeable(user) {
    return user.role !== ADMIN_ROLE && !user.isCurrentUser;
  }

  function renderStatus(row, user) {
    const status = templates.find(row, 'status');
    status.className = 'cs-badge ' + (user.isLocked ? 'cs-badge-hidden' : 'cs-badge-published');
    status.textContent = user.isLocked ? 'Bị khóa' : 'Hoạt động';
  }

  function renderRoleControl(row, user) {
    const roleSelect = templates.find(row, 'role-select');
    const canChangeRole = user.role !== ADMIN_ROLE;

    roleSelect.hidden = !canChangeRole;
    templates.setVisible(row, 'role-text', !canChangeRole);
    templates.setText(row, 'role-text', format.roleLabel(user.role));
    roleSelect.value = user.role;
    roleSelect.setAttribute('aria-label', 'Vai trò của ' + user.fullName);
    roleSelect.addEventListener('change', () => changeRole(user, roleSelect));
  }

  function renderLockButton(row, user) {
    const lockButton = templates.find(row, 'lock-button');
    lockButton.hidden = !isChangeable(user);
    lockButton.textContent = user.isLocked ? 'Mở khóa' : 'Khóa';
    lockButton.setAttribute('aria-label', (user.isLocked ? 'Mở khóa ' : 'Khóa ') + user.fullName);
    lockButton.addEventListener('click', () => toggleLock(user, lockButton));
  }

  function renderRow(user) {
    const row = templates.clone('user-row-template');
    templates.setText(row, 'name', user.fullName);
    templates.setText(row, 'you', user.isCurrentUser ? '(bạn)' : '');
    templates.setText(row, 'email', user.email);
    templates.setText(row, 'initials', initialsOf(user.fullName));
    templates.setAttribute(row, 'avatar', 'src', user.avatarUrl);
    templates.setVisible(row, 'avatar', Boolean(user.avatarUrl));
    templates.setVisible(row, 'initials', !user.avatarUrl);
    templates.setText(row, 'created-at', format.date(user.createdAt));
    renderRoleControl(row, user);
    renderStatus(row, user);
    renderLockButton(row, user);
    return row;
  }

  function renderEmptyRow() {
    const row = templates.clone('empty-row-template');
    templates.setText(row, 'message', 'Không có người dùng nào phù hợp.');
    return row;
  }

  async function changeRole(user, roleSelect) {
    const previousRole = user.role;
    roleSelect.disabled = true;
    try {
      const response = await CourseShare.api.post(USERS_URL + '/' + encodeURIComponent(user.id) + '/role', { role: roleSelect.value });
      user.role = response.data.role;
      CourseShare.toast.show(response.message + ' ' + user.fullName + ' giờ là ' + format.roleLabel(user.role) + '.', 'success');
    } catch {
      roleSelect.value = previousRole;
    } finally {
      roleSelect.disabled = false;
    }
  }

  async function toggleLock(user, lockButton) {
    if (!user.isLocked) {
      const isConfirmed = await CourseShare.confirmDialog.open({
        title: 'Khóa tài khoản?',
        message: user.fullName + ' sẽ bị đăng xuất và không đăng nhập được cho đến khi được mở khóa.',
        confirmText: 'Khóa tài khoản',
        isDangerous: true
      });
      if (!isConfirmed) {
        return;
      }
    }

    lockButton.disabled = true;
    try {
      const action = user.isLocked ? '/unlock' : '/lock';
      const response = await CourseShare.api.post(USERS_URL + '/' + encodeURIComponent(user.id) + action);
      CourseShare.toast.show(response.message, 'success');
      await loadUsers();
    } catch {
      lockButton.disabled = false;
    }
  }

  async function loadUsers() {
    rowsContainer.setAttribute('aria-busy', 'true');
    try {
      const response = await CourseShare.api.get(USERS_URL, { ...readFilters(), page: currentPage });
      const pagedResult = response.data;
      summary.textContent = format.number(pagedResult.totalCount) + ' người dùng';
      rowsContainer.replaceChildren(...(pagedResult.items.length > 0 ? pagedResult.items.map(renderRow) : [renderEmptyRow()]));
      CourseShare.pagination.render(paginationContainer, pagedResult, (page) => {
        currentPage = page;
        loadUsers();
      });
    } finally {
      rowsContainer.setAttribute('aria-busy', 'false');
    }
  }

  function reloadFromFirstPage() {
    currentPage = 1;
    loadUsers();
  }

  filterForm.addEventListener('submit', (submitEvent) => {
    submitEvent.preventDefault();
    reloadFromFirstPage();
  });
  filterForm.elements.namedItem('q').addEventListener('input',
    CourseShare.timing.debounce(reloadFromFirstPage, SEARCH_DEBOUNCE_MILLISECONDS));
  filterForm.querySelectorAll('select').forEach((select) => select.addEventListener('change', reloadFromFirstPage));

  loadUsers();
})(window.CourseShare);
