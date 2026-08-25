using ToDoList.Authentication.Constants;
using ToDoList.Authentication.Helper;
using ToDoList.Authentication.Models;
using ToDoList.Authentication.Repository;

namespace ToDoList.Authentication.Service;

public class UserService
{

    private readonly UserRepository _userRepository;

    /// <summary>
    /// Initializes a new instance of the <see cref="UserService"/> class.
    /// </summary>
    /// <param name="userRepository"> Instance of user repository. </param>
    public UserService(UserRepository userRepository)
    {
        this._userRepository = userRepository;
    }

    /// <summary>
    /// Adds user account.
    /// </summary>
    /// <param name="name"> Name of user account. </param>
    /// <param name="employeeId"> Employee id of user. </param>
    /// <param name="password"> Password of user account. </param>
    /// <returns> Success or failure message. </returns>
    public string AddAccount(string name, string employeeId, string password)
    {
        if (!Validation.IsValidName(name))
        {
            return ErrorMessages.InvalidName;
        }
        else if (!Validation.IsValidEmployeeId(employeeId))
        {
            return ErrorMessages.InvalidEmployeeId;
        }
        else if (!Validation.IsValidPassword(password))
        {
            return ErrorMessages.InvalidPassword;
        }

        Account? account = this._userRepository.GetAccountByEmployeeId(employeeId);

        if (account is not null)
        {
            return ErrorMessages.AccountAlreadyExist;
        }
        this._userRepository.AddAccount(new Account(Guid.NewGuid(), name, employeeId, password));
        return SuccessMessage.SuccessfulAdditionOfAccount;
    }

    /// <summary>
    /// Verify user credentials.
    /// </summary>
    /// <param name="employeeId"> Employee id of user account.</param>
    /// <param name="password"> Password of user account. </param>
    /// <returns> True if credentials are valid; otherwise false. </returns>
    public Guid? IsValidCredentials(string employeeId, string password)
    {
        Account? account = this._userRepository.GetAccountByEmployeeId(employeeId);

        if (account == null)
        {
            return null;
        }
        else if (!account.Password.Equals(password))
        {
            return null;
        }

        return account.UserID;
    }
}
