using ToDoList.Authentication.Controller;
using ToDoList.Authentication.Repository;
using ToDoList.Authentication.Service;
using ToDoList.Authentication.View;

namespace ToDoList;

public class Program
{
    public static void Main()
    {
        JsonRepository jsonRepository = new();
        UserRepository userRepository = new("User.json", jsonRepository);
        UserService userService = new(userRepository);
        UserView userView = new();
        UserController userController = new(userView, userService);

        userController.GetMenuOption();

        
    }
}
