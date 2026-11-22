using Microsoft.AspNetCore.Authorization;

namespace Application.Common.Auths.Permissions;

/// <summary>Requires the named permission, including permissions implied by the user's role.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class HasPermissionAttribute : AuthorizeAttribute
{
    public const string PolicyPrefix = "Permission:";

    public HasPermissionAttribute(string permissions)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(permissions);
        Policy = PolicyPrefix + permissions;
    }
}
