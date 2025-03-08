namespace OrderManagementSystem;

using OrderManagementSystem.ViewModel;

public partial class EmployeeDetailsPage : ContentPage
{
	public EmployeeDetailsPage(EmployeesViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
		SalaryMethodPicker.SelectedIndex = 2;
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        EmployeesViewModel viewModel = (EmployeesViewModel)BindingContext;

        if (viewModel.EmployeeIsEditing)
            SalaryMethodPicker.SelectedItem = viewModel.Employee.SalaryMethod;
    }

}