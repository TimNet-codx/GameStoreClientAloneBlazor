using System;
using GameStoreClient.Models;

namespace GameStoreClient.Clients;

public class GamesClient
{
    private readonly List<GameSummary> games =
      [
        new(){
        Id = 1,
        Name = "Street Fighter I",
        Genre = "Fighting",
        Price = 19.00M,
        ReleaseDate = new DateOnly(1992,7, 15)
       },
        new(){
        Id = 2,
        Name = "Street Fighter II",
        Genre = "Fighting",
        Price = 19.00M,
        ReleaseDate = new DateOnly(1992,7, 15)
       },
        new(){
        Id = 3,
        Name = "Street Fighter III",
        Genre = "Fighting",
        Price = 19.00M,
        ReleaseDate = new DateOnly(1992,7, 15)
       },
        new(){
        Id = 4,
        Name = "Street Fighter IIV",
        Genre = "Fighting",
        Price = 19.00M,
        ReleaseDate = new DateOnly(1992,7, 15)
       } ,
        new(){
        Id = 5,
        Name = "Street Fighter V",
        Genre = "Fighting",
        Price = 19.00M,
        ReleaseDate = new DateOnly(1992,7, 15)
       },
        new(){
        Id = 6,
        Name = "Street Fighter VI",
        Genre = "Fighting",
        Price = 19.00M,
        ReleaseDate = new DateOnly(1992,7, 15)
       }
      ];

    private readonly Genre[] genres = new GenresClient().GetGenres();
    public GameSummary[] GetGames() => [.. games];

    public void AddGame(GameDetails game)
    {
        // ArgumentException.ThrowIfNullOrWhiteSpace(game.GenreId);
        // var genre = genres.Single(genre => genre.Id == int.Parse(game.GenreId));
        Genre genre = GetGenreById(game.GenreId);

        var gameSummary = new GameSummary
        {
            Id = games.Count + 1,
            Name = game.Name,
            // Genre = game.GenreId,
            Genre = genre.Name,
            Price = game.Price,
            ReleaseDate = game.ReleaseDate
        };

        games.Add(gameSummary);
    }



    public GameDetails GetGame(int id)
    {
        // var game = games.Find(game => game.Id == id);
        // GameSummary? game = games.Find(game => game.Id == id);
        // ArgumentNullException.ThrowIfNull(game);

        GameSummary? game = GetGameSummaryById(id);

        var genre = genres.Single(genre => string.Equals(genre.Name, game.Genre, StringComparison.OrdinalIgnoreCase));

        return new GameDetails
        {
            Id = game.Id,
            Name = game.Name,
            GenreId = genre.Id.ToString(),
            Price = game.Price,
            ReleaseDate = game.ReleaseDate
        };
    }

    public void UpdateGame(GameDetails updatedGame)
    {
        var genre = GetGenreById(updatedGame.GenreId);
        GameSummary existingGame = GetGameSummaryById(updatedGame.Id);

        existingGame.Name = updatedGame.Name;
        existingGame.Genre = genre.Name;
        existingGame.Price = updatedGame.Price;
        existingGame.ReleaseDate = updatedGame.ReleaseDate;
    }
    
    public void DeleteGame(int id)
    {
        var game = GetGameSummaryById(id);
        games.Remove(game);
    }




    private GameSummary GetGameSummaryById(int id)
    {
        GameSummary? game = games.Find(game => game.Id == id);
        ArgumentNullException.ThrowIfNull(game);
        return game;
    }

    private Genre GetGenreById(string? id)
    {
       ArgumentException.ThrowIfNullOrWhiteSpace(id);
       return genres.Single(genre => genre.Id == int.Parse(id));
    }
}
