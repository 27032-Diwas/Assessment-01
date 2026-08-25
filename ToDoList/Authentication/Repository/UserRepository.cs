using ToDoList.Authentication.Models;

namespace ToDoList.Authentication.Repository;

public class UserRepository
{
    private readonly List<Account> _accounts;
    private readonly JsonRepository _jsonFileManager;
    private readonly string _filePath;

    /// <summary>
    /// Initializes a new instance of the <see cref="UserRepository"/> class.
    /// </summary>
    /// <param name="path"> File path. </param>
    /// <param name="fileManager"> Json file manager instance. </param>
    public UserRepository(string path, JsonRepository fileManager)
    {
        this._filePath = path;
        this._jsonFileManager = fileManager;
        if (!File.Exists(this._filePath))
        {
            File.WriteAllText(this._filePath, string.Empty);
            this._accounts = new List<Account>();
            return;
        }

        this._accounts = this._jsonFileManager.LoadAll<Account>(this._filePath);
    }

    /// <summary>
    /// Writes account into the file.
    /// </summary>
    /// <param name="account"> Instance of account that need to be added.</param>
    public void AddAccount(Account account)
    {
        this._accounts.Add(account);
        this._jsonFileManager.WriteAll<Account>(this._filePath, this._accounts);
    }

    /// <summary>
    /// Gets user account based on employee id.
    /// </summary>
    /// <param name="employeeId"> User employee id. </param>
    /// <returns> Instance of user account. </returns>
    public Account? GetAccountByEmployeeId(string employeeId)
    {
        return this._accounts.FirstOrDefault(a => a.EmployeeId.Equals(employeeId));
    }
}
