using Api.Common.ControllerWrappers;
using Application.Common.ApiWrapper;
using Application.Common.Responses;
using Application.Modules.FlightSchedules.Contracts;
using Application.Modules.FlightSchedules.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Public.FlightSchedules;

public class PublicFlightSchedulesController(IMediator mediator) : PublicBaseController
{
    [HttpGet]
    [AllowAnonymous]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<ActionResult<SuccessResultResponse<PaginationResponse<FlightScheduleListItemResponse>>>> Search(
        [FromQuery] SearchFlightSchedulesQuery query, CancellationToken cancellationToken)
        => ResultResponse(await mediator.Send(query, cancellationToken), "Tìm kiếm lịch bay thành công.");
}
