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


            RegisterViews(builder);
            RegisterViewModels(builder);
            RegisterServices(builder);

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }


        private static MauiAppBuilder RegisterViews(this MauiAppBuilder mauiAppBuilder)
        {
            mauiAppBuilder.Services.AddSingleton<MainPage>();
            mauiAppBuilder.Services.AddTransient<CustomersPage>();
            mauiAppBuilder.Services.AddTransient<AddCustomerPage>();
            mauiAppBuilder.Services.AddTransient<CustomerHousePage>();
            return mauiAppBuilder;
        }

        private static MauiAppBuilder RegisterViewModels(this MauiAppBuilder mauiAppBuilder)
        {
            mauiAppBuilder.Services.AddTransient<CustomersViewModel>();
            mauiAppBuilder.Services.AddTransient<CustomerHouseViewModel>();
            return mauiAppBuilder;
        }

        private static MauiAppBuilder RegisterServices(this MauiAppBuilder mauiAppBuilder)
        {
            mauiAppBuilder.Services.AddSingleton(typeof(LocalDbService<>));
            mauiAppBuilder.Services.AddSingleton<CustomerValidationService>();
            return mauiAppBuilder;
        }


    }
}
