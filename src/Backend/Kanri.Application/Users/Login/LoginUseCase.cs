using Kanri.Application.Logging;
using Kanri.Communication.Requests;
using Kanri.Communication.Responses;
using Kanri.Domain.Repositories.Users;
using Kanri.Domain.Security.PasswordHashing;
using Kanri.Domain.Security.Tokens;
using Kanri.Domain.Validations;
using Kanri.Exception;
using Kanri.Exception.Exception;
using Kanri.Exception.Exception.Errors;
using Microsoft.Extensions.Logging;

namespace Kanri.Application.Users.Login;

internal class LoginUseCase(
    IUsersReadOnlyRepository usersReadOnlyRepository,
    IPasswordHashing passwordHashing,
    IAccessTokenGenerator accessTokenGenerator,
    ILogger<LoginUseCase> logger) : ILoginUseCase
{
    public async Task<ResponseLoginJson> ExecuteAsync(RequestLoginJson request,
        CancellationToken cancellationToken = default)
    {
        Validate(request);

        var user = await usersReadOnlyRepository.GetByEmailAsync(EmailValidator.Normalize(request.Email),
            cancellationToken);
        if (user is null)
        {
            passwordHashing.HashPassword(request.Password);
            throw InvalidCredentials();
        }

        if (!passwordHashing.VerifyPassword(request.Password, user.Password))
        {
            throw InvalidCredentials();
        }

        var accessToken = accessTokenGenerator.Generate(user.Id);
        logger.UserLoggedIn(user.Id);

        return new ResponseLoginJson
        {
            Name = user.Name,
            Token = accessToken.Token,
            ExpiresAt = accessToken.ExpiresAt
        };
    }

    private UnauthorizedException InvalidCredentials()
    {
        logger.UserLoginFailed();
        return new UnauthorizedException(AuthErrors.AuthInvalidCredentials, ResourcesMessageException.AUTH_INVALID_CREDENTIALS);
    }

    private static void Validate(RequestLoginJson request)
    {
        var errors = new List<FieldError>();

        if (string.IsNullOrWhiteSpace(request.Email))
            errors.Add(new FieldError(nameof(request.Email), UserErrors.EmailInvalid, ResourcesMessageException.USER_EMAIL_INVALID));

        if (string.IsNullOrWhiteSpace(request.Password))
            errors.Add(new FieldError(nameof(request.Password), UserErrors.PasswordRequired, ResourcesMessageException.USER_PASSWORD_REQUIRED));

        if (errors.Count > 0)
            throw new ErrorOnValidationException(errors);
    }
}
