using System.Windows.Input;
using SimpleStore.Admin.Core.Entities;
using SimpleStore.Admin.UI.Commands;

namespace SimpleStore.Admin.UI.ViewModels;

public class ProductEditViewModel : ViewModelBase
{
    private string _name = string.Empty;
    private string _sku = string.Empty;
    private decimal _price;
    private int _quantity;

    public Guid Id { get; private set; }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string Sku
    {
        get => _sku;
        set => SetProperty(ref _sku, value);
    }

    public decimal Price
    {
        get => _price;
        set => SetProperty(ref _price, value);
    }

    public int Quantity
    {
        get => _quantity;
        set => SetProperty(ref _quantity, value);
    }

    public bool DialogResult { get; private set; }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public Action? CloseAction { get; set; }

    public ProductEditViewModel()
    {
        SaveCommand = new RelayCommand(_ => Save());
        CancelCommand = new RelayCommand(_ => Cancel());
    }

    public void LoadProduct(Product? product)
    {
        if (product == null)
        {
            Id = Guid.NewGuid();
            Name = string.Empty;
            Sku = string.Empty;
            Price = 0;
            Quantity = 0;
        }
        else
        {
            Id = product.Id;
            Name = product.Name;
            Sku = product.Sku;
            Price = product.Price;
            Quantity = product.Quantity;
        }
    }

    public Product ToProduct()
    {
        return new Product
        {
            Id = Id,
            Name = Name,
            Sku = Sku,
            Price = Price,
            Quantity = Quantity
        };
    }

    private void Save()
    {
        // Базова валідація
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Sku))
            return;

        DialogResult = true;
        CloseAction?.Invoke();
    }

    private void Cancel()
    {
        DialogResult = false;
        CloseAction?.Invoke();
    }
}