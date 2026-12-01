namespace CourseShare.App.Infrastructure.Identity;

public static class DisplayInitials
{
    private const string UnknownInitials = "?";

    public static string Of(string fullName)
    {
        var nameParts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (nameParts.Length == 0)
        {
            return UnknownInitials;
        }

        var firstInitial = char.ToUpperInvariant(nameParts[0][0]);
        return nameParts.Length == 1 ? firstInitial.ToString() : $"{firstInitial}{char.ToUpperInvariant(nameParts[^1][0])}";
    }
}
