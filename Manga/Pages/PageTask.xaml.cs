using Manga.ApplicationData;
using Manga.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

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
            CbCategory.Items.Clear(); CbCategory.Items.Add(new Category { ID = 0, Name = "Все категории" });
            foreach (var c in AppConnect.model01.Categories) CbCategory.Items.Add(c);
            CbCategory.SelectedIndex = 0;
            CbSort.ItemsSource = new[] { "Без сортировки", "Цена по возрастанию", "Цена по убыванию", "Сначала новые" };
            CbSort.SelectedIndex = 0;
        }
        public void LoadProducts()
        {
            var query = AppConnect.model01.Products.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(TbSearch.Text)) query = query.Where(x => x.Name != null && x.Name.ToLower().Contains(TbSearch.Text.ToLower()));
            if (CbCategory.SelectedItem is Category cat && cat.ID != 0) query = query.Where(x => x.CategoryID == cat.ID);
            switch (CbSort.SelectedIndex) { case 1: query = query.OrderBy(x => x.Price); break; case 2: query = query.OrderByDescending(x => x.Price); break; case 3: query = query.OrderByDescending(x => x.CreatedAt); break; }
            _products = query.Select(x => new ProductViewModel(x)).ToList();
            LvProducts.ItemsSource = _products; IcProducts.ItemsSource = _products; UpdateCounter();
        }
        public void UpdateCounter() => TbCounter.Text = $"Найдено: {_products.Count}";
        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) => LoadProducts();
        private void CbCategory_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadProducts();
        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadProducts();
        private void BtnList_Click(object sender, RoutedEventArgs e) { LvProducts.Visibility = Visibility.Visible; IcProducts.Visibility = Visibility.Collapsed; }
        private void BtnTile_Click(object sender, RoutedEventArgs e) { LvProducts.Visibility = Visibility.Collapsed; IcProducts.Visibility = Visibility.Visible; }
        private Product GetProduct(object tag) => (tag as ProductViewModel)?.Product;
        private void AdminButton_Loaded(object sender, RoutedEventArgs e) { if (sender is Button button) button.Visibility = AppConnect.IsAdmin ? Visibility.Visible : Visibility.Collapsed; }
        private void BtnAdd_Click(object sender, RoutedEventArgs e) => AppFrame.frmMain.Navigate(new AddRecip(0));
        private void BtnEdit_Click(object sender, RoutedEventArgs e) { if (!AppConnect.IsAdmin) { MessageBox.Show("Редактирование доступно только администратору"); return; } var p = GetProduct((sender as Button)?.Tag); if (p != null) AppFrame.frmMain.Navigate(new AddRecip(p.ID)); }
        private void BtnDelete_Click(object sender, RoutedEventArgs e) { if (!AppConnect.IsAdmin) { MessageBox.Show("Удаление доступно только администратору"); return; } var p = GetProduct((sender as Button)?.Tag); if (p != null) { AppConnect.model01.Products.Remove(p); AppConnect.model01.SaveChanges(); LoadProducts(); } }
        private void BtnCartAdd_Click(object sender, RoutedEventArgs e) { var p = GetProduct((sender as Button)?.Tag); if (p == null) return; AppConnect.model01.CartItems.Add(new CartItem { ID = AppConnect.model01.NextCartId(), UserID = AppConnect.CurrentUser.ID, ProductID = p.ID, Product = p }); AppConnect.model01.SaveChanges(); MessageBox.Show("Добавлено в корзину"); }
        private void BtnFavorite_Click(object sender, RoutedEventArgs e) { var p = GetProduct((sender as Button)?.Tag); if (p == null) return; if (!AppConnect.model01.Favorites.Any(x => x.UserID == AppConnect.CurrentUser.ID && x.ProductID == p.ID)) AppConnect.model01.Favorites.Add(new Favorite { ID = AppConnect.model01.NextFavoriteId(), UserID = AppConnect.CurrentUser.ID, ProductID = p.ID, Product = p }); AppConnect.model01.SaveChanges(); }
        private void BtnCart_Click(object sender, RoutedEventArgs e) => AppFrame.frmMain.Navigate(new CartPage());
        private void BtnFavorites_Click(object sender, RoutedEventArgs e) => AppFrame.frmMain.Navigate(new FavoritesPage());
        private void BtnLogout_Click(object sender, RoutedEventArgs e) { AppConnect.CurrentUser = null; AppFrame.frmMain.Navigate(new Auth()); }
    }
    public class ProductViewModel
    {
        public Product Product { get; }
        public ProductViewModel(Product product) { Product = product; }
        public string Name => Product.Name; public string Description => Product.Description; public decimal Price => Product.Price; public string CategoryName => Product.CategoryName;
        public string ImagePath => string.IsNullOrWhiteSpace(Product.Image) ? null : "/Images/" + Product.Image;
    }
}
