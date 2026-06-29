using Manga.Models;
using Manga.ApplicationData;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Manga.Pages
{
    public class RoomDetailsWindow : Window
    {
        public RoomDetailsWindow(Product room)
        {
            Title = "Подробная информация о комнате";
            MinWidth = 420; MinHeight = 420; Width = 560; Height = 620; WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var panel = new StackPanel { Margin = new Thickness(16) };
            panel.Children.Add(new Image { Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri(ImageHelper.GetProductImagePath(room.Image), System.UriKind.RelativeOrAbsolute)), Height = 240, Stretch = Stretch.Uniform });
            panel.Children.Add(new TextBlock { Text = room.Name, FontSize = 24, FontWeight = FontWeights.Bold, TextWrapping = TextWrapping.Wrap });
            panel.Children.Add(new TextBlock { Text = "Стиль: " + room.CategoryName });
            panel.Children.Add(new TextBlock { Text = "Количество столов: " + room.TablesCount });
            panel.Children.Add(new TextBlock { Text = "Стоимость аренды: " + room.Price + " ₽" });
            panel.Children.Add(new TextBlock { Text = "Описание: " + room.Description, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 0) });
            Content = new ScrollViewer { Content = panel };
        }
    }
}
