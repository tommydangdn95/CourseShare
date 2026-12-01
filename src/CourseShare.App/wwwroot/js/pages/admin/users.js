$(function () {
  const USERS_API_URL = '/api/admin/users';
  const TABLE_FRAGMENT_URL = '/fragments/admin/users';
  const SEARCH_DEBOUNCE_MILLISECONDS = 300;

  const $filterForm = $('#userFilters');
  const $tableContainer = $('#userTable');
  const $createDialogElement = $('#createUserDialog');
  const $createForm = $('#createUserForm');
  const createDialog = bootstrap.Modal.getOrCreateInstance($createDialogElement[0]);

  let currentPage = 1;

  function readUserFilters() {
    return {
      q: $filterForm.find('[name="q"]').val().trim(),
      role: $filterForm.find('[name="role"]').val(),
      status: $filterForm.find('[name="status"]').val(),
      page: currentPage
    };
  }

  function loadUsers() {
    return loadFragment($tableContainer, TABLE_FRAGMENT_URL, readUserFilters());
  }

  function reloadFromFirstPage() {
    currentPage = 1;
    loadUsers();
  }

  function userApiUrl(userId, action) {
    return USERS_API_URL + '/' + encodeURIComponent(userId) + action;
  }

  async function changeRole($roleSelect) {
    $roleSelect.prop('disabled', true);
    try {
      const response = await ajaxPost(userApiUrl($roleSelect.attr('data-user-id'), '/role'), { role: $roleSelect.val() });
      showToast(response.message, 'success');
      await loadUsers();
    } catch {
      $roleSelect.val($roleSelect.attr('data-current-role'));
      $roleSelect.prop('disabled', false);
    }
  }

  async function sendLockRequest($button, action) {
    $button.prop('disabled', true);
    try {
      const response = await ajaxPost(userApiUrl($button.attr('data-user-id'), action));
      showToast(response.message, 'success');
      await loadUsers();
    } catch {
      $button.prop('disabled', false);
    }
  }

  async function lockUser($button) {
    const isConfirmed = await openConfirmDialog({
      title: 'Khóa tài khoản?',
      message: $button.attr('data-user-name') + ' sẽ bị đăng xuất và không đăng nhập được cho đến khi được mở khóa.',
      confirmText: 'Khóa tài khoản',
      isDangerous: true
    });
    if (isConfirmed) {
      await sendLockRequest($button, '/lock');
    }
  }

  function openCreateDialog() {
    $createForm[0].reset();
    clearFormErrors($createForm);
    createDialog.show();
  }

  async function createUser(formValues) {
    const response = await ajaxPost(USERS_API_URL, formValues, { silent: true });
    createDialog.hide();
    showToast(response.message + ' ' + response.data.fullName + ' (' + response.data.email + ').', 'success');
    reloadFromFirstPage();
  }

  onFragmentAction($tableContainer, 'change-role', changeRole);
  onFragmentAction($tableContainer, 'lock-user', lockUser);
  onFragmentAction($tableContainer, 'unlock-user', ($button) => sendLockRequest($button, '/unlock'));
  onFragmentAction($tableContainer, 'go-to-page', ($button) => {
    currentPage = Number($button.data('page'));
    loadUsers();
  });

  $('#createUserButton').on('click', openCreateDialog);
  $createDialogElement.on('shown.bs.modal', () => $createForm.find('[name="fullName"]').trigger('focus'));
  handleFormSubmit($createForm, createUser);

  $filterForm.on('submit', (submitEvent) => {
    submitEvent.preventDefault();
    reloadFromFirstPage();
  });
  $filterForm.find('[name="q"]').on('input', debounce(reloadFromFirstPage, SEARCH_DEBOUNCE_MILLISECONDS));
  $filterForm.find('select').on('change', reloadFromFirstPage);

  loadUsers();
});
