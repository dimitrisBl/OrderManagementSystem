using Microsoft.Extensions.Logging;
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

            // TODO: CustomerService class to LocalDBClass
            builder.Services.AddSingleton<CustomersService>();

            builder.Services.AddTransient<AddCustomerPage>();  
            builder.Services.AddTransient<AddCustomerPageViewModel>();
    
            builder.Services.AddTransient<CustomersPage>();
            builder.Services.AddSingleton<CustomersPageViewModel>();
            

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
