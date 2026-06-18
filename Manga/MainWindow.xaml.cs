using Manga.ApplicationData;
using Manga.Pages;
using System.Windows;

namespace Manga
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            AppFrame.frmMain = MainFrame;
            AppFrame.frmMain.Navigate(new Auth());
        }
    }
}
