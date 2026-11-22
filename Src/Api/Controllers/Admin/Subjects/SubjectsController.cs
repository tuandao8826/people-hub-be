using Api.Common.ControllerWrappers;
using Application.Common.ApiWrapper;
using Application.Common.Auths.Permissions;
using Application.Common.Definitions.AclPermissions;
using Application.Common.Definitions.Messages;
using Application.Common.Responses;
using Application.Modules.Subjects.Bases.Responses;
using Application.Modules.Subjects.Commands.Create;
using Application.Modules.Subjects.Commands.Delete;
using Application.Modules.Subjects.Commands.Update;
using Application.Modules.Subjects.Entites;
using Application.Modules.Subjects.Queries.Detail;
using Application.Modules.Subjects.Queries.Search;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Admin.Subjects;

public partial class SubjectsController(IMediator mediator) : AdminBaseController
{
    [HttpPost]
    [HasPermission(permissions: AclResource.Subject + AclAction.Create)]
    public async Task<ActionResult<SuccessResultResponse<Guid>>> CreateAsync([FromBody] CreateSubjectCommand request, CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(request, cancellationToken);
        return ResultResponse(result, Message<Subject>.Create());
    }

    [HttpPut("{id:guid}")]
    [HasPermission(permissions: AclResource.Subject + AclAction.Update)]
    public async Task<ActionResult<SuccessResultResponse<Guid>>> UpdateAsync([FromRoute] Guid id, [FromBody] UpdateSubjectRequest request, CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(new UpdateSubjectCommand(id, request), cancellationToken);
        return ResultResponse(result, Message<Subject>.Update());
    }

    [HttpDelete]
    [HasPermission(permissions: AclResource.Subject + AclAction.Delete)]
    public async Task<ActionResult<SuccessResultResponse<MultipleIdentiferResponse>>> DeleteRangeAsync([FromBody] DeleteSubjectCommand request, CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(request, cancellationToken);
        return ResultResponse(result, Message<Subject>.Delete());
    }

    [HttpGet("{id:guid}")]
    [HasPermission(permissions: AclResource.Subject + AclAction.Detail)]
    public async Task<ActionResult<SuccessResultResponse<SubjectDefaultResponse>>> GetDetailAsync([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        return ResultResponse(await mediator.Send(new GetSubjectDetailQuery(id), cancellationToken), Message<Subject>.Detail());
    }

    [HttpGet]
    [HasPermission(permissions: AclResource.Subject + AclAction.Search)]
    public async Task<ActionResult<SuccessResultResponse<PaginationResponse<SubjectDefaultResponse>>>> SearchAsync([FromQuery] SearchSubjectQuery request, CancellationToken cancellationToken = default)
    {
        return ResultResponse(await mediator.Send(request, cancellationToken), Message<Subject>.Search());
    }
}
