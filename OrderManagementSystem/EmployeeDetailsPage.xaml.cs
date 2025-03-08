using OrderManagementSystem.ViewModel;

namespace OrderManagementSystem;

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

        //((EmployeesViewModel)BindingContext).InitializeDetailsPage(this);
    }

    //protected override void OnNavigatingFrom(NavigatingFromEventArgs args)
    //{
    //    base.OnNavigatingFrom(args);
    //    ((EmployeesViewModel)BindingContext).InitializeDetailsPage(this);

    //}
}