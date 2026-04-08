using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Endpoints;

public static class TodoEndpoints
{
    public static void MapTodoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/todos");

        group.MapGet("/", async (ITodoService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapGet("/{id:int}", async (int id, ITodoService service) =>
        {
            var item = await service.GetByIdAsync(id);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/", async (TodoItem item, ITodoService service) =>
        {
            // Basic validation stub - candidates can improve with AI
            if (string.IsNullOrWhiteSpace(item.Title))
                return Results.BadRequest("Title is required");

            var created = await service.AddAsync(item);
            return Results.Created($"/api/todos/{created.Id}", created);
        });

        // Stub for new feature
        group.MapPatch("/{id:int}/complete", async (int id, ITodoService service) =>
        {
            var success = await service.MarkCompleteAsync(id);
            return success ? Results.NoContent() : Results.NotFound();
        });

        // DELETE and PUT stubs can be added similarly
    }
}