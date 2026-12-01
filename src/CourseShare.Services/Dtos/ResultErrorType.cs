namespace CourseShare.Services.Dtos;

public enum ResultErrorType
{
    None = 0,
    BusinessRule,
    InvalidField,
    NotFound,
    Forbidden,
    Conflict
}
