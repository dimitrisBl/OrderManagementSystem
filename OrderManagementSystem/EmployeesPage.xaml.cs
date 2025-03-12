namespace OrderManagementSystem;

using OrderManagementSystem.ViewModel;

public partial class EmployeesPage : ContentPage
{
	public EmployeesPage(EmployeesViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        await ((EmployeesViewModel)BindingContext).LoadEmployees();
    }
}