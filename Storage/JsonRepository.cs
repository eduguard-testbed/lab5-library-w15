using System.Text.Json;

namespace Library.Storage;

// клас для збереження даних у json файл
public class JsonStore : IRepository
{
    private string _shlyahVal;

    public JsonStore(string shlyahVal = "library.json")
    {
        _shlyahVal = shlyahVal;
    }

    public LibraryData Load()
    {
        try
        {
            if (!File.Exists(_shlyahVal))
            {
                return new LibraryData();
            }

            string tekstVal = File.ReadAllText(_shlyahVal);
            if (string.IsNullOrWhiteSpace(tekstVal))
            {
                return new LibraryData();
            }

            var daniVal = JsonSerializer.Deserialize<LibraryData>(tekstVal);
            if (daniVal == null)
            {
                return new LibraryData();
            }

            return daniVal;
        }
        catch (Exception exx)
        {
            Console.WriteLine("Помилка при читанні файлу: " + exx.Message);
            return new LibraryData();
        }
    }

    public void Save(LibraryData info)
    {
        try
        {
            var opciiVal = new JsonSerializerOptions();
            opciiVal.WriteIndented = true;
            string tekstVal = JsonSerializer.Serialize(info, opciiVal);
            File.WriteAllText(_shlyahVal, tekstVal);
        }
        catch (Exception exx)
        {
            Console.WriteLine("Не вдалося зберегти файл: " + exx.Message);
        }
    }
}
