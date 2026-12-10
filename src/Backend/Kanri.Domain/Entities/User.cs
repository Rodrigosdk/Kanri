using Kanri.Domain.SeedWorks;
using Kanri.Domain.Validations;
using Kanri.Exception;
using Kanri.Exception.Exception;
using Kanri.Exception.Exception.Errors;

namespace Kanri.Domain.Entities;

public class User : Entity
{
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string Password { get; private set; }
    public bool Active { get; private set; } = true;
    public DateTime? DeactivatedAt { get; private set; }

    private User(string name, string email, string password)
    {
        Name = name;
        Email = email;
        Password = password;
    }

    public static User Create(string name, string email, string password)
    {
        Validate(name, email, password);

        return new User(name.Trim(), EmailValidator.Normalize(email), password);
    }

    public void Update(string name, string email, string password)
    {
        Validate(name, email, password);

        Name = name.Trim();
        Email = EmailValidator.Normalize(email);
        Password = password;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        Active = false;
        DeactivatedAt = DateTime.UtcNow;
        UpdatedAt = DeactivatedAt;
    }

    private static void Validate(string name, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainRuleException(UserErrors.NameRequired, ResourcesMessageException.USER_NAME_REQUIRED);
        if (FieldLimits.Exceeds(name, FieldLimits.UserName))
            throw new DomainRuleException(UserErrors.NameTooLong, FieldLimits.UserNameTooLong);
        if (!EmailValidator.IsValid(email))
            throw new DomainRuleException(UserErrors.EmailInvalid, ResourcesMessageException.USER_EMAIL_INVALID);
        if (string.IsNullOrWhiteSpace(password))
            throw new DomainRuleException(UserErrors.PasswordRequired, ResourcesMessageException.USER_PASSWORD_REQUIRED);
    }
}
