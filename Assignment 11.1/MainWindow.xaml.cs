using Assignment_11._1.Models;
using Assignment_11._1.Services;
using Assignment_11._1.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Assignment_11._1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ICRUD crud;// create
        Book newProduct = new Book();
        Book? selectedProduct = null;
        public MainWindow(ICRUD _crud)// inject
        {
            InitializeComponent();
            this.crud = _crud;// equate
            ProductGrid.ItemsSource = crud.GetProducts();
            AddProductGrid.DataContext = newProduct;// binding each prop from product to input comtrols
        }
        private void AddProduct(object sender, RoutedEventArgs e)
        {
            crud.AddProduct(newProduct);
            MessageBox.Show("Product added !");
            ProductGrid.ItemsSource = crud.GetProducts();
            newProduct = new Book();
            AddProductGrid.DataContext = newProduct;

        }
        private void UpdateProductforEdit(object sender, RoutedEventArgs e)
        {
            selectedProduct = (sender as FrameworkElement)?.DataContext as Book;
            UpdateProductGrid.DataContext = selectedProduct;

        }
        private void DeleteProduct(object sender, RoutedEventArgs e)
        {
            var product = (sender as FrameworkElement)?.DataContext as Book;
            crud.DeleteProduct(product);
            MessageBox.Show("Product deleted");
            ProductGrid.ItemsSource = crud?.GetProducts();
        }
        private void UpdateProduct(object sender, RoutedEventArgs e)
        {
            crud.UpdateProduct(selectedProduct);
            MessageBox.Show("Product updated successfully!");
            ProductGrid.ItemsSource = crud.GetProducts();

        }

    }
}