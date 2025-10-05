using System;
using Microsoft.EntityFrameworkCore;
using web_learn.Data;
using web_learn.Dtos;
using web_learn.Entities;
using web_learn.Mapping;

namespace web_learn.Endpoints;

public static class GameEndpoints
{
    const string GetNameEndpoint = "GetName";
    public static List<GameSummaryDto> games = new();
    public static RouteGroupBuilder MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/v1/api");
        group.MapGet("/", () => "Hello World!");
        group.MapGet("/game", (GameStoreContext dbContext) =>
            dbContext.Games
                .Include(game => game.Genre)
                .Select(game => game.ToGameDetailsDto())
                .AsNoTracking()
                .ToListAsync()
        );
        group.MapGet("/game/{id}", async (int id , GameStoreContext dbContext) => {
            Game? game = await dbContext.Games.FindAsync(id);
            return game is null ? Results.NotFound() : Results.Ok(game);
        })
            .WithName(GetNameEndpoint);
        group.MapPost("/game", (CreateGameDto newGame,GameStoreContext dbContext) =>
        {
            Game game = newGame.ToEntity();
            game.Genre = dbContext.Genres.Find(newGame.GenreId);
            dbContext.Games.Add(game);
            dbContext.SaveChanges();
            return Results.CreatedAtRoute(GetNameEndpoint, new { id = game.Id }, game.ToGameDetailsDto());
        }).WithParameterValidation();

        group.MapPut("/game/{id}", async (int id, UpdateGameDto updatedGame,GameStoreContext dbContext) =>
        {
            var existingGame = await dbContext.Games.FindAsync(id);
            if (existingGame is null)
            {
                return Results.NotFound();
            }
            dbContext.Entry(existingGame)
                    .CurrentValues
                    .SetValues(updatedGame.ToEntity(id));
            await dbContext.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapDelete("/game/{id}", async (int id , GameStoreContext dbContext) =>
        {
            await dbContext.Games
                .Where(game => game.Id == id)
                .ExecuteDeleteAsync();
            return Results.NoContent();
        });
        return group;
    }
}
