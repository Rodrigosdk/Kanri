using Kanri.Api.Environment;
using Kanri.Communication.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kanri.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1/system")]
public class SystemController : ControllerBase
{
    [HttpGet("info")]
    public ActionResult<ResponseSystemInfoJson> Info([FromServices] IHostEnvironment env)
    {
        return Ok(new ResponseSystemInfoJson()
            {
                Name = env.ApplicationName,
                InformationalVersion = env.GetApplicationVersion(),
                Version = env.EnvironmentName
            }

        );
    }
}
