using Application.Modules.Roles.Bases.Responses.Roles;
using Application.Modules.Users.Entities;
using Application.Common.Definitions.AclPermissions;
using AutoMapper;

namespace Application.Modules.Users.Bases.Responses.Users;

public class UserDefaultResponse : UserBaseResponse
{
    public Guid? RoleId { get; set; }

    public RoleBaseResponse? Role { get; set; }

    public IReadOnlyList<string> PermissionCodes { get; set; } = [];

    public bool CanManageSystemAccounts => Status == Core.Common.Enums.OperationStatus.Active
        && PermissionCodes.Contains(AclResource.User + AclAction.Search);

    public bool CanManageRoles => Status == Core.Common.Enums.OperationStatus.Active
        && PermissionCodes.Contains(AclResource.Role + AclAction.Search);

    public bool CanDeleteSystemAccounts => Status == Core.Common.Enums.OperationStatus.Active
        && PermissionCodes.Contains(AclResource.User + AclAction.Delete);
}

public class UserMapping : Profile
{
    public UserMapping()
    {
        CreateMap<User, UserDefaultResponse>();
    }
}
