using Application.Common.Auths.Services;
using Application.Common.Interfaces.Persistence;
using Application.Modules.SystemAccounts;
using Application.Modules.Users.Entities;
using Core.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Application.Common.Auths.Permissions;

public static class LegacyModuleAccess
{
    public const string Policy = "LegacyModuleAdministrator";
}

public sealed record LegacyModuleRequirement : IAuthorizationRequirement;

public sealed class LegacyModuleAuthorizationHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
    : AuthorizationHandler<LegacyModuleRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context, LegacyModuleRequirement requirement)
    {
        if (currentUser.Id == Guid.Empty) return;

        var cancellationToken = (context.Resource as HttpContext)?.RequestAborted ?? CancellationToken.None;
        var user = await unitOfWork.Repository<User>().Find(item => item.Id == currentUser.Id)
            .AsNoTracking()
            .Select(item => new { item.RoleId, item.Status })
            .SingleOrDefaultAsync(cancellationToken);
        if (user?.Status == OperationStatus.Active
            && (currentUser.Id == SystemAccountAccess.RootAdminId
                || user.RoleId == SystemAccountAccess.AdministratorRoleId))
            context.Succeed(requirement);
    }
}
