namespace OrderManagementSystem.ViewModel;

using OrderManagementSystem.Model;
using OrderManagementSystem.Service;

using CommunityToolkit.Mvvm.ComponentModel;
using System.Diagnostics.CodeAnalysis;

[QueryProperty(nameof(Customer), "Customer")]
public class CustomerHouseViewModel : ObservableObject
{

    private string floor;
    private string remarks;
    private string address;
    private string addressRemarks;
    private double squareMeters;

    [AllowNull]
    public Customer Customer { get; set; } = null; // For Query Property Binding

    public CustomerHouseViewModel()
    {
    }

    #region "Public Properties"
    public string Floor
    { get => floor; set => SetProperty(ref floor, value); }

    public string Remarks
    { get => remarks; set => SetProperty(ref remarks, value); }

    public string Address
    { get => address; set => SetProperty(ref address, value); }

    public string AddressRemarks
    { get => addressRemarks; set => SetProperty(ref addressRemarks, value); }
    public double SquareMeters
    { get => squareMeters; set => SetProperty(ref squareMeters, value); }

    #endregion

}
