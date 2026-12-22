using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Spinlog.Models;
using Spinlog.Services;
using SQLite;

namespace Spinlog.ViewModels;

public partial class AlbumsViewModel : ObservableObject
{
    private readonly IAlbumRepository _repository;

    private IReadOnlyList<Album> _all = [];

    public ObservableCollection<Album> Albums { get; } = [];

    [ObservableProperty]
    private string _searchText = "";

    [ObservableProperty]
    private string _emptyMessage = "";

    [ObservableProperty]
    private string _statusMessage = "";

    [ObservableProperty]
    private string _deleteError = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string _errorMessage = "";

    public bool HasError => ErrorMessage != "";

    public AlbumsViewModel(IAlbumRepository repository) => _repository = repository;

    [RelayCommand]
    private async Task LoadAsync()
    {
        DeleteError = "";
        ErrorMessage = "";
        try
        {
            _all = await _repository.GetAllAsync();
            ShowMatches();
        }
        catch (SQLiteException ex)
        {
            Debug.WriteLine(ex);
            EmptyMessage = "";
            ErrorMessage = "Could not open your albums.";
        }
    }

    [RelayCommand]
    private async Task DeleteAsync(Album? album)
    {
        if (album is null) return;

        try
        {
            await _repository.DeleteAsync(album.Id);
        }
        catch (SQLiteException ex)
        {
            Debug.WriteLine(ex);
            DeleteError = $"Could not delete {album.Title}. Please press Delete again.";
            return;
        }

        await LoadCommand.ExecuteAsync(null);
    }

    partial void OnSearchTextChanged(string value) => ShowMatches();

    private void ShowMatches()
    {
        var query = SearchText?.Trim() ?? "";
        Albums.Clear();
        foreach (var album in _all)
        {
            if (album.Title.Contains(query, StringComparison.OrdinalIgnoreCase)
                || album.Artist.Contains(query, StringComparison.OrdinalIgnoreCase))
                Albums.Add(album);
        }

        EmptyMessage = _all.Count == 0
            ? "No albums yet. Add your first one."
            : "Nothing matches that search.";
        StatusMessage = Albums.Count == 1 ? "1 album" : $"{Albums.Count} albums";
    }
}
