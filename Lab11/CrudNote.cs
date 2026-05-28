using Microsoft.EntityFrameworkCore;

namespace Lab11;

public class CrudNote
{
    // Create - создание заметки
    public static async Task<Note> Create(string text, CancellationToken ct = default)
    {
        await using var db = new DataContext();
        var note = new Note
        {
            Text = text,
            CreatedAt = DateTimeOffset.Now
        };
        db.Notes.Add(note);
        await db.SaveChangesAsync(ct);
        return note;
    }

    // Read - поиск по тексту
    public static async Task<List<Note>> Read(string search, CancellationToken ct = default)
    {
        await using var db = new DataContext();
        var result = await db.Notes
            .Where(x => x.Text.ToLower().Contains(search.ToLower()))
            .ToListAsync(ct);
        return result;
    }

    // Read - поиск по ID
    public static async Task<Note?> Read(int id, CancellationToken ct = default)
    {
        await using var db = new DataContext();
        return await db.Notes.FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    // Update - обновление текста
    public static async Task Update(Note note, string newText, CancellationToken ct = default)
    {
        await using var db = new DataContext();
        note.Text = newText;
        db.Notes.Update(note);
        await db.SaveChangesAsync(ct);
    }

    // Delete - удаление
    public static async Task Delete(Note note, CancellationToken ct = default)
    {
        await using var db = new DataContext();
        db.Notes.Remove(note);
        await db.SaveChangesAsync(ct);  
    }
}