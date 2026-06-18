using Manga.ApplicationData;
using Manga.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace Manga
{
    public partial class CartWindow : Window
    {
        private List<CartItemViewModel> _cartItems = new List<CartItemViewModel>();

        public CartWindow()
        {
            InitializeComponent();
            LoadCart();
        }

        private void LoadCart()
        {
            _cartItems = AppConnect.model01.CartItems
                .Where(x => x.UserID == AppConnect.CurrentUser.ID)
                .Select(x => new CartItemViewModel(x))
                .ToList();
            LvCart.ItemsSource = _cartItems;
            TbTotal.Text = $"Итого: {_cartItems.Sum(x => x.Product.Price * x.Quantity)} ₽";
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (LvCart.SelectedItem is CartItemViewModel selected)
            {
                AppConnect.model01.CartItems.Remove(selected.CartItem);
                AppConnect.model01.SaveChanges();
                LoadCart();
            }
        }

        private void BtnOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Корзина пустая");
                return;
            }

            var path = PdfReceiptWriter.CreateReceipt("Checks", AppConnect.CurrentUser, _cartItems.Select(x => x.CartItem));
            MessageBox.Show("PDF чек сформирован: " + path);
        }
    }

    public class CartItemViewModel
    {
        public CartItem CartItem { get; }
        public CartItemViewModel(CartItem cartItem) { CartItem = cartItem; }
        public Product Product => CartItem.Product;
        public int Quantity => CartItem.Quantity;
        public string ImagePath => ImageHelper.GetProductImagePath(CartItem.Product?.Image);
    }
}
