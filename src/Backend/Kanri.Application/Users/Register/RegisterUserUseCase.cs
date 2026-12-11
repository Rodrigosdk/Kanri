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
using Kanri.Exception.Exception.Errors;
using Microsoft.Extensions.Logging;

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
            throw new ConflictException(UserErrors.UserEmailTaken, ResourcesMessageException.USER_EMAIL_TAKEN);
        }

        var user = User.Create(request.Name, email, passwordHashing.HashPassword(request.Password));

        await usersWriteOnlyRepository.AddAsync(user);
        await unitOfWork.CommitAsync(cancellationToken);
        logger.UserRegistered(user.Id);

        return new ResponseRegisteredUserJson { Name = request.Name };
    }

    private static void Validate(RequestUserJson request)
    {
        var errors = new List<FieldError>();

        if (string.IsNullOrWhiteSpace(request.Name))
            errors.Add(new FieldError(nameof(request.Name), UserErrors.NameRequired, ResourcesMessageException.USER_NAME_REQUIRED));
        else if (FieldLimits.Exceeds(request.Name, FieldLimits.UserName))
            errors.Add(new FieldError(nameof(request.Name), UserErrors.NameTooLong, FieldLimits.UserNameTooLong));

        if (!EmailValidator.IsValid(request.Email))
            errors.Add(new FieldError(nameof(request.Email), UserErrors.EmailInvalid, ResourcesMessageException.USER_EMAIL_INVALID));

        if (string.IsNullOrWhiteSpace(request.Password))
            errors.Add(new FieldError(nameof(request.Password), UserErrors.PasswordRequired, ResourcesMessageException.USER_PASSWORD_REQUIRED));
        else if (request.Password.Length < FieldLimits.UserPasswordMinLength)
            errors.Add(new FieldError(nameof(request.Password), UserErrors.PasswordTooShort, FieldLimits.UserPasswordTooShort));

        if (errors.Count > 0)
            throw new ErrorOnValidationException(errors);
    }
}
