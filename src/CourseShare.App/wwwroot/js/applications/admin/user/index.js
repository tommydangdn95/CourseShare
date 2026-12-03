var USER_BASE_URL = '/admin/user';

let currentUserPage = 1;

var USER_RULES = {
    FullName: {
        required: true,
        maxlength: 100
    },
    Email: {
        required: true,
        email: true,
        maxlength: 256
    },
    Role: {
        required: true
    },
    Password: {
        required: true,
        rangelength: [8, 100],
        passwordPattern: true
    },
    ConfirmPassword: {
        required: true,
        equalTo: '#Password'
    }
};

var USER_MESSAGES = {
    FullName: {
        required: 'Vui lòng nhập họ tên.',
        maxlength: 'Họ tên tối đa 100 ký tự.'
    },
    Email: {
        required: 'Vui lòng nhập email.',
        email: 'Email không hợp lệ.',
        maxlength: 'Email tối đa 256 ký tự.'
    },
    Role: {
        required: 'Vui lòng chọn vai trò.'
    },
    Password: {
        required: 'Vui lòng nhập mật khẩu.',
        rangelength: 'Mật khẩu phải có từ 8 đến 100 ký tự.',
        passwordPattern: 'Mật khẩu phải có chữ hoa, chữ thường và chữ số.'
    },
    ConfirmPassword: {
        required: 'Vui lòng nhập lại mật khẩu.',
        equalTo: 'Mật khẩu nhập lại không khớp.'
    }
};

$(function () {
    getListUser();

    $('#userFilter').on('submit', onSearchUser);
    $('#userFilter').on('click', '.js-clear-filter', onClearUserFilter);

    $('#listUser').on('click', '[data-page]', function () {
        getListUser(Number($(this).data('page')));
    });
    $('#listUser').on('change', '.js-change-user-role', function () {
        onChangeUserRole($(this));
    });
    $('#listUser').on('click', '.js-lock-user', function () {
        onLockUser($(this).data('userId'), $(this).data('userName'));
    });
    $('#listUser').on('click', '.js-unlock-user', function () {
        onUnlockUser($(this).data('userId'), $(this).data('userName'));
    });

    $('.js-create-user').on('click', onShowUserForm);
    setupFormValidation($('#userForm'), USER_RULES, USER_MESSAGES);
    $('#userForm').on('submit', onSubmitUserForm);
});

function onSearchUser(submitEvent) {
    submitEvent.preventDefault();
    getListUser(1);
}

async function getListUser(page = 1) {
    currentUserPage = page;
    const $listUser = $('#listUser');
    addLoadingSpin($listUser);

    try {
        const request = {
            Keyword: $('#userKeyword').val(),
            Role: $('#userRole').val(),
            Status: $('#userStatus').val(),
            Page: page
        };
        $listUser.html(await loadHtml(USER_BASE_URL + '/getlist', request));
    } catch (error) {
        $listUser.empty();
        notifyError('Không tải được người dùng', getErrorMessage(error));
    }
}

function onShowUserForm() {
    const $userForm = $('#userForm');
    $userForm[0].reset();
    clearFieldErrors($userForm);
    $userForm.validate().resetForm();
    bootstrap.Modal.getOrCreateInstance('#userModal').show();
}

async function onSubmitUserForm(submitEvent) {
    submitEvent.preventDefault();
    const response = await submitAjaxForm($(this), 'Đang tạo tài khoản...');
    if (!response) {
        return;
    }

    bootstrap.Modal.getOrCreateInstance('#userModal').hide();
    notifySuccess(response.message);
    await getListUser(1);
}

async function onChangeUserRole($roleSelect) {
    const userName = $roleSelect.data('userName');
    const newRole = $roleSelect.val();
    const newRoleLabel = $roleSelect.find('option:selected').text();
    const isConfirmed = await confirmAction('Đổi vai trò?', 'Chuyển "' + userName + '" sang vai trò ' + newRoleLabel + '.', 'Đổi vai trò', false);
    if (!isConfirmed) {
        $roleSelect.val($roleSelect.data('currentRole'));
        return;
    }

    await sendUserCommand('/changerole', { UserId: $roleSelect.data('userId'), Role: newRole }, 'Không đổi được vai trò');
}

async function onLockUser(userId, userName) {
    const isConfirmed = await confirmAction('Khóa tài khoản?', '"' + userName + '" sẽ bị đăng xuất và không đăng nhập được nữa.', 'Khóa');
    if (isConfirmed) {
        await sendUserCommand('/lock', { UserId: userId }, 'Không khóa được tài khoản');
    }
}

async function onUnlockUser(userId, userName) {
    const isConfirmed = await confirmAction('Mở khóa tài khoản?', '"' + userName + '" sẽ đăng nhập lại được.', 'Mở khóa', false);
    if (isConfirmed) {
        await sendUserCommand('/unlock', { UserId: userId }, 'Không mở khóa được tài khoản');
    }
}

async function sendUserCommand(action, request, errorTitle) {
    try {
        const response = await sendApiRequest(USER_BASE_URL + action, request);
        notifySuccess(response.message);
    } catch (error) {
        notifyError(errorTitle, getErrorMessage(error));
    }

    await getListUser(currentUserPage);
}

function onClearUserFilter() {
    resetFilterForm($('#userFilter'));
    getListUser(1);
}
