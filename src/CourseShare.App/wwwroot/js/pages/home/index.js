(function (CourseShare) {
  'use strict';

  const HOME_URL = '/api/home';
  const SKELETON_CARD_COUNT = 4;

  const newestContainer = document.getElementById('newestCourses');
  const popularContainer = document.getElementById('popularCourses');
  const recentlyViewedSection = document.getElementById('recentlyViewedSection');
  const recentlyViewedContainer = document.getElementById('recentlyViewedCourses');
  const categoryChips = document.getElementById('categoryChips');

  function renderCategoryChips(categories) {
    const chips = categories
      .filter((category) => category.publishedCourseCount > 0)
      .map((category) => {
        const chip = document.createElement('a');
        chip.className = 'cs-chip';
        chip.href = '/courses?categoryId=' + category.id;
        chip.textContent = category.name + ' (' + category.publishedCourseCount + ')';
        return chip;
      });

    categoryChips.replaceChildren(...chips);
  }

  function renderPublishedCount(publishedCourseCount) {
    CourseShare.templates.setText(document, 'published-count', CourseShare.format.number(publishedCourseCount));
  }

  function renderSections(homePage) {
    const emptyCatalog = {
      message: 'Chưa có khóa học nào được xuất bản.',
      actionText: 'Xem danh sách khóa học',
      actionUrl: '/courses'
    };

    CourseShare.courseCard.renderGrid(newestContainer, homePage.newestCourses, emptyCatalog);
    CourseShare.courseCard.renderGrid(popularContainer, homePage.popularCourses, emptyCatalog);

    const hasRecentlyViewed = homePage.recentlyViewedCourses.length > 0;
    recentlyViewedSection.hidden = !hasRecentlyViewed;
    if (hasRecentlyViewed) {
      CourseShare.courseCard.renderGrid(recentlyViewedContainer, homePage.recentlyViewedCourses);
    }
  }

  async function loadHomePage() {
    CourseShare.courseCard.renderSkeleton(newestContainer, SKELETON_CARD_COUNT);
    CourseShare.courseCard.renderSkeleton(popularContainer, SKELETON_CARD_COUNT);

    try {
      const response = await CourseShare.api.get(HOME_URL);
      renderPublishedCount(response.data.publishedCourseCount);
      renderCategoryChips(response.data.categories);
      renderSections(response.data);
    } catch {
      newestContainer.replaceChildren();
      popularContainer.replaceChildren();
    } finally {
      CourseShare.courseCard.finishLoading(newestContainer);
      CourseShare.courseCard.finishLoading(popularContainer);
    }
  }

  loadHomePage();
})(window.CourseShare);
