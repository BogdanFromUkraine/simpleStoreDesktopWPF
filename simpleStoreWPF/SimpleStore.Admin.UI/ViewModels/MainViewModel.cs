using System.Collections.ObjectModel;
using System.Windows.Input;
using SimpleStore.Admin.Core.Entities;
using SimpleStore.Admin.Core.Interfaces;
using SimpleStore.Admin.UI.Commands;

namespace SimpleStore.Admin.UI.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly IProductRepository _productRepository;
    private readonly Func<ProductEditWindow> _editWindowFactory;
    private Product? _selectedProduct;

    public ObservableCollection<Product> Products { get; } = new();

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set => SetProperty(ref _selectedProduct, value);
    }

    public ICommand LoadProductsCommand { get; }
    public ICommand AddProductCommand { get; }
    public ICommand EditProductCommand { get; }
    public ICommand DeleteProductCommand { get; }

    public MainViewModel(IProductRepository productRepository, Func<ProductEditWindow> editWindowFactory)
    {
        _productRepository = productRepository;
        _editWindowFactory = editWindowFactory;

        LoadProductsCommand = new RelayCommand(async _ => await LoadProductsAsync());
        AddProductCommand = new RelayCommand(async _ => await AddProductAsync());
        EditProductCommand = new RelayCommand(async _ => await EditProductAsync(), _ => SelectedProduct != null);
        DeleteProductCommand = new RelayCommand(async _ => await DeleteProductAsync(), _ => SelectedProduct != null);

        // Автоматично завантажуємо товари при створенні ViewModel
        _ = LoadProductsAsync();
    }

    private async Task LoadProductsAsync()
    {
        var products = await _productRepository.GetAllAsync();
        Products.Clear();
        foreach (var product in products)
        {
            Products.Add(product);
        }
    }

    private async Task AddProductAsync()
    {
        var window = _editWindowFactory();
        var vm = (ProductEditViewModel)window.DataContext;
        vm.LoadProduct(null);

        if (window.ShowDialog() == true)
        {
            var newProduct = vm.ToProduct();
            await _productRepository.AddAsync(newProduct);
            await LoadProductsAsync();
        }
    }

    private async Task EditProductAsync()
    {
        if (SelectedProduct == null) return;

        var window = _editWindowFactory();
        var vm = (ProductEditViewModel)window.DataContext;
        vm.LoadProduct(SelectedProduct);

        if (window.ShowDialog() == true)
        {
            var updatedProduct = vm.ToProduct();
            await _productRepository.UpdateAsync(updatedProduct);
            await LoadProductsAsync();
        }
    }

    private async Task DeleteProductAsync()
    {
        if (SelectedProduct == null) return;

        await _productRepository.DeleteAsync(SelectedProduct.Id);
        await LoadProductsAsync();
    }
}