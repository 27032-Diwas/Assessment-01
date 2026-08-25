using ToDoList.Authentication.Enums;

namespace ToDoList.Authentication.Constants;

public static class Configurables
{
    /// <summary>
    /// Represents the maximum number of tries.
    /// </summary>
    public const int Tries = 3;

    /// <summary>
    /// Represents the max menu range.
    /// </summary>
    public static readonly int MaxMenuRange = Convert.ToInt32(MainMenu.Login);
}
