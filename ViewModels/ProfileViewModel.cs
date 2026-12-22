using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Spinlog.Models;
using Spinlog.Services;
using SQLite;

namespace Spinlog.ViewModels;

public partial class ProfileViewModel : ObservableObject
{
    private readonly IAlbumRepository _repository;

    [ObservableProperty]
    private int _albumCount;

    [ObservableProperty]
    private double _averageRating;

    [ObservableProperty]
    private IReadOnlyList<Album> _topAlbums = [];

    [ObservableProperty]
    private IReadOnlyList<RatingRow> _ratingRows = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string _errorMessage = "";

    public bool HasError => ErrorMessage != "";

    public ProfileViewModel(IAlbumRepository repository) => _repository = repository;

    [RelayCommand]
    private async Task LoadAsync()
    {
        ErrorMessage = "";
        try
        {
            var all = await _repository.GetAllAsync();

            AlbumCount = all.Count;
            AverageRating = AlbumStats.AverageRating(all);
            TopAlbums = AlbumStats.TopThree(all);
            RatingRows = AlbumStats.RatingSpread(all);
        }
        catch (SQLiteException ex)
        {
            Debug.WriteLine(ex);
            ErrorMessage = "Could not open your albums.";
        }
    }
}
