using ToDoList.TaskManager.Constants;
using ToDoList.TaskManager.Enums;
using ToDoList.TaskManager.Model;
using ToDoList.TaskManager.Service;
using ToDoList.TaskManager.View;

namespace ToDoList.TaskManager.Controller;

/// <summary>
/// Co-ordinates between view and service.
/// </summary>
public class TaskController
{
    private readonly TaskService _taskService;
    private readonly TaskView _taskView;
    private readonly Guid _userId;

    public TaskController(TaskService taskService, TaskView taskView, Guid userId)
    {
        this._taskView = taskView;
        this._taskService = taskService;
        this._userId = userId;
    }

    /// <summary>
    /// Get main menu option and navigate to correct method.
    /// </summary>
    public void GetMenuOption()
    {
        while (true)
        {
            try
            {
                this._taskView.ClearConsole();

                this._taskView.DisplayMessage($"Welcome\n");
                this.GetTwoRecentTasks();

                MainMenu choice = this._taskView.GetMenuChoice<MainMenu>("\nMain Menu", $"{UserPrompts.SelectOption} [ 0 - 5 ]");

                

                switch (choice)
                {
                    case MainMenu.Logout:
                        return;
                    case MainMenu.AddTask:
                        this.AddTask();
                        break;
                    case MainMenu.ViewTasks:
                        this.ViewTasks();
                        break;
                    case MainMenu.RemoveTask:
                        this.RemoveTask();
                        break;
                    case MainMenu.UpdateTask:
                        this.UpdateTask();
                        break;
                    case MainMenu.FilterByCalendar:
                        this.GetTasksByPeriod();
                        break;
                    default:
                        break;
                }
                this._taskView.GetAnyKey();
            }
            catch (OperationCanceledException)
            {
                this._taskView.DisplayMessage("Process Cancelled");
            }

            catch (InvalidDataException ex)
            {
                this._taskView.DisplayErrorMessage(ex.Message);
            }
            catch (Exception ex)
            {
                this._taskView.DisplayErrorMessage(ex.Message);
            }
        }
    }

    /// <summary>
    /// Adds task to file.
    /// </summary>
    public void AddTask()
    {
        string heading = this._taskView.GetHeading();
        string description = this._taskView.GetDescription();
        DateTime? targetDate = this._taskView.GetDate(UserPrompts.GetTargetDate);
        if (targetDate is null)
        {
            return;
        }
        Recurrence recurrence = this._taskView.GetMenuChoice<Recurrence>("Recurrences types", UserPrompts.SelectOption);

        DateTime? recurrenceEndDate = this._taskView.GetDate(UserPrompts.GetEndRecurrenceDate);
        if (recurrenceEndDate is null)
        {
            return;
        }

        string message = this._taskService.AddTask(this._userId, heading, description, targetDate.Value, recurrence, recurrenceEndDate.Value);
        if (message.Equals(SuccessMessages.SuccessfulAdditionOfTask))
        {
            this._taskView.DisplaySuccessMessage(message);
            return;
        }

        this._taskView.DisplayErrorMessage(message);
    }

    /// <summary>
    /// Gets all task from file.
    /// </summary>
    /// <returns> List of tasks. </returns>
    public List<Tasks> ViewTasks()
    {
        List<Tasks> tasks = this._taskService.GetAllTasks(this._userId);

        if (!tasks.Any())
        {
            this._taskView.DisplayErrorMessage("No Task Found");
            return new List<Tasks>();
        }
        this._taskView.DisplayTask(tasks);
        return tasks;
    }

