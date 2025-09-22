using MediatR;
using Microsoft.AspNetCore.Mvc;
using TsSecurity.Application.Constants;

namespace TsSecurity.Api.Controllers.Base
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        private ISender? _mediator;
        protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

        protected int GetUserId()
        {
            return int.Parse(HttpContext.Items[CustomClaimConst.UserId]!.ToString()!);
        }

        protected string GetUserFullName()
        {
            return HttpContext.Items[CustomClaimConst.FullName]!.ToString()!;

        }

        protected int GetRoleId()
        {
            return int.Parse(HttpContext.Items[CustomClaimConst.RoleId]!.ToString()!);
        }
    }
}