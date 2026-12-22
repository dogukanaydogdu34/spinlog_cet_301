namespace Spinlog.Models;

public record RatingRow(string Stars, int Count, double Share);

public static class AlbumStats
{
    public static double AverageRating(IReadOnlyList<Album> albums) =>
        albums.Count == 0 ? 0 : albums.Average(a => a.Rating);

    public static List<Album> TopThree(IReadOnlyList<Album> albums) =>
        albums.OrderByDescending(a => a.Rating)
              .ThenByDescending(a => a.AddedAtUtc)
              .Take(3)
              .ToList();

    public static List<RatingRow> RatingSpread(IReadOnlyList<Album> albums)
    {
        var rows = new List<RatingRow>();
        for (int stars = 5; stars >= 1; stars--)
        {
            int count = albums.Count(a => a.Rating == stars);
            double share = albums.Count == 0 ? 0 : (double)count / albums.Count;
            rows.Add(new RatingRow(Album.StarsFor(stars), count, share));
        }
        return rows;
    }
}
