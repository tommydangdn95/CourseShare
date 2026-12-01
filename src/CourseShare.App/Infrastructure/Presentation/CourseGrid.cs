using CourseShare.Services.ViewModels.Clients._CourseViewModels;

namespace CourseShare.App.Infrastructure.Presentation;

public sealed record CourseGrid(IReadOnlyList<CourseCardViewItem> Courses, EmptyState EmptyState);
