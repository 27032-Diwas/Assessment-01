using ToDoList.Authentication.Constants;
using ToDoList.Authentication.Enums;
using ToDoList.Authentication.Helper;
using ToDoList.Authentication.Service;
using ToDoList.Authentication.View;
using ToDoList.TaskManager.Controller;
using ToDoList.TaskManager.Repository;
using ToDoList.TaskManager.Service;
using ToDoList.TaskManager.View;

namespace ToDoList.Authentication.Controller;

public class UserController
{
    private readonly UserView _userView;
    private readonly UserService _userService;

    /// <summary>
    /// Initializes a new instance of the <see cref="UserController"/> class.
    /// </summary>
    /// <param name="userView"> Instance of user view. </param>
    /// <param name="userService"> Instance of user service. </param>
    public UserController(UserView userView, UserService userService)
    {
        this._userView = userView;
        this._userService = userService;
    }

    /// <summary>
    /// Contains menu and gets user choice.
    /// </summary>
    public void GetMenuOption()
    {
        while (true)
        {
            try
            {
                MainMenu choice = this._userView.GetMenuChoice<MainMenu>(HeaderMessages.Welcome, $"{UserPrompts.SelectOption} [ 0 - {Configurables.MaxMenuRange} ]");

                this._userView.ClearConsole();

                switch (choice)
                {
                    case MainMenu.Exit:
                        this._userView.DisplaySuccessMessage(HeaderMessages.ProcessEnded);
                        return;
                    case MainMenu.Signup:
                        this._userView.DisplayMessage(MainMenu.Signup.ToString());
                        this.AddAccount();
                        break;
                    case MainMenu.Login:
                        this._userView.DisplayMessage(MainMenu.Login.ToString());
                        this.Login();
                        break;
                    default:
                        this._userView.DisplayMessage($"{ErrorMessages.InvalidOption}\n");
                        break;
                }

                this._userView.GetAnyKey();
            }
            catch (OperationCanceledException)
            {
                this._userView.DisplayMessage(SuccessMessage.ProcessCancelled);
                this._userView.GetAnyKey();
            }
            catch (Exception ex)
            {
                this._userView.DisplayErrorMessage(ex.Message);
            }
        }
    }

    /// <summary>
    /// Adds user account.
    /// </summary>
    public void AddAccount()
    {
        string name = this._userView.GetName();
        string employeeId = this._userView.GetEmployeeId();
        string password = this._userView.GetPassword(UserPrompts.GetPassword, Validation.IsValidPassword);

        while (true)
        {
            string confirmPassword = this._userView.GetPassword(UserPrompts.GetConfirmPassword, Validation.IsValidPassword);

            if (!confirmPassword.Equals(password))
            {
                this._userView.DisplayErrorMessage(ErrorMessages.InvalidConfirmPassword);
                continue;
            }

            break;
        }

        string message = this._userService.AddAccount(name, employeeId, password);

        if (message.Equals(SuccessMessage.SuccessfulAdditionOfAccount))
        {
            this._userView.DisplaySuccessMessage(message);
            return;
        }

        this._userView.DisplayErrorMessage(message);
    }

    /// <summary>
    /// Login into account.
    /// </summary>
    public void Login()
    {
        string email = this._userView.GetEmployeeId();
        string password = this._userView.GetPassword(UserPrompts.GetPassword);

        Guid? userId = this._userService.IsValidCredentials(email, password);
        if (userId is null)
        {
            this._userView.DisplayErrorMessage(ErrorMessages.InvalidCredentials);
            return;
        }

        JsonRepository jsonRepository = new();
        TaskRepository taskRepository = new("Tasks.json", jsonRepository);
        TaskService taskService = new(taskRepository);
        TaskView taskView = new();
        TaskController taskController = new(taskService, taskView, userId.Value);

        taskController.GetMenuOption();
    }
}
