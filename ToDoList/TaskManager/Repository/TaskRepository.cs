using System.Linq.Expressions;
using ToDoList.TaskManager.Enums;
using ToDoList.TaskManager.Model;

namespace ToDoList.TaskManager.Repository;

public class TaskRepository
{
    private readonly List<Tasks> _tasks;
    private readonly JsonRepository _jsonFileManager;
    private readonly string _filePath;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskRepository"/> class.
    /// </summary>
    /// <param name="path"> File path. </param>
    /// <param name="fileManager"> Json file manager instance. </param>
    public TaskRepository(string path, JsonRepository fileManager)
    {
        this._filePath = path;
        this._jsonFileManager = fileManager;
        if (!File.Exists(this._filePath))
        {
            File.WriteAllText(this._filePath, string.Empty);
            this._tasks = new List<Tasks>();
            return;
        }

        this._tasks = this._jsonFileManager.LoadAll<Tasks>(this._filePath);
    }

    public void AddTask(Tasks task)
    {
        this._tasks.Add(task);
        this._jsonFileManager.WriteAll(this._filePath,this._tasks);
    }

    public void RemoveTask(Guid taskId)
    {
        Tasks task = this._tasks.First(t => t.TaskId == taskId);
        this._tasks.Remove(task);
        this._jsonFileManager.WriteAll(this._filePath,this._tasks);
    }

    public List<Tasks> GetAllTasks(Guid userId)
    {
        return this._tasks.Where(tasks => tasks.UserId.Equals(userId)).ToList();
    }

    public void UpdateTasks(Tasks updatedTask)
    {
        Tasks task = this._tasks.First(task => task.TaskId == updatedTask.TaskId);

        task.TaskHeading = updatedTask.TaskHeading;
        task.TaskDescription = updatedTask.TaskDescription;
        task.TargetDate = updatedTask.TargetDate;

        this._jsonFileManager.WriteAll(this._filePath, this._tasks);
    }

    public List<Tasks> GetTasksBetweenPeriod(CalendarOptions options, Guid userId)
    {
        List<Tasks> tasks = new List<Tasks>();
        switch (options)
        {
            case CalendarOptions.Day:
                return this._tasks.Where(task => task.TargetDate.Date == DateTime.Now.Date && task.UserId.Equals(userId)).ToList();
            case CalendarOptions.Month:
                return this._tasks.Where(task => task.TargetDate.Date >= DateTime.Now.Date && task.UserId.Equals(userId) && task.TargetDate.Date <= DateTime.Now.AddMonths(1).Date).ToList();
            case CalendarOptions.Year:
                return this._tasks.Where(task => task.TargetDate.Date >= DateTime.Now.Date && task.UserId.Equals(userId) && task.TargetDate.Date <= DateTime.Now.AddYears(1).Date).ToList();
        }
        return tasks;
    }
}
