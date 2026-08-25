using System.Text.Json;
using System.Text.Json.Serialization;

namespace ToDoList.Authentication.Repository;

public class JsonRepository
{

    private readonly JsonSerializerOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="JsonRepository"/> class.
    /// </summary>
    public JsonRepository()
    {
        this._options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() },
        };
    }

    /// <summary>
    /// Writes all the user data into the file.
    /// </summary>
    /// <typeparam name="T"> Model of data. </typeparam>
    /// <param name="filePath"> The path of the file where the user data are stored. </param>
    /// <param name="list"> List of data that are to be added. </param>
    public void WriteAll<T>(string filePath, List<T> list)
    {
        string json = JsonSerializer.Serialize(list, this._options);
        File.WriteAllText(filePath, json);
    }

    /// <summary>
    /// Reads all the user data from the file.
    /// </summary>
    /// <typeparam name="T"> Model of data. </typeparam>
    /// <param name="filePath"> Path of the file. </param>
    /// <returns> List of data that are stored in the file. </returns>
    public List<T> LoadAll<T>(string filePath)
    {
        string text = File.ReadAllText(filePath);
        if (string.IsNullOrEmpty(text))
        {
            return new List<T>();
        }

        List<T> list = JsonSerializer.Deserialize<List<T>>(text, this._options) ?? new List<T>();

        return list;
    }
}
