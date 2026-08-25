using System.Security.Cryptography.X509Certificates;
using ToDoList.TaskManager.Enums;

namespace ToDoList.TaskManager.Model;

public class Tasks
{
    public Tasks(Guid taskId, Guid userId, string taskHeading, string taskDescription, DateTime targetDate, Recurrence targetRecurrence)
    {
        TaskId = taskId;
        UserId = userId;
        TaskHeading = taskHeading;
        TaskDescription = taskDescription;
        TargetDate = targetDate;
        TargetRecurrence = targetRecurrence;
    }

    public Guid TaskId { get; init; }

    public Guid UserId { get; init; }

    public string TaskHeading { get; set; } = string.Empty;

    public string TaskDescription { get; set; } = string.Empty;

    

    public DateTime TargetDate { get; set; }

    public Recurrence TargetRecurrence { get; set; }

    public Tasks Clone()
    {
        return new Tasks(this.TaskId, this.UserId, this.TaskHeading, this.TaskDescription, this.TargetDate, this.TargetRecurrence);
    }
}
