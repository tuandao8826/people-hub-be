using Application.Common.Auths.Services;
using Application.Common.Definitions.AclPermissions;
using Application.Common.Interfaces.Persistence;
using Application.Modules.SystemAccounts;
using Application.Modules.Roles.Entities;
using Application.Modules.Users.Entities;
using Core.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Application.Common.Auths.Permissions;

public sealed record PermissionRequirement(string Code) : IAuthorizationRequirement;

public sealed class PermissionAuthorizationHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
    : AuthorizationHandler<PermissionRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (currentUser.Id == Guid.Empty || !AclPermissions.IsDefined(requirement.Code)) return;

        var cancellationToken = (context.Resource as HttpContext)?.RequestAborted ?? CancellationToken.None;
        var user = await unitOfWork.Repository<User>().Find(item => item.Id == currentUser.Id)
            .AsNoTracking()
            .Select(item => new { item.RoleId, item.Status })
            .SingleOrDefaultAsync(cancellationToken);
        if (user?.Status != OperationStatus.Active) return;

        if (currentUser.Id == SystemAccountAccess.RootAdminId)
        {
            context.Succeed(requirement);
            return;
        }

        if (user.RoleId is not Guid roleId) return;
        var grantedCodes = await unitOfWork.Repository<RolePermission>()
            .Find(item => item.RoleId == roleId)
            .AsNoTracking()
            .Select(item => item.PermissionCode)
            .ToArrayAsync(cancellationToken);

        if (AclPermissions.Expand(grantedCodes).Contains(requirement.Code))
            context.Succeed(requirement);
    }
}
