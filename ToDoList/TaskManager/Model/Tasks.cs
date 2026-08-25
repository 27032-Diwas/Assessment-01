using ToDoList.TaskManager.Enums;

namespace ToDoList.TaskManager.Model;

/// <summary>
/// Contains properties and method of tasks.
/// </summary>
public class Tasks
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Tasks"/> class.
    /// </summary>
    /// <param name="taskId"> Task Id. </param>
    /// <param name="userId"> User Id. </param>
    /// <param name="taskHeading"> Heading of task. </param>
    /// <param name="taskDescription"> Description of task. </param>
    /// <param name="targetDate"> Target date of task. </param>
    /// <param name="targetRecurrence"> Target recurrence type. </param>
    public Tasks(Guid taskId, Guid userId, string taskHeading, string taskDescription, DateTime targetDate, Recurrence targetRecurrence)
    {
        TaskId = taskId;
        UserId = userId;
        TaskHeading = taskHeading;
        TaskDescription = taskDescription;
        TargetDate = targetDate;
        TargetRecurrence = targetRecurrence;
    }

    /// <summary>
    /// Gets or init.
    /// </summary>
    /// <value> Task Id. </value>
    public Guid TaskId { get; init; }

    /// <summary>
    /// Gets or init.
    /// </summary>
    /// <value> User Id. </value>
    public Guid UserId { get; init; }

    /// <summary>
    /// Gets or sets.
    /// </summary>
    /// <value> Heading of the task. </value>
    public string TaskHeading { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets.
    /// </summary>
    /// <value> Description of the task. </value>
    public string TaskDescription { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets.
    /// </summary>
    /// <value> Target date. </value>
    public DateTime TargetDate { get; set; }

    /// <summary>
    /// Gets or sets.
    /// </summary>
    /// <value> Recurrence type. </value>
    public Recurrence TargetRecurrence { get; set; }

    /// <summary>
    /// Clones the task instance.
    /// </summary>
    /// <returns> Clone instance of task. </returns>
    public Tasks Clone()
    {
        return new Tasks(this.TaskId, this.UserId, this.TaskHeading, this.TaskDescription, this.TargetDate, this.TargetRecurrence);
    }
}
