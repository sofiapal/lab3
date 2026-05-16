using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using palianytsia_lab3_library.Services;
using palianytsia_lab3_library.ViewModels;
using palianytsia_lab3_library.Views;

namespace palianytsia_lab3_library;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Services
        builder.Services.AddSingleton<IBookService, BookService>();

        // ViewModels
        builder.Services.AddSingleton<BookListViewModel>();
        builder.Services.AddTransient<BookDetailViewModel>();

        // Views
        builder.Services.AddSingleton<BookListPage>();
        builder.Services.AddTransient<BookDetailPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}