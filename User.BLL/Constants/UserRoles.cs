namespace User.BLL.Constants;

public static class UserRoles
{
    public const string Scout = "Scout";
    public const string Expert = "Expert";
    public const string AIAssistant = "AIAssistant";

    public static readonly string[] All =
    {
        Scout,
        Expert,
        AIAssistant
    };

    public static bool IsValid(string? role) =>
        !string.IsNullOrWhiteSpace(role) &&
        All.Contains(role, StringComparer.OrdinalIgnoreCase);

    public static string Normalize(string? role)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            return Scout;
        }

        var trimmed = role.Trim();

        if (trimmed.Equals(Scout, StringComparison.OrdinalIgnoreCase))
        {
            return Scout;
        }

        if (trimmed.Equals(Expert, StringComparison.OrdinalIgnoreCase))
        {
            return Expert;
        }

        if (trimmed.Equals(AIAssistant, StringComparison.OrdinalIgnoreCase))
        {
            return AIAssistant;
        }

        throw new ArgumentOutOfRangeException(nameof(role), "Unsupported user role.");
    }
}

