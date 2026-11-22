using Api.Common.ControllerWrappers;
using Application.Common.ApiWrapper;
using Application.Common.Auths.Permissions;
using Application.Common.Definitions.AclPermissions;
using Application.Common.Responses;
using Application.Modules.Subjects.Bases.Responses;
using Application.Modules.Subjects.Queries.Search;
using Application.Modules.Training.Commands;
using Application.Modules.Training.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Admin.TrainingRecords;

public class TrainingRecordsController(IMediator mediator) : AdminBaseController
{
    [HttpGet("Subjects")]
    [HasPermission(permissions: AclResource.TrainingRecord + AclAction.Search)]
    public async Task<ActionResult<SuccessResultResponse<PaginationResponse<SubjectDefaultResponse>>>> SubjectsAsync(
        [FromQuery] SearchSubjectQuery request, CancellationToken cancellationToken)
        => ResultResponse(await mediator.Send(request, cancellationToken), "Danh sách môn học trong bảng đào tạo.");

    [HttpGet("Export")]
    [HasPermission(permissions: AclResource.TrainingRecord + AclAction.Search)]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> ExportAsync(CancellationToken cancellationToken)
    {
        var export = await mediator.Send(new ExportTrainingMatrixQuery(), cancellationToken);
        return File(export.Content,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            export.FileName);
    }

    [HttpGet("Export/Expired")]
    [HasPermission(permissions: AclResource.TrainingRecord + AclAction.Search)]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> ExportExpiredAsync(
        [FromQuery] Guid? subjectId, CancellationToken cancellationToken)
    {
        var export = await mediator.Send(new ExportExpiredTrainingQuery(subjectId), cancellationToken);
        return File(export.Content,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            export.FileName);
    }

    [HttpGet("Statistics")]
    [HasPermission(permissions: AclResource.TrainingRecord + AclAction.Search)]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<ActionResult<SuccessResultResponse<TrainingMatrixStatisticsResponse>>> StatisticsAsync(
        CancellationToken cancellationToken)
    {
        var statistics = await mediator.Send(new GetTrainingMatrixStatisticsQuery(), cancellationToken);
        return ResultResponse(statistics, "Số liệu tổng quan đào tạo.");
    }

    [HttpPost("Import/Preview")]
    [HasPermission(permissions: AclResource.TrainingRecord + AclAction.Import)]
    public async Task<ActionResult<SuccessResultResponse<ImportTrainingResult>>> PreviewImportAsync(
        [FromBody] ImportTrainingCommand request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request with { PreviewOnly = true }, cancellationToken);
        return ResultResponse(result, "Đã đối chiếu bảng đào tạo với dữ liệu hiện tại.");
    }

    [HttpPost("Import")]
    [HasPermission(permissions: AclResource.TrainingRecord + AclAction.Import)]
    public async Task<ActionResult<SuccessResultResponse<ImportTrainingResult>>> ImportAsync(
        [FromBody] ImportTrainingCommand request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken);
        return ResultResponse(result, "Đã nhập hồ sơ đào tạo.");
    }

    [HttpGet("Notifications")]
    [HasPermission(permissions: AclResource.TrainingRecord + AclAction.Search)]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<ActionResult<SuccessResultResponse<TrainingNotificationsPageResponse>>> NotificationsAsync(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 5,
        CancellationToken cancellationToken = default)
    {
        var notifications = await mediator.Send(new GetTrainingNotificationsQuery
        {
            Page = page,
            PageSize = pageSize
        }, cancellationToken);
        return ResultResponse(notifications, "Thông báo hạn đào tạo.");
    }

    [HttpPut("Notifications/{id:guid}/Read")]
    [HasPermission(permissions: AclResource.TrainingRecord + AclAction.Update)]
    public async Task<IActionResult> MarkNotificationReadAsync(Guid id, CancellationToken cancellationToken)
        => await mediator.Send(new MarkTrainingNotificationReadCommand(id), cancellationToken) ? NoContent() : NotFound();

    [HttpPut("Notifications/ReadAll")]
    [HasPermission(permissions: AclResource.TrainingRecord + AclAction.Update)]
    public async Task<IActionResult> MarkAllNotificationsReadAsync(CancellationToken cancellationToken)
    {
        await mediator.Send(new MarkAllTrainingNotificationsReadCommand(), cancellationToken);
        return NoContent();
    }

    [HttpGet]
    [HasPermission(permissions: AclResource.TrainingRecord + AclAction.Search)]
    public async Task<ActionResult<SuccessResultResponse<PaginationResponse<TrainingEmployeeRowResponse>>>> SearchAsync(
        [FromQuery] SearchTrainingMatrixQuery request, CancellationToken cancellationToken)
    {
        return ResultResponse(await mediator.Send(request, cancellationToken), "Tìm kiếm hồ sơ đào tạo thành công.");
    }

    [HttpPut("{staffMemberId:guid}/{subjectId:guid}")]
    [HasPermission(permissions: AclResource.TrainingRecord + AclAction.Update)]
    public async Task<ActionResult<SuccessResultResponse<object>>> SaveAsync(
        Guid staffMemberId, Guid subjectId, [FromBody] SaveTrainingRecordRequest request,
        CancellationToken cancellationToken)
    {
        await mediator.Send(new SaveTrainingRecordCommand(staffMemberId, subjectId, request.TrainingDate), cancellationToken);
        return ResultResponse("Đã lưu hồ sơ đào tạo.");
    }
}

public record SaveTrainingRecordRequest(DateTimeOffset? TrainingDate);
