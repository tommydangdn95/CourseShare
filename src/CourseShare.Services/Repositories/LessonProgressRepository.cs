using CourseShare.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseShare.Services.Repositories;

public class LessonProgressRepository : ILessonProgressRepository
{
    private readonly AppDbContext _dbContext;

    public LessonProgressRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> CreateAsync(LessonProgress progress)
    {
        _dbContext.LessonProgresses.Add(progress);
        return await _dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(LessonProgress progress)
    {
        _dbContext.LessonProgresses.Update(progress);
        return await _dbContext.SaveChangesAsync() > 0;
    }

    public Task<LessonProgress?> GetIncludingDeletedAsync(Guid userId, Guid lessonId)
    {
        return _dbContext.LessonProgresses.IgnoreQueryFilters()
            .FirstOrDefaultAsync(progress => progress.UserId == userId && progress.LessonId == lessonId);
    }

    public Task<List<Guid>> GetCompletedLessonIdsAsync(Guid userId, Guid courseId)
    {
        return _dbContext.LessonProgresses.AsNoTracking()
            .Where(progress => progress.UserId == userId && progress.CourseId == courseId)
            .Select(progress => progress.LessonId)
            .ToListAsync();
    }
}
