using Application.Common.Auths.Services;
using Application.Common.Definitions.Messages;
using Application.Common.Exceptions;
using Application.Common.Definitions.AclPermissions;
using Application.Common.Interfaces.Persistence;
using Application.Modules.Users.Bases.Responses.Users;
using Application.Modules.Users.Entities;
using Application.Modules.Roles.Entities;
using Application.Modules.SystemAccounts;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Modules.Users.Queries.Profile;

public class GetUserProfileHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService) : IRequestHandler<GetUserProfileQuery, UserDefaultResponse>
{
    public async Task<UserDefaultResponse> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        var profile = await unitOfWork.Repository<User>()
            .Find(x => x.Id == currentUserService.Id)
            .AsNoTracking()
            .ProjectTo<UserDefaultResponse>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new BadRequestException(Message<User>.NotFound());

        if (profile.Id == SystemAccountAccess.RootAdminId)
        {
            profile.PermissionCodes = AclPermissions.GetAll().Select(permission => permission.Code).ToArray();
        }
        else if (profile.RoleId is Guid roleId)
        {
            var grantedCodes = await unitOfWork.Repository<RolePermission>()
                .Find(permission => permission.RoleId == roleId)
                .AsNoTracking()
                .Select(permission => permission.PermissionCode)
                .ToArrayAsync(cancellationToken);
            profile.PermissionCodes = AclPermissions.Expand(grantedCodes).Order().ToArray();
        }

        return profile;
    }
}
