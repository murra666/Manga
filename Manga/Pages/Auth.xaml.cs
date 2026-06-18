using Manga.ApplicationData;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Manga.Pages
{
    public partial class Auth : Page
    {
        public Auth() { InitializeComponent(); }
        private void Input_TextChanged(object sender, RoutedEventArgs e) { }
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var user = AppConnect.model01.Users.FirstOrDefault(x => x.Login == TbLogin.Text.Trim() && x.Password == PbPassword.Password);
            if (user == null) { MessageBox.Show("Неверный логин или пароль"); return; }
            AppConnect.CurrentUser = user;
            AppFrame.frmMain.Navigate(new PageTask());
        }
        private void BtnReg_Click(object sender, RoutedEventArgs e) => AppFrame.frmMain.Navigate(new Reg());
    }
}
