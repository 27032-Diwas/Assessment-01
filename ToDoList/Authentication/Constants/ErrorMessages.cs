namespace ToDoList.Authentication.Constants;

public static class ErrorMessages
{
    /// <summary>
    /// Represents the message displayed when user enters an invalid option.
    /// </summary>
    public const string InvalidOption = "ENTER A VALID OPTION";

    /// <summary>
    /// Represents the message displayed when user enters an invalid string.
    /// </summary>
    public const string InvalidString = "ENTER A VALUE";

    /// <summary>
    /// Represents the message displayed when the user enter an invalid name.
    /// </summary>
    public const string InvalidName = "Please enter a valid name (2-20 characters). Only letters, numbers, spaces, apostrophes, and hyphens are allowed.";

    /// <summary>
    /// Represents the message displayed when the user enter an invalid employee id.
    /// </summary>
    public const string InvalidEmployeeId = "Please enter a valid employee id";

    /// <summary>
    /// Represents the message displayed when the user enter an invalid password.
    /// </summary>
    public const string InvalidPassword = "Password must be 8 to 20 characters long and contain at least one uppercase letter, one lowercase letter, one number, and one special character.";

    /// <summary>
    /// Represents the message displayed when the user enter an invalid email or password.
    /// </summary>
    public const string InvalidCredentials = "Invalid email or password";

    /// <summary>
    /// Represents the message displayed when the user enter an invalid confirm password.
    /// </summary>
    public const string InvalidConfirmPassword = "Password does't match";

    /// <summary>
    /// Represents the message displayed when user enter already existing id.
    /// </summary>
    public const string AccountAlreadyExist = "Employee id is already registered.";
}
