using Microsoft.Extensions.DependencyInjection;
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
            mauiAppBuilder.Services.AddTransient<EmployeesPage>();
            mauiAppBuilder.Services.AddTransient<AddCustomerPage>();
            mauiAppBuilder.Services.AddTransient<CustomerItemsPage>();
            mauiAppBuilder.Services.AddTransient<CustomerItemPage>();
            mauiAppBuilder.Services.AddTransient<EmployeeDetailsPage>();
            return mauiAppBuilder;
        }

        private static MauiAppBuilder RegisterViewModels(this MauiAppBuilder mauiAppBuilder)
        {
            mauiAppBuilder.Services.AddTransient<CustomersViewModel>();
            mauiAppBuilder.Services.AddTransient<EmployeesViewModel>();
            mauiAppBuilder.Services.AddTransient<CustomerItemsViewModel>();
            mauiAppBuilder.Services.AddTransient<CustomerItemViewModel>();
            return mauiAppBuilder;
        }

        private static MauiAppBuilder RegisterServices(this MauiAppBuilder mauiAppBuilder)
        {
            mauiAppBuilder.Services.AddHttpClient(); // Register HttpClient globally

            // Register LocalDbService for all generic types
            mauiAppBuilder.Services.AddSingleton(typeof(LocalDbService<>));

            // Register SyncService<T> with HttpClient
            mauiAppBuilder.Services.AddHttpClient<SyncService<Customer>>(client =>
            {
                client.BaseAddress = new Uri("https://6u658ccsvg.execute-api.eu-north-1.amazonaws.com/");
            });

            // Add SyncService<T> as a transient service (short-lived instances)
            mauiAppBuilder.Services.AddTransient(typeof(SyncService<>));

            mauiAppBuilder.Services.AddSingleton<ValidationService>();


            return mauiAppBuilder;
        }

 
    }
}
