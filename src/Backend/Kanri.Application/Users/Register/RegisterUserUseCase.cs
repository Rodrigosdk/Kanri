using Microsoft.Extensions.Logging;
using Kanri.Application.Logging;
using Kanri.Communication.Requests;
using Kanri.Communication.Responses;
using Kanri.Domain.Entities;
using Kanri.Domain.Repositories;
using Kanri.Domain.Repositories.Users;
using Kanri.Domain.Security.PasswordHashing;
using Kanri.Domain.Validations;
using Kanri.Exception;
using Kanri.Exception.Exception;

namespace Kanri.Application.Users.Register;

internal class RegisterUserUseCase(
    IUsersWriteOnlyRepository usersWriteOnlyRepository,
    IUsersReadOnlyRepository usersReadOnlyRepository,
    IPasswordHashing passwordHashing,
    IUnitOfWork unitOfWork,
    ILogger<RegisterUserUseCase> logger) : IRegisterUserUseCase
{
    public async Task<ResponseRegisteredUserJson> ExecuteAsync(RequestUserJson request,
        CancellationToken cancellationToken = default)
    {
        Validate(request);

        var email = EmailValidator.Normalize(request.Email);
        if (await usersReadOnlyRepository.ExistActiveUserWithEmailAsync(email, cancellationToken: cancellationToken))
        {
            throw new ErrorOnValidationException(ResourcesMessageException.USER_ACTIVE_EMAIL_EXISTS);
        }

        var user = User.Create(request.Name, email, passwordHashing.HashPassword(request.Password));

        await usersWriteOnlyRepository.AddAsync(user);
        await unitOfWork.CommitAsync(cancellationToken);
        logger.UserRegistered(user.Id);

        return new ResponseRegisteredUserJson { Name = request.Name };
    }

    private static void Validate(RequestUserJson request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Name))
            errors.Add(ResourcesMessageException.USER_NAME_REQUIRED);
        else if (FieldLimits.Exceeds(request.Name, FieldLimits.UserName))
            errors.Add(FieldLimits.UserNameTooLong);

        if (!EmailValidator.IsValid(request.Email))
            errors.Add(ResourcesMessageException.INVALID_EMAIL);

        if (string.IsNullOrWhiteSpace(request.Password))
            errors.Add(ResourcesMessageException.USER_PASSWORD_REQUIRED);
        else if (request.Password.Length < FieldLimits.UserPasswordMinLength)
            errors.Add(FieldLimits.UserPasswordTooShort);

        if (errors.Count > 0)
            throw new ErrorOnValidationException(errors);
    }
}
