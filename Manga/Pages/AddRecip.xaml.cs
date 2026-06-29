using Manga.ApplicationData;
using Manga.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Manga.Pages
{
    public partial class AddRecip : Page
    {
        private Product _product; private readonly List<string> _images = new List<string>(); private int _currentIndex;
        public AddRecip(int id)
        {
            InitializeComponent();
            _product = id == 0 ? new Product { ID = 0, CreatedAt = DateTime.Now } : AppConnect.model01.Products.FirstOrDefault(x => x.ID == id);
            if (_product == null) _product = new Product { ID = 0, CreatedAt = DateTime.Now };
            DataContext = _product; InitializeComboBoxes(); InitializeImages(); TbTitle.Text = _product.ID == 0 ? "Добавление комнаты" : "Редактирование комнаты";
        }
        private void InitializeComboBoxes() { CbCategory.ItemsSource = AppConnect.model01.Categories; CbCategory.SelectedItem = AppConnect.model01.Categories.FirstOrDefault(x => x.ID == _product.CategoryID); }
        private void InitializeImages() { _images.Clear(); if (!string.IsNullOrWhiteSpace(_product.Image)) _images.Add(_product.Image); ShowImage(); }
        private void ShowImage()
        {
            if (_images.Count == 0) { ImgPreview.Source = null; return; }
            _currentIndex = (_currentIndex + _images.Count) % _images.Count;
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", _images[_currentIndex]);
            if (File.Exists(path)) ImgPreview.Source = new BitmapImage(new Uri(path));
        }
        private void BtnPrevImage_Click(object sender, RoutedEventArgs e) { _currentIndex--; ShowImage(); }
        private void BtnNextImage_Click(object sender, RoutedEventArgs e) { _currentIndex++; ShowImage(); }
        private void BtnLoadImage_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp" };
            if (dlg.ShowDialog() != true) return;
            var imgDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images"); Directory.CreateDirectory(imgDir);
            var fileName = Guid.NewGuid() + Path.GetExtension(dlg.FileName); File.Copy(dlg.FileName, Path.Combine(imgDir, fileName), true);
            _product.Image = fileName; TbImage.Text = fileName; _images.Add(fileName); _currentIndex = _images.Count - 1; ShowImage();
        }
        private void CbCategory_SelectionChanged(object sender, SelectionChangedEventArgs e) { if (CbCategory.SelectedItem is Category c) { _product.CategoryID = c.ID; _product.Category = c; } }
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_product.Name)) { MessageBox.Show("Введите название комнаты", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (_product.TablesCount <= 0) { MessageBox.Show("Количество столов должно быть больше 0", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (_product.Price <= 0) { MessageBox.Show("Стоимость аренды должна быть больше 0", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            var selected = CbCategory.SelectedItem as Category; var category = selected == null ? null : AppConnect.model01.Categories.FirstOrDefault(x => x.ID == selected.ID);
            if (category == null) { MessageBox.Show("Выберите стиль оформления", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            _product.CategoryID = category.ID; _product.Category = category;
            if (_product.ID == 0) { _product.ID = AppConnect.model01.NextProductId(); AppConnect.model01.Products.Add(_product); }
            AppConnect.model01.SaveChanges(); AppFrame.frmMain.Navigate(new PageTask());
        }
        private void BtnBack_Click(object sender, RoutedEventArgs e) => AppFrame.frmMain.Navigate(new PageTask());
    }
}
