$(function () {
  const PROFILE_API_URL = '/api/account/profile';

  const $profileForm = $('#profileForm');
  const $avatarInput = $('#avatar');
  const $avatarPreview = $('#avatarPreview');
  const $avatarInitials = $('#avatarInitials');

  let avatarObjectUrl = null;

  function initialsOf(fullName) {
    const nameParts = fullName.split(' ').filter(Boolean);
    if (nameParts.length === 0) {
      return '?';
    }
    const lastInitial = nameParts.length > 1 ? nameParts[nameParts.length - 1].charAt(0) : '';
    return (nameParts[0].charAt(0) + lastInitial).toUpperCase();
  }

  function showAvatar(imageUrl, fullName) {
    $avatarPreview.prop('hidden', !imageUrl);
    $avatarInitials.prop('hidden', Boolean(imageUrl));
    if (imageUrl) {
      $avatarPreview.attr('src', imageUrl);
    }
    $avatarInitials.text(initialsOf(fullName));
  }

  function fillProfileForm(profile) {
    $profileForm.find('[name="fullName"]').val(profile.fullName);
    $profileForm.find('[name="bio"]').val(profile.bio || '');
    $('[data-profile-email]').text(profile.email);
    $('[data-profile-role]').text(roleLabel(profile.role));
    showAvatar(profile.avatarUrl, profile.fullName);
  }

  function previewSelectedAvatar() {
    const file = $avatarInput[0].files[0];
    if (!file) {
      return;
    }

    const imageError = checkImageFile(file, Number($avatarInput.data('maxSize')));
    if (imageError) {
      $avatarInput.val('');
      showFormErrors($profileForm, { avatar: [imageError] });
      return;
    }

    if (avatarObjectUrl) {
      URL.revokeObjectURL(avatarObjectUrl);
    }
    avatarObjectUrl = URL.createObjectURL(file);
    showAvatar(avatarObjectUrl, $profileForm.find('[name="fullName"]').val());
  }

  async function loadProfile() {
    try {
      const response = await ajaxGet(PROFILE_API_URL);
      fillProfileForm(response.data);
    } finally {
      $profileForm.attr('aria-busy', 'false');
    }
  }

  $avatarInput.on('change', previewSelectedAvatar);

  handleFormSubmit($profileForm, async () => {
    const response = await ajaxPut(PROFILE_API_URL, buildFormData($profileForm), { silent: true });
    showToastOnNextPage(response.message, 'success');
    return navigateTo(window.location.pathname);
  });

  loadProfile();
});
