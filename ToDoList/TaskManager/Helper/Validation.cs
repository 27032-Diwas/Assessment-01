namespace ToDoList.TaskManager.Helper;

public static class Validation
{
    public static bool IsValidTaskDescription(string taskDescription)
    {
        return !string.IsNullOrEmpty(taskDescription) && taskDescription.Length < 100;
    }

    public static bool IsValidTaskHeader(string taskHeader)
    {
        return !string.IsNullOrEmpty(taskHeader) && taskHeader.Length < 50;
    }

    public static bool IsValidTargetDate(DateTime targetDate)
    {
        return targetDate >= DateTime.Now;
    }
}
