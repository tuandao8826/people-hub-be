using Api.Common.ControllerWrappers;
using Application.Common.Auths.Permissions;
using Application.Common.ApiWrapper;
using Application.Common.Definitions.AclPermissions;
using Application.Common.Definitions.Messages;
using Application.Common.Responses;
using Application.Modules.Users.Bases.Responses.Users;
using Application.Modules.Users.Commands.Create;
using Application.Modules.Users.Commands.Delete;
using Application.Modules.Users.Commands.Update;
using Application.Modules.Users.Entities;
using Application.Modules.Users.Queries.Detail;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Admin.Users;

public partial class UsersController(IMediator mediator) : AdminBaseController
{
    [HttpPost()]
    [HasPermission(permissions: AclResource.User + AclAction.Create)]
    public async Task<ActionResult<SuccessResultResponse<UserDefaultResponse>>> CreateAsync([FromForm] CreateUserCommand request, CancellationToken cancellationToken = default)
    {
        return ResultResponse(await mediator.Send(request, cancellationToken), Message<User>.Create());
    }

    [HttpPut("{id:guid}")]
	[HasPermission(permissions: AclResource.User + AclAction.Update)]
	public async Task<ActionResult<SuccessResultResponse<UserDefaultResponse>>> UpdateAsync([FromRoute] Guid id, [FromForm] UpdateUserRequest request, CancellationToken cancellationToken = default)
    {
        return ResultResponse(await mediator.Send(new UpdateUserCommand(id, request), cancellationToken), Message<User>.Update());
    }

    [HttpDelete]
	[HasPermission(permissions: AclResource.User + AclAction.Delete)]
	public async Task<ActionResult<SuccessResultResponse<MultipleIdentiferResponse>>> DeleteRangeAsync([FromBody] DeleteRangeUserCommand request, CancellationToken cancellationToken = default)
    {
        return ResultResponse(await mediator.Send(request, cancellationToken), Message<User>.Delete());
    }

    [HttpGet("{id:guid}")]
    [HasPermission(permissions: AclResource.User + AclAction.Detail)]
    public async Task<ActionResult<SuccessResultResponse<UserDefaultResponse>>> GetDetailAsync([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        return ResultResponse(await mediator.Send(new GetUserDetailQuery(id), cancellationToken), Message<User>.Detail());
    }
}
