namespace Kanri.Exception.Exception.Errors;

public static class UserErrors
{
    public const string UserNotFound = "user.not_found";
    public const string UserEmailTaken = "user.email.taken";
    public const string NameRequired = "user.name.required";
    public const string NameTooLong = "user.name.too_long";
    public const string EmailInvalid = "user.email.invalid";
    public const string PasswordRequired = "user.password.required";
    public const string PasswordTooShort = "user.password.too_short";
}

