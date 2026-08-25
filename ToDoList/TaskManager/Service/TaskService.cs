using ToDoList.TaskManager.Constants;
using ToDoList.TaskManager.Enums;
using ToDoList.TaskManager.Helper;
using ToDoList.TaskManager.Model;
using ToDoList.TaskManager.Repository;

namespace ToDoList.TaskManager.Service;

public class TaskService
{
    private readonly TaskRepository _taskRepository;
    public TaskService(TaskRepository taskRepository)
    {
        this._taskRepository = taskRepository;
    }

    public string AddTask(Guid userId, string taskHeading, string taskDescription, DateTime targetDate, Recurrence recurrence, DateTime endRecurrenceDate)
    {
        if (!Validation.IsValidTaskHeader(taskHeading))
        {
            return "Invalid Header";
        }
        else if (!Validation.IsValidTaskDescription(taskDescription))
        {
            return "Invalid Description";
        }
        else if (!Validation.IsValidTargetDate(DateOnly.FromDateTime(targetDate)))
        {
            return "Invalid target date";
        }
        else if (!Validation.IsValidRecursionDate(DateOnly.FromDateTime(endRecurrenceDate), DateOnly.FromDateTime(targetDate)))
        {
            return "Invalid recurrence date. Recurrence date should be in future";
        }

        TimeSpan difference = endRecurrenceDate - targetDate;
        int days = (int)difference.TotalDays;
        while (recurrence.Equals(Recurrence.Daily) & days > 0)
        {
            targetDate = targetDate.AddDays(1);
            this._taskRepository.AddTask(new Tasks(Guid.NewGuid(), userId, taskHeading, taskDescription, targetDate, recurrence));
            days--;
        }
        while (recurrence.Equals(Recurrence.Weekly) & days > 0)
        {
            targetDate = targetDate.AddDays(7);
            this._taskRepository.AddTask(new Tasks(Guid.NewGuid(), userId, taskHeading, taskDescription, targetDate, recurrence));
            days-=7;
        }
        while (recurrence.Equals(Recurrence.Monthly) & days > 0)
        {
            targetDate = targetDate.AddMonths(1);
            this._taskRepository.AddTask(new Tasks(Guid.NewGuid(), userId, taskHeading, taskDescription, targetDate, recurrence));
            days -= (int)(DateTime.Now.AddMonths(1) - DateTime.Now).TotalDays;
        }
        while (recurrence.Equals(Recurrence.Yearly) & days > 0)
        {
            targetDate = targetDate.AddYears(1);
            this._taskRepository.AddTask(new Tasks(Guid.NewGuid(), userId, taskHeading, taskDescription, targetDate, recurrence));
            days -= (int)(DateTime.Now.AddYears(1) - DateTime.Now).TotalDays;
        }

        return SuccessMessages.SuccessfulAdditionOfTask;
    }

    public List<Tasks> GetAllTasks(Guid userId)
    {
        return this._taskRepository.GetAllTasks(userId);
    }

    public void RemoveTask(Guid taskId)
    {
        this._taskRepository.RemoveTask(taskId);
    }

    public string UpdateTask(Tasks task)
    {
        if (!Validation.IsValidTaskHeader(task.TaskHeading))
        {
            return "Invalid Header";
        }
        else if (!Validation.IsValidTaskDescription(task.TaskDescription))
        {
            return "Invalid Description";
        }
        else if (!Validation.IsValidTargetDate(DateOnly.FromDateTime(task.TargetDate)))
        {
            return "Invalid target date";
        }

        this._taskRepository.UpdateTasks(task);
        return SuccessMessages.SuccessfulUpdationOfTask;
    }

    public List<Tasks> GetTasksByPeriod(CalendarOptions calendarOptions, Guid userId)
    {
        return this._taskRepository.GetTasksBetweenPeriod(calendarOptions, userId);
    }
}