    /// <summary>
    /// Removes task from file.
    /// </summary>
    /// <exception cref="OperationCanceledException"></exception>
    public void RemoveTask()
    {
        List<Tasks> tasks = this.ViewTasks();

        if (!tasks.Any())
        {
            return;
        }

        Tasks task = tasks[0];
        if (tasks.Count() > 1)
        {
            task = this.GetTask(tasks);
            this._taskView.DisplayMessage($"\nTask Heading: {task.TaskHeading}\nTask Description:{task.TaskDescription}\nTarget Date:{task.TargetDate}\nTask Recurrence: {task.TargetRecurrence}\n");
        }

        if (!this.GetConfirmation(UserPrompts.GetYesOrNo))
        {
            throw new OperationCanceledException();
        }

        this._taskService.RemoveTask(task.TaskId);
        this._taskView.DisplaySuccessMessage(SuccessMessages.SuccessfulRemovalOfTask);
    }

    /// <summary>
    /// Update task with new data.
    /// </summary>
    /// <exception cref="OperationCanceledException"> Operation cancelled exception. </exception>
    public void UpdateTask()
    {
        List<Tasks> tasks = this.ViewTasks();

        if (!tasks.Any())
        {
            return;
        }

        Tasks task = tasks[0];
        if (tasks.Count() > 1)
        {
            task = this.GetTask(tasks);
            this._taskView.DisplayMessage($"Task Heading: {task.TaskHeading}\nTask Description:{task.TaskDescription}\nTarget Date:{task.TargetDate}\nTask Recurrence: {task.TargetRecurrence}");
        }

        if (!this.GetConfirmation(UserPrompts.GetYesOrNo))
        {
            throw new OperationCanceledException();
        }

        string taskHeader = this._taskView.GetHeading(true);
        if (!string.IsNullOrEmpty(taskHeader))
        {
            task.TaskHeading = taskHeader;
        }

        string taskDescription = this._taskView.GetDescription(true);
        if (!string.IsNullOrEmpty(taskDescription))
        {
            task.TaskDescription = taskDescription;
        }

        DateTime? targetDate = this._taskView.GetDate(UserPrompts.GetTargetDate,true);
        if (targetDate is not null)
        {
            task.TargetDate = targetDate.Value;
        }

        string message = this._taskService.UpdateTask(task);
        if (message.Equals(SuccessMessages.SuccessfulUpdationOfTask))
        {
            this._taskView.DisplaySuccessMessage(message);
            return;
        }
        this._taskView.DisplayErrorMessage(message);
    }

    /// <summary>
    /// Gets tasks based on duration.
    /// </summary>
    public void GetTasksByPeriod()
    {
        CalendarOptions choice = this._taskView.GetMenuChoice<CalendarOptions>("Filter Options", $"{UserPrompts.SelectOption} [ 0 - 4 ]");
        List<Tasks> tasks = this._taskService.GetTasksByPeriod(choice, this._userId);

        if (!tasks.Any())
        {
            this._taskView.DisplayErrorMessage("No Task Found");
            return;
        }
        this._taskView.DisplayTask(tasks);
    }

    /// <summary>
    /// Gets recent two tasks.
    /// </summary>
    public void GetTwoRecentTasks()
    {
        this._taskView.DisplayTask(this._taskService.GetTwoRecentTasks(this._userId));
    }
    private Tasks GetTask(List<Tasks> tasks)
    {
        while (true)
        {
            int serialNo = this._taskView.GetIntegerInput($"{UserPrompts.GetSerialNumber} [ 1 - {tasks.Count} ]");
            if (serialNo > tasks.Count || serialNo < 1)
            {
                this._taskView.DisplayErrorMessage($"{ErrorMessages.InvalidSerialNumber} [ 1 - {tasks.Count} ]");
                continue;
            }

            return tasks[serialNo - 1];
        }
    }

    /// <summary>
    /// Gets input from user to confirm transaction selection.
    /// </summary>
    /// <param name="message"> Message displayed to user to get input. </param>
    /// <returns> True if user confirm; otherwise false. </returns>
    private bool GetConfirmation(string message)
    {
        string? choice;
        while (true)
        {
            choice = this._taskView.GetConformation(message);
            if (choice.Equals("N", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            else if (!choice.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                this._taskView.DisplayErrorMessage(ErrorMessages.InvalidOption);
                continue;
            }

            return true;
        }
    }
}
