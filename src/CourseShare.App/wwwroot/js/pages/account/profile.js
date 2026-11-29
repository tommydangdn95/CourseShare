(function (CourseShare) {
  'use strict';

  const PROFILE_URL = '/api/account/profile';

  const templates = CourseShare.templates;
  const profileForm = document.getElementById('profileForm');
  const avatarInput = document.getElementById('avatar');
  const avatarPreview = document.getElementById('avatarPreview');
  const avatarInitials = document.getElementById('avatarInitials');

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
    avatarPreview.hidden = !imageUrl;
    avatarInitials.hidden = Boolean(imageUrl);
    if (imageUrl) {
      avatarPreview.src = imageUrl;
    }
    avatarInitials.textContent = initialsOf(fullName);
  }

  function fillForm(profile) {
    profileForm.elements.namedItem('fullName').value = profile.fullName;
    profileForm.elements.namedItem('bio').value = profile.bio || '';
    templates.setText(document, 'email', profile.email);
    templates.setText(document, 'role', CourseShare.format.roleLabel(profile.role));
    showAvatar(profile.avatarUrl, profile.fullName);
  }

  function previewSelectedAvatar() {
    const file = avatarInput.files[0];
    if (!file) {
      return;
    }

    const imageError = CourseShare.mediaFile.checkImage(file, Number(avatarInput.dataset.maxSize));
    if (imageError) {
      avatarInput.value = '';
      CourseShare.formFeedback.showErrors(profileForm, { avatar: [imageError] });
      return;
    }

    if (avatarObjectUrl) {
      URL.revokeObjectURL(avatarObjectUrl);
    }
    avatarObjectUrl = URL.createObjectURL(file);
    showAvatar(avatarObjectUrl, profileForm.elements.namedItem('fullName').value);
  }

  async function loadProfile() {
    try {
      const response = await CourseShare.api.get(PROFILE_URL);
      fillForm(response.data);
    } finally {
      profileForm.setAttribute('aria-busy', 'false');
    }
  }

  avatarInput.addEventListener('change', previewSelectedAvatar);

  CourseShare.form.handle(profileForm, async () => {
    const response = await CourseShare.api.put(PROFILE_URL, CourseShare.formData.toFormData(profileForm), { silent: true });
    CourseShare.toast.showOnNextPage(response.message, 'success');
    window.location.reload();
  });

  loadProfile();
})(window.CourseShare);
