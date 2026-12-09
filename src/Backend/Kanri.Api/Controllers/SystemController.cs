using Kanri.Api.Environment;
using Kanri.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Kanri.Api.Controllers;

[ApiController]
[Route("system")]
public class InformationController : ControllerBase
{
    [HttpGet("info")]
    public ActionResult<InformationSystemJson> Info([FromServices] IHostEnvironment env)
    {
        return Ok(new InformationSystemJson()
            {
                Name = env.ApplicationName,
                InformationalVersion = env.GetApplicationVersion(),
                Version = env.EnvironmentName
            }

        );
    }
}
