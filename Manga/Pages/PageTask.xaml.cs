using Manga.ApplicationData;
using Manga.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Manga.Pages
{
    public partial class PageTask : Page
    {
        private List<ProductViewModel> _products = new List<ProductViewModel>();
        public PageTask() { InitializeComponent(); InitializePage(); }
        public void InitializePage()
        {
            BtnAdd.Visibility = AppConnect.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            InitializeFilters(); LoadProducts();
        }
        public void InitializeFilters()
        {
            CbCategory.Items.Clear(); CbCategory.Items.Add(new Category { ID = 0, Name = "Все стили" });
            foreach (var c in AppConnect.model01.Categories) CbCategory.Items.Add(c);
            CbCategory.SelectedIndex = 0;
            CbSort.ItemsSource = new[] { "Без сортировки", "Стоимость по возрастанию", "Стоимость по убыванию" };
            CbSort.SelectedIndex = 0;
            CbView.ItemsSource = new[] { "Список", "Плитка" };
            CbView.SelectedIndex = 0;
        }
        public void LoadProducts()
        {
            var search = (TbSearch.Text ?? "").ToLower();
            var query = AppConnect.model01.Products.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => ((x.Name ?? "") + " " + (x.Description ?? "")).ToLower().Contains(search));
            if (CbCategory.SelectedItem is Category cat && cat.ID != 0) query = query.Where(x => x.CategoryID == cat.ID);
            if (CbSort.SelectedIndex == 1) query = query.OrderBy(x => x.Price);
            if (CbSort.SelectedIndex == 2) query = query.OrderByDescending(x => x.Price);
            _products = query.Select(x => new ProductViewModel(x)).ToList();
            LvProducts.ItemsSource = _products; IcProducts.ItemsSource = _products;
            LvProducts.Visibility = CbView.SelectedIndex == 1 ? Visibility.Collapsed : Visibility.Visible;
            TileScroll.Visibility = CbView.SelectedIndex == 1 ? Visibility.Visible : Visibility.Collapsed;
            UpdateCounter();
            if (_products.Count == 0) MessageBox.Show("Комнаты не найдены. Измените поиск или фильтр.", "Поиск", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        public void UpdateCounter() => TbCounter.Text = $"Найдено: {_products.Count}";
        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) => LoadProducts();
        private void CbCategory_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadProducts();
        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadProducts();
        private void CbView_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadProducts();
        private Product GetProduct(object tag) => (tag as ProductViewModel)?.Product;
        private void AdminButton_Loaded(object sender, RoutedEventArgs e) { if (sender is Button b) b.Visibility = AppConnect.IsAdmin ? Visibility.Visible : Visibility.Collapsed; }
        private void BtnAdd_Click(object sender, RoutedEventArgs e) => AppFrame.frmMain.Navigate(new AddRecip(0));
        private void BtnEdit_Click(object sender, RoutedEventArgs e) { var p = GetProduct((sender as Button)?.Tag); if (AppConnect.IsAdmin && p != null) AppFrame.frmMain.Navigate(new AddRecip(p.ID)); }
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var p = GetProduct((sender as Button)?.Tag); if (!AppConnect.IsAdmin || p == null) return;
            if (MessageBox.Show("Удалить выбранную комнату?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            AppConnect.model01.Products.Remove(p); AppConnect.model01.SaveChanges(); LoadProducts();
        }
        private void BtnFavorite_Click(object sender, RoutedEventArgs e) { var p = GetProduct((sender as Button)?.Tag); if (p == null) return; if (!AppConnect.model01.Favorites.Any(x => x.UserID == AppConnect.CurrentUser.ID && x.ProductID == p.ID)) AppConnect.model01.Favorites.Add(new Favorite { ID = AppConnect.model01.NextFavoriteId(), UserID = AppConnect.CurrentUser.ID, ProductID = p.ID, Product = p }); AppConnect.model01.SaveChanges(); MessageBox.Show("Комната добавлена в избранное", "Избранное", MessageBoxButton.OK, MessageBoxImage.Information); }
        private void BtnLogout_Click(object sender, RoutedEventArgs e) { AppConnect.CurrentUser = null; AppFrame.frmMain.Navigate(new Auth()); }
        private void Product_MouseDoubleClick(object sender, MouseButtonEventArgs e) { if (e.ClickCount < 2) return; var p = GetProduct((sender as FrameworkElement)?.DataContext); if (p != null) new RoomDetailsWindow(p) { Owner = Window.GetWindow(this) }.ShowDialog(); }
    }
    public class ProductViewModel
    {
        public Product Product { get; }
        public ProductViewModel(Product product) { Product = product; }
        public string Name => Product.Name; public string Description => Product.Description; public decimal Price => Product.Price; public string CategoryName => Product.CategoryName; public int TablesCount => Product.TablesCount;
        public string ImagePath => ImageHelper.GetProductImagePath(Product.Image);
    }
}
