using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace BookCatalog.ViewModel;

public class MainWindowViewModel
{

    public bool Desiralase()
    {
        string text = File.ReadAllText("books.json");
        if (text == null)
            return false;
        DB.Books = JsonSerializer.Deserialize<List<Book>>(text);
        return true;
    }
}