namespace CourseShare.Services.Models;

public class Lesson : BaseModel
{
    public Guid CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public string VideoPath { get; set; } = string.Empty;
    public string VideoContentType { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public int DurationSeconds { get; set; }
    public int OrderIndex { get; set; }
    public bool IsPreview { get; set; }
}
