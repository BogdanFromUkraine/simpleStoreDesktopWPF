using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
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
    private string _searchText = string.Empty;

    // Самі дані: тут лежать УСІ товари, фільтр їх не видаляє
    public ObservableCollection<Product> Products { get; } = new();

    // "Вікно-перегляд" над Products: показує тільки ті товари, що пройшли фільтр.
    // DataGrid прив'язаний саме до нього.
    public ICollectionView ProductsView { get; }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set => SetProperty(ref _selectedProduct, value);
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            // SetProperty повертає true, тільки якщо текст справді змінився
            if (SetProperty(ref _searchText, value))
                ProductsView.Refresh(); // перерахувати фільтр для всіх товарів
        }
    }

    public ICommand ClearSearchCommand { get; }
    public ICommand LoadProductsCommand { get; }
    public ICommand AddProductCommand { get; }
    public ICommand EditProductCommand { get; }
    public ICommand DeleteProductCommand { get; }

    public MainViewModel(IProductRepository productRepository, Func<ProductEditWindow> editWindowFactory)
    {
        _productRepository = productRepository;
        _editWindowFactory = editWindowFactory;

        ProductsView = CollectionViewSource.GetDefaultView(Products);
        ProductsView.Filter = FilterProduct;

        ClearSearchCommand = new RelayCommand(_ => SearchText = string.Empty, _ => SearchText.Length > 0);
        LoadProductsCommand = new RelayCommand(async _ => await LoadProductsAsync());
        AddProductCommand = new RelayCommand(async _ => await AddProductAsync());
        EditProductCommand = new RelayCommand(async _ => await EditProductAsync(), _ => SelectedProduct != null);
        DeleteProductCommand = new RelayCommand(async _ => await DeleteProductAsync(), _ => SelectedProduct != null);

        // Автоматично завантажуємо товари при створенні ViewModel
        _ = LoadProductsAsync();
    }

    // WPF викликає цей метод для КОЖНОГО товару: true — показати рядок, false — сховати
    private bool FilterProduct(object item)
    {
        if (string.IsNullOrWhiteSpace(SearchText))
            return true;

        if (item is not Product product)
            return false;

        var search = SearchText.Trim();
        return product.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
            || product.Sku.Contains(search, StringComparison.OrdinalIgnoreCase);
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