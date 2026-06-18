using Manga.ApplicationData;
using Manga.Models;
using System;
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
            var path = CreatePdfReceipt();
            if (!string.IsNullOrWhiteSpace(path)) MessageBox.Show("PDF чек сформирован: " + path);
        }

        private void BtnPay_Click(object sender, RoutedEventArgs e)
        {
            var path = CreatePdfReceipt();
            if (string.IsNullOrWhiteSpace(path)) return;

            var order = new Order
            {
                ID = AppConnect.model01.NextOrderId(),
                UserID = AppConnect.CurrentUser.ID,
                CreatedAt = DateTime.Now,
                Total = _cartItems.Sum(x => x.Product.Price * x.Quantity)
            };
            AppConnect.model01.Orders.Add(order);

            foreach (var item in _cartItems)
            {
                AppConnect.model01.OrderItems.Add(new OrderItem
                {
                    ID = AppConnect.model01.NextOrderItemId(),
                    OrderID = order.ID,
                    ProductID = item.Product.ID,
                    Quantity = item.Quantity,
                    Price = item.Product.Price
                });
            }

            AppConnect.model01.Payments.Add(new Payment { ID = AppConnect.model01.NextPaymentId(), OrderID = order.ID, Status = "Оплачено" });
            AppConnect.model01.Notifications.Add(new Notification { ID = AppConnect.model01.NextNotificationId(), UserID = AppConnect.CurrentUser.ID, Text = "Заказ оформлен и оплачен", IsRead = false });

            foreach (var item in _cartItems.Select(x => x.CartItem).ToList()) AppConnect.model01.CartItems.Remove(item);
            AppConnect.model01.SaveChanges();
            LoadCart();
            MessageBox.Show("Оплата прошла успешно. PDF чек: " + path);
        }

        private string CreatePdfReceipt()
        {
            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Корзина пустая");
                return null;
            }

            try
            {
                var checksFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Checks");
                return PdfReceiptWriter.CreateReceipt(checksFolder, AppConnect.CurrentUser, _cartItems.Select(x => x.CartItem));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сформировать PDF чек: " + ex.Message);
                return null;
            }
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
