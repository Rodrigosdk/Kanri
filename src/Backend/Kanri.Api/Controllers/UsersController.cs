using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Kanri.Application.Users.Profile;
using Kanri.Communication.Responses;

namespace Kanri.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsersController : ControllerBase
{
    [HttpGet("perfil")]
    [ProducesResponseType<ResponseUserProfileJson>(StatusCodes.Status200OK)]
    [ProducesResponseType<ResponseErrorJson>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ResponseErrorJson>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ResponseUserProfileJson>> GetProfile(
        [FromServices] IGetUserProfileUseCase useCase,
        CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);

        return Ok(await useCase.ExecuteAsync(userId, cancellationToken));
    }
}
