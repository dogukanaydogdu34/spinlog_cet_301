using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Spinlog.Models;
using Spinlog.Services;
using SQLite;

namespace Spinlog.ViewModels;

public record StarButton(int Value, string Symbol);

public partial class AddAlbumViewModel : ObservableObject
{
    private const int OldestYear = 1900;

    private readonly IAlbumRepository _repository;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _title = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _artist = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsYearInvalid))]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _year = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Stars))]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private int _rating;

    [ObservableProperty]
    private string _review = "";

    [ObservableProperty]
    private string _statusMessage = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string _errorMessage = "";

    public bool HasError => ErrorMessage != "";

    public AddAlbumViewModel(IAlbumRepository repository) => _repository = repository;

    public IReadOnlyList<StarButton> Stars =>
        Enumerable.Range(1, 5)
            .Select(n => new StarButton(n, n <= Rating ? "★" : "☆"))
            .ToList();

    public bool IsYearInvalid => !TryReadYear(out _);

    [RelayCommand]
    private void Rate(int stars) => Rating = stars;

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        if (!TryReadYear(out int? year) || !HasRequiredFields()) return;

        var album = new Album
        {
            Title = Title.Trim(),
            Artist = Artist.Trim(),
            Year = year,
            Rating = Rating,
            Review = string.IsNullOrWhiteSpace(Review) ? null : Review.Trim()
        };

        StatusMessage = "";
        ErrorMessage = "";
        try
        {
            await _repository.AddAsync(album);
            Clear();
            StatusMessage = $"Saved {album.Title}.";
        }
        catch (SQLiteException ex)
        {
            Debug.WriteLine(ex);
            ErrorMessage = "Could not save the album. Try again.";
        }
    }

    private bool CanSave() => HasRequiredFields() && !IsYearInvalid;

    private bool HasRequiredFields() =>
        !string.IsNullOrWhiteSpace(Title)
        && !string.IsNullOrWhiteSpace(Artist)
        && Rating is >= 1 and <= 5;

    private bool TryReadYear(out int? year)
    {
        year = null;
        if (string.IsNullOrWhiteSpace(Year)) return true;
        if (!int.TryParse(Year, out int number)) return false;
        if (number < OldestYear || number > DateTime.Now.Year) return false;

        year = number;
        return true;
    }

    private void Clear()
    {
        Title = "";
        Artist = "";
        Year = "";
        Rating = 0;
        Review = "";
    }
}
