using System.Text.RegularExpressions;
using ToDoList.Authentication.Constants;

namespace ToDoList.Authentication.Helper;

public static class Validation
{
    /// <summary>
    /// Determines whether the specified user name is valid.
    /// </summary>
    /// <param name="name"> Name of user. </param>
    /// <returns> True if the name matches the required pattern; otherwise false. </returns>
    public static bool IsValidName(string name) => !string.IsNullOrEmpty(name)
                                                   && Regex.IsMatch(name, RegexPatterns.NameRegex);

    /// <summary>
    /// Determines whether the specified user employee id is valid.
    /// </summary>
    /// <param name="employeeID"> Employee id of user. </param>
    /// <returns> True if the employee id matches the required pattern; otherwise false. </returns>
    public static bool IsValidEmployeeId(string employeeID) => !string.IsNullOrEmpty(employeeID)
                                                     && Regex.IsMatch(employeeID, RegexPatterns.EmailRegex);

    /// <summary>
    /// Determines whether the specified user password is valid.
    /// </summary>
    /// <param name="password"> Email address of user. </param>
    /// <returns> True if the password matches the required pattern; otherwise false. </returns>
    public static bool IsValidPassword(string password) => !string.IsNullOrEmpty(password)
                                                           && Regex.IsMatch(password, RegexPatterns.PasswordRegex);
}
