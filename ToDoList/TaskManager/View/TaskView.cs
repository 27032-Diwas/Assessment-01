using System.Globalization;
using System.Text.RegularExpressions;
using ToDoList.TaskManager.Constants;
using ToDoList.TaskManager.Helper;
using ToDoList.TaskManager.Model;

namespace ToDoList.TaskManager.View;

public class TaskView
{
    /// <summary>
    /// Clears console.
    /// </summary>
    public void ClearConsole()
    {
        Console.Clear();
        Console.WriteLine("\x1b[3J");
    }

    /// <summary>
    /// Display the string passed as a parameter.
    /// </summary>
    /// <param name="message"> Message that need to be displayed. </param>
    public void DisplayMessage(string message) => Console.WriteLine(message);

    /// <summary>
    /// Display the string passed as a parameter in red color.
    /// </summary>
    /// <param name="errorMessage"> Error message that need to be displayed. </param>
    public void DisplayErrorMessage(string errorMessage)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(errorMessage);
        Console.ResetColor();
        Console.WriteLine();
    }

    /// <summary>
    /// Displays the string passed as a parameter in green color.
    /// </summary>
    /// <param name="successMessage"> Success that need to be displayed. </param>
    public void DisplaySuccessMessage(string successMessage)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(successMessage);
        Console.ResetColor();
        Console.WriteLine();
    }

    /// <summary>
    /// Gets a valid menu option selected by the user.
    /// </summary>
    /// <typeparam name="T"> The enumeration type. </typeparam>
    /// <param name="message"> The message displayed before the menu options. </param>
    /// <param name="prompt"> The message displayed to get option from user. </param>
    /// <returns>
    /// The selected enumeration value.
    /// </returns>
    public T GetMenuChoice<T>(string message, string prompt)
        where T : struct, Enum
    {
        while (true)
        {
            Console.WriteLine($"{message}\n");
            DisplayOptions<T>();
            Console.WriteLine(prompt);
            string input = string.Concat(Console.ReadLine()?.Where(c => !char.IsWhiteSpace(c)) ?? string.Empty);
            if (input.Equals(HeaderMessages.Exit, StringComparison.OrdinalIgnoreCase))
            {
                throw new OperationCanceledException();
            }

            if (Enum.TryParse(input, true, out T choice) &&
                Enum.IsDefined(typeof(T), choice))
            {
                return choice;
            }

            Console.Clear();
            Console.WriteLine("\x1b[3J");
            this.DisplayErrorMessage($"{ErrorMessages.InvalidOption}");
        }
    }

    public void DisplayTask(List<Tasks> tasks)
    {
        int i = 1;
        foreach (Tasks task in tasks)
        {
            Console.WriteLine($"Task:{i++}\nTask Heading: {task.TaskHeading}\nTask Description:{task.TaskDescription}\nTarget Date:{task.TargetDate}\nTask Recurrence: {task.TargetRecurrence}\n");
            Console.WriteLine("------------------");
        }
    }

    /// <summary>
    /// Waits for the user to press a key and then clears the console.
    /// </summary>
    public void GetAnyKey()
    {
        Console.WriteLine($"\n{UserPrompts.GetAnyKey}");
        Console.ReadKey();
        Console.Clear();
        Console.WriteLine("\x1b[3J");
    }

    /// <summary>
    /// Gets task heading.
    /// </summary>
    /// <param name="optional"> Optional or necessary property. </param>
    /// <returns> Heading as a string. </returns>
    public string GetHeading(bool optional = false)
    {
        return this.GetValidatedInput(
            UserPrompts.GetHeading,
            optional,
            Validation.IsValidTaskHeader,
            ErrorMessages.InvalidHeader);
    }

    /// <summary>
    /// Gets task description.
    /// </summary>
    /// <param name="optional"> Optional or necessary property. </param>
    /// <returns> Description as a string. </returns>
    public string GetDescription(bool optional = false)
    {
        return this.GetValidatedInput(
            UserPrompts.GetDescription,
            optional,
            Validation.IsValidTaskDescription,
            ErrorMessages.InvalidDescription);
    }

    /// <summary>
    /// Gets date from user.
    /// </summary>
    /// <param name="prompt"> Prompt displayed to user. </param>
    /// <param name="isUpdateOperation"> Update or add operation input. </param>
    /// <returns> Valid date. </returns>
    /// <exception cref="OperationCanceledException"> Exception for cancelling operation.</exception>
    public DateTime? GetDate(string prompt, bool isUpdateOperation = false)
    {
        string[] formats = { "dd-MM-yyyy", "dd-MM-yy", "yyyy-MM-dd", "yyyy-MM-dd HH:mm:ss" };

        while (true)
        {
            Console.WriteLine(prompt);
            string? userInput = Console.ReadLine();
            if (isUpdateOperation && string.IsNullOrWhiteSpace(userInput))
            {
                return null;
            }
            if (string.IsNullOrWhiteSpace(userInput))
            {
                this.DisplayErrorMessage("Date can't be empty");
                continue;
            }

            if (userInput.Equals(HeaderMessages.Exit, StringComparison.OrdinalIgnoreCase))
            {
                throw new OperationCanceledException();
            }

            if (!DateTime.TryParseExact(userInput, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                this.DisplayErrorMessage(ErrorMessages.InvalidDate);
                continue;
            }
            DateOnly dateOnly = DateOnly.FromDateTime(date);
            if (!Validation.IsValidTargetDate(dateOnly))
            {
                this.DisplayErrorMessage(ErrorMessages.InvalidDate);
                continue;
            }

            return date;
        }
    }

    /// <summary>
    /// Gets conformation message.
    /// </summary>
    /// <param name="prompt"> Prompt displayed to user to get input. </param>
    /// <returns> Conformation as string. </returns>
    public string GetConformation(string prompt)
    {
        return this.GetStringInput(prompt);
    }

    /// <summary>
    /// Gets input from user which is a valid number.
    /// </summary>
    /// <param name="prompt"> Message that needs to be displayed. </param>
    /// <returns> Null if user chooses to exit process; otherwise user input. </returns>
    public int GetIntegerInput(string prompt)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            string? userInput = Console.ReadLine();
            if (string.IsNullOrEmpty(userInput))
            {
                this.DisplayErrorMessage(ErrorMessages.InvalidNumber);
                continue;
            }

            if (userInput.Equals(HeaderMessages.Exit, StringComparison.OrdinalIgnoreCase))
            {
                throw new OperationCanceledException();
            }

            if (!int.TryParse(userInput, out int integerInput))
            {
                this.DisplayErrorMessage(ErrorMessages.InvalidNumber);
                continue;
            }

            return integerInput;
        }
    }

    /// <summary>
    /// Displays all values defined in the specific enum values.
    /// </summary>
    /// <typeparam name="T"> Type : enum </typeparam>
    /// <param name="excluded"> Name of Enum </param>
    private static void DisplayOptions<T>(params T[] excluded)
        where T : Enum
    {
        foreach (T optionCategory in Enum.GetValues(typeof(T)))
        {
            if (excluded.Contains(optionCategory))
            {
                continue;
            }

            string? displayName = Regex.Replace(optionCategory.ToString(), @"(?<!^)([A-Z])", " $1");
            Console.WriteLine($"[{Convert.ToInt32(optionCategory)}] {displayName}");
        }
    }

    /// <summary>
    /// Gets input from user which is not null or empty.
    /// </summary>
    /// <param name="prompt"> Represents message displayed to user to get input. </param>
    /// <returns> Null if user chooses to exit process; otherwise user input. </returns>
    private string GetStringInput(string prompt)
    {
        while (true)
        {
            this.DisplayMessage(prompt);
            string userInput = (Console.ReadLine() ?? string.Empty).Trim();

            if (userInput.Equals(HeaderMessages.Exit, StringComparison.OrdinalIgnoreCase))
            {
                throw new OperationCanceledException();
            }

            return userInput.Trim();
        }
    }

    /// <summary>
    /// Prompts the user for input and validates the entered value using the specified validation function.
    /// Continues prompting until a valid value is provided. Optionally allows empty input.
    /// </summary>
    /// <param name="prompt"> The message displayed to the user when requesting input. </param>
    /// <param name="optional"> Indicates whether the input is optional. If <c>true</c>, an empty or whitespace value is accepted. </param>
    /// <param name="isValidField"> A function used to validate the user input. Returns <c>true</c> if the input is valid; otherwise, <c>false</c>. </param>
    /// <param name="errorMessage"> The message displayed when the entered input fails validation. </param>
    /// <returns> The validated user input, or an empty string if the field is optional and no value is entered. </returns>
    private string GetValidatedInput(string prompt, bool optional, Predicate<string> isValidField, string errorMessage)
    {
        int tries = Configurables.Tries;
        string input = this.GetStringInput(prompt);
        tries--;
        if (optional && string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        while (!isValidField(input))
        {
            if (tries == 0)
            {
                throw new InvalidDataException("No attempt left, Please try again." + Environment.NewLine);
            }

            this.DisplayErrorMessage(errorMessage);
            this.DisplayErrorMessage($"Tries left: {tries--}\n");
            input = this.GetStringInput(prompt);
        }

        return input;
    }
}
