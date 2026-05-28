using Lab11;

Console.WriteLine("Работа с заметками\n");

// создаем БД если её нет
await using var db = new DataContext();
await db.Database.EnsureCreatedAsync();

// 1. создаем заметку
Console.WriteLine("1.Создаем заметку...");
var note1 = await CrudNote.Create("Купить молоко");
Console.WriteLine($"Создана: Id={note1.Id}, Текст={note1.Text}\n");

// 2. чтение всех заметок с поиском
Console.WriteLine("2. Поиск заметок по слову 'молоко'...");
var found = await CrudNote.Read("молоко");
foreach (var n in found)
{
    Console.WriteLine($"Найдено: Id={n.Id}, {n.Text}");
}
Console.WriteLine();

// 3. обновление заметки
Console.WriteLine("3.Обновляем заметку...");
await CrudNote.Update(note1, "Купить молоко и хлеб");
var updated = await CrudNote.Read(note1.Id);
Console.WriteLine($"Обновлено: {updated!.Text}\n");

// 4. удаление заметки
Console.WriteLine("4. Удаляем заметку...");
await CrudNote.Delete(note1);
var deleted = await CrudNote.Read(note1.Id);
Console.WriteLine(deleted == null ? "Заметка удалена" : "Ошибка удаления");

Console.ReadKey();