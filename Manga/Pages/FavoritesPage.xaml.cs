using Manga.ApplicationData;
using Manga.Models;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Manga.Pages
{
    public partial class FavoritesPage : Page
    {
        public FavoritesPage() { InitializeComponent(); LoadFavorites(); }
        private void LoadFavorites() => LvFavorites.ItemsSource = AppConnect.model01.Favorites.Where(x => x.UserID == AppConnect.CurrentUser.ID).ToList();
        private void BtnDelete_Click(object sender, RoutedEventArgs e) { if (LvFavorites.SelectedItem is Favorite item) { AppConnect.model01.Favorites.Remove(item); AppConnect.model01.SaveChanges(); LoadFavorites(); } }
        private void BtnRecommend_Click(object sender, RoutedEventArgs e)
        {
            var tags = AppConnect.model01.Favorites.Where(x => x.UserID == AppConnect.CurrentUser.ID).SelectMany(x => (x.Product.Tags ?? "").Split(',')).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
            var rec = AppConnect.model01.Products.Where(p => tags.Any(t => (p.Tags ?? "").Contains(t))).Select(p => p.Name).Distinct();
            MessageBox.Show("Рекомендации: " + string.Join(", ", rec));
        }
        private void BtnBack_Click(object sender, RoutedEventArgs e) => AppFrame.frmMain.Navigate(new PageTask());
    }
}
