using Microsoft.Extensions.Logging;
using Spinlog.Services;
using Spinlog.ViewModels;
using Spinlog.Views;

namespace Spinlog;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        string databasePath = Path.Combine(FileSystem.AppDataDirectory, "albums.db3");
        builder.Services.AddSingleton<IAlbumRepository>(_ => new SqliteAlbumRepository(databasePath));
        builder.Services.AddSingleton<AlbumsViewModel>();
        builder.Services.AddSingleton<AddAlbumViewModel>();
        builder.Services.AddSingleton<ProfileViewModel>();
        builder.Services.AddSingleton<AlbumsPage>();
        builder.Services.AddSingleton<AddAlbumPage>();
        builder.Services.AddSingleton<ProfilePage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
