using Lab11;
using Microsoft.EntityFrameworkCore;

namespace Lab11.Tests;

public class CrudTests : IDisposable
{
    private readonly DataContext _context;

    public CrudTests()
    {
        _context = new DataContext();
        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task Create_ShouldSaveNoteToDatabase()
    {
        string text = "Тестовая заметка";
        var note = await CrudNote.Create(text);

        Assert.NotEqual(0, note.Id);
        Assert.Equal(text, note.Text);
        Assert.True(note.CreatedAt <= DateTimeOffset.Now);
    }

    [Fact]
    public async Task ReadById_ShouldReturnCorrectNote()
    {
        var note = await CrudNote.Create("Тест");

        var found = await CrudNote.Read(note.Id);
        var notFound = await CrudNote.Read(999);

        Assert.NotNull(found);
        Assert.Equal(note.Text, found.Text);
        Assert.Null(notFound);
    }

    [Theory]
    [InlineData("for", new int[] { 1, 2 })]
    [InlineData("mou", new int[] { 3 })]
    [InlineData("", new int[] { 1, 2, 3 })]
    [InlineData("xyz", new int[] { })]
    public async Task ReadBySearch_ShouldFindNotesByText(string searchText, int[] expectedIds)
    {
        var notes = new[]
        {
            new Note { Id = 1, Text = "forest path", CreatedAt = DateTimeOffset.Now },
            new Note { Id = 2, Text = "forest stream", CreatedAt = DateTimeOffset.Now },
            new Note { Id = 3, Text = "mountain river", CreatedAt = DateTimeOffset.Now }
        };

        _context.Notes.RemoveRange(_context.Notes);
        await _context.SaveChangesAsync();
        _context.Notes.AddRange(notes);
        await _context.SaveChangesAsync();

        List<Note> result = await CrudNote.Read(searchText);

        Assert.Equal(expectedIds.Length, result.Count);
        foreach (int id in expectedIds)
        {
            Assert.Contains(result, n => n.Id == id);
        }
    }

    [Fact]
    public async Task Update_ShouldChangeTextOnly()
    {
        var note = await CrudNote.Create("Старый текст");
        var oldDate = note.CreatedAt;

        await CrudNote.Update(note, "Новый текст");

        var updated = await CrudNote.Read(note.Id);
        Assert.Equal("Новый текст", updated!.Text);
        Assert.Equal(oldDate, updated.CreatedAt);
    }

    [Fact]
    public async Task Delete_ShouldRemoveNote()
    {
        var note = await CrudNote.Create("Удалить");
        int id = note.Id;

        await CrudNote.Delete(note);

        var deleted = await CrudNote.Read(id);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task FullCrudWorkflow_ShouldWorkCorrectly()
    {
        // Create
        var note = await CrudNote.Create("Начальная заметка");
        Assert.NotEqual(0, note.Id);

        // Read по ID (вместо поиска по тексту)
        var foundById = await CrudNote.Read(note.Id);
        Assert.NotNull(foundById);
        Assert.Equal("Начальная заметка", foundById.Text);

        // Update
        await CrudNote.Update(note, "Обновленная заметка");
        var updated = await CrudNote.Read(note.Id);
        Assert.Equal("Обновленная заметка", updated!.Text);

        // Delete
        await CrudNote.Delete(note);
        var deleted = await CrudNote.Read(note.Id);
        Assert.Null(deleted);
    }
}