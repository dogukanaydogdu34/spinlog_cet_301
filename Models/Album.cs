using SQLite;

namespace Spinlog.Models;

[Table("albums")]
public class Album
{
    public const int CoverColorCount = 6;

    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(100)]
    public string Title { get; set; } = "";

    [NotNull, MaxLength(100)]
    public string Artist { get; set; } = "";

    public int? Year { get; set; }

    public int Rating { get; set; }

    [MaxLength(500)]
    public string? Review { get; set; }

    public DateTime AddedAtUtc { get; set; } = DateTime.UtcNow;

    [Ignore]
    public string Stars => StarsFor(Rating);

    [Ignore]
    public string Subtitle => Year is null ? Artist : $"{Artist}, {Year}";

    [Ignore]
    public bool HasReview => !string.IsNullOrWhiteSpace(Review);

    [Ignore]
    public string Initials => string.Concat(
        Title.Split(' ', StringSplitOptions.RemoveEmptyEntries)
             .Take(2)
             .Select(word => char.ToUpperInvariant(word[0])));

    [Ignore]
    public int CoverIndex => Title.Sum(letter => letter) % CoverColorCount;

    public static string StarsFor(int rating) =>
        new string('★', rating) + new string('☆', 5 - rating);
}
