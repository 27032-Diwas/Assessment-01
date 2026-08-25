using System.Security.Principal;

namespace ToDoList.Authentication.Models;

public class Account
{

    /// <summary>
    /// Initializes a new instance of the <see cref="Account"/> class.
    /// </summary>
    /// <param name="userID"> Id of user. </param>
    /// <param name="name"> Name of user. </param>
    /// <param name="phoneNumber"> PhoneNumber of user. </param>
    /// <param name="email"> Email of user. </param>
    /// <param name="password"> Password of user. </param>
    public Account(Guid userID, string name, string EmployeeId, string password)
    {
        this.UserID = userID;
        this.Name = name;
        this.EmployeeId = EmployeeId;
        this.Password = password;
    }

    /// <summary>
    /// Gets or init.
    /// </summary>
    /// <value> Id of user. </value>
    public Guid UserID { get; init; }

    /// <summary>
    /// Gets or sets.
    /// </summary>
    /// <value> Name of user. </value>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets.
    /// </summary>
    /// <value> Employee id of user. </value>
    public string EmployeeId { get; set; }

    /// <summary>
    /// Gets or sets.
    /// </summary>
    /// <value> Password of user. </value>
    public string Password { get; set; }

    /// <summary>
    /// Clones the instance.
    /// </summary>
    /// <returns> Instance of account. </returns>
    public Account Clone()
    {
        return new Account(this.UserID, this.Name, this.EmployeeId, this.Password);
    }
}
