using System.Windows;
using SimpleStore.Admin.UI.ViewModels;

namespace SimpleStore.Admin.UI;

public partial class ProductEditWindow : Window
{
    public ProductEditWindow(ProductEditViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        viewModel.CloseAction = () => DialogResult = viewModel.DialogResult;
    }
}