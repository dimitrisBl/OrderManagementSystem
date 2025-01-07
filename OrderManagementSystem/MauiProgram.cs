using Microsoft.Extensions.Logging;
using OrderManagementSystem.Model;
using OrderManagementSystem.Service;
using OrderManagementSystem.ViewModel;

namespace OrderManagementSystem
{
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

            builder.Services.AddSingleton<MainPage>();
            // TODO MainViewModel

            // Register the generic LocalDbService
            builder.Services.AddSingleton(typeof(LocalDbService<>));

            builder.Services.AddTransient<AddCustomerPage>();  
            builder.Services.AddTransient<AddCustomerPageViewModel>();
    
            builder.Services.AddTransient<CustomersPage>();
            builder.Services.AddTransient<CustomersPageViewModel>();
            

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
