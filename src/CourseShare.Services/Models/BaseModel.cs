namespace CourseShare.Services.Models;

public abstract class BaseModel
{
    public Guid Id { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
    public Guid? DeletedBy { get; set; }
    public bool IsDeleted { get; set; }

    public void MarkCreated(Guid? userId)
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.NewGuid();
        }

        CreatedDate = DateTime.UtcNow;
        CreatedBy = userId;
    }

    public void MarkUpdated(Guid? userId)
    {
        UpdatedDate = DateTime.UtcNow;
        UpdatedBy = userId;
    }

    public void MarkDeleted(Guid? userId)
    {
        IsDeleted = true;
        DeletedDate = DateTime.UtcNow;
        DeletedBy = userId;
        MarkUpdated(userId);
    }

    public void Restore(Guid? userId)
    {
        IsDeleted = false;
        DeletedDate = null;
        DeletedBy = null;
        MarkUpdated(userId);
    }
}
