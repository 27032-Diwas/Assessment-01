using ToDoList.TaskManager.Controller;
using ToDoList.TaskManager.Repository;
using ToDoList.TaskManager.Service;
using ToDoList.TaskManager.View;

namespace ToDoList;

public class Program
{
    public static void Main()
    {
        JsonRepository jsonRepository = new ();
        TaskRepository taskRepository = new ("Tasks.json", jsonRepository);
        TaskService taskService = new (taskRepository);
        TaskView taskView = new ();
        TaskController taskController = new (taskService, taskView, Guid.NewGuid());

        taskController.GetMenuOption();
    }
}
