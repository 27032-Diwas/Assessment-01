namespace ToDoList.TaskManager.Helper;

/// <summary>
/// Contain all validation methods.
/// </summary>
public static class Validation
{
    /// <summary>
    /// Determine whether task description is valid or not.
    /// </summary>
    /// <param name="taskDescription"> Description of task. </param>
    /// <returns> True if description is valid; otherwise false. </returns>
    public static bool IsValidTaskDescription(string taskDescription)
    {
        return !string.IsNullOrEmpty(taskDescription) && taskDescription.Length < 100;
    }

    /// <summary>
    /// Determine whether task header is valid or not.
    /// </summary>
    /// <param name="taskHeader"> Task header. </param>
    /// <returns> True if header is valid; otherwise false. </returns>
    public static bool IsValidTaskHeader(string taskHeader)
    {
        return !string.IsNullOrEmpty(taskHeader) && taskHeader.Length < 50;
    }

    /// <summary>
    /// Determine whether target date is valid or not.
    /// </summary>
    /// <param name="targetDate"> Target date. </param>
    /// <returns> True if date is valid; otherwise false. </returns>
    public static bool IsValidTargetDate(DateOnly targetDate)
    {
        DateOnly date = DateOnly.FromDateTime(DateTime.Now);
        return targetDate >= date;
    }

    /// <summary>
    /// Determine whether recursion end date is valid.
    /// </summary>
    /// <param name="recursionDate"> Recursion date. </param>
    /// <param name="targetDate"> Target date. </param>
    /// <returns> True if date is valid; otherwise false. </returns>
    public static bool IsValidRecursionDate(DateOnly recursionDate, DateOnly targetDate)
    {
        return recursionDate >= targetDate;
    }
}
