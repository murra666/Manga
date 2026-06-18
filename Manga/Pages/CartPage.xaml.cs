using Manga.ApplicationData;
using Manga.Models;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Manga.Pages
{
    public partial class CartPage : Page
    {
        public CartPage() { InitializeComponent(); LoadCart(); }
        private void LoadCart() { var data = AppConnect.model01.CartItems.Where(x => x.UserID == AppConnect.CurrentUser.ID).ToList(); LvCart.ItemsSource = data; TbTotal.Text = $"Итого: {data.Sum(x => x.Product.Price * x.Quantity)} ₽"; }
        private void BtnDelete_Click(object sender, RoutedEventArgs e) { if (LvCart.SelectedItem is CartItem item) { AppConnect.model01.CartItems.Remove(item); AppConnect.model01.SaveChanges(); LoadCart(); } }
        private void BtnOrder_Click(object sender, RoutedEventArgs e) { var file = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "check.txt"); File.WriteAllText(file, "PDF чек заказа с QR-code (заготовка): " + TbTotal.Text); MessageBox.Show("Заказ оформлен, чек сформирован: " + file); }
        private void BtnBack_Click(object sender, RoutedEventArgs e) => AppFrame.frmMain.Navigate(new PageTask());
    }
}
