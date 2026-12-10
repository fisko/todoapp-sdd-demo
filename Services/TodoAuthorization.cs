namespace TodoApp.Services;

// Rregulla e vetme e lejes: kush mund të ndryshojë ose fshijë një rekord.
public class TodoAuthorization
{
    public const string AdminRole = "Admin";
    public const string UserRole = "User";

    public bool CanModify(string? ownerId, string? userId, bool isAdmin)
    {
        if (userId is null) return false;
        if (isAdmin) return true;
        // Rekordi pa pronar mund ta prekë vetëm administratori
        return !string.IsNullOrEmpty(ownerId) && ownerId == userId;
    }
}
