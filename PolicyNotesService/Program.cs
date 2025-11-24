using Microsoft.EntityFrameworkCore;
using PolicyNotesService.Data;
using PolicyNotesService.Models;
using PolicyNotesService.Repositories;
using PolicyNotesService.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("ChubbPolicyDB"));


builder.Services.AddScoped<INoteRepository, NoteRepository>();
builder.Services.AddScoped<INoteService, NoteService>();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();




app.MapGet("/notes", async (INoteService service) =>
{
    var notes = await service.GetAllNotesAsync();
    return Results.Ok(notes);
})
.WithName("GetAllNotes");


app.MapGet("/notes/{id}", async (int id, INoteService service) =>
{
    var note = await service.GetNoteByIdAsync(id);
    return note is not null ? Results.Ok(note) : Results.NotFound();
})
.WithName("GetNoteById");


app.MapPost("/notes", async (PolicyNote note, INoteService service) =>
{
    try
    {
        var createdNote = await service.CreateNoteAsync(note);
        return Results.Created($"/notes/{createdNote.Id}", createdNote);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(ex.Message);
    }
})
.WithName("CreateNote");

app.Run();

public partial class Program { }