using Manga.ApplicationData;
using Manga.Models;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace Manga.Pages
{
    public partial class Reg : Page
    {
        public Reg() { InitializeComponent(); }
        private void Validate_TextChanged(object sender, TextChangedEventArgs e) => ValidatePasswords();
        private void Password_PasswordChanged(object sender, RoutedEventArgs e) => ValidatePasswords();
        private void DpBirthDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e) => ValidatePasswords();
        private void ValidatePasswords() => BtnRegister.IsEnabled = !string.IsNullOrWhiteSpace(PbPassword.Password) && PbPassword.Password == PbConfirm.Password;
        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbName.Text) || string.IsNullOrWhiteSpace(TbLogin.Text) || string.IsNullOrWhiteSpace(TbMail.Text) || string.IsNullOrWhiteSpace(TbPhone.Text) || DpBirthDate.SelectedDate == null) { MessageBox.Show("Заполните все поля"); return; }
            if (AppConnect.model01.Users.Any(x => x.Login == TbLogin.Text.Trim())) { MessageBox.Show("Логин уже занят"); return; }
            if (!Regex.IsMatch(TbMail.Text, @"^\S+@\S+\.\S+$")) { MessageBox.Show("Некорректная почта"); return; }
            if (!int.TryParse(TbExperience.Text, out var exp) || exp < 0) { MessageBox.Show("Стаж должен быть числом"); return; }
            var role = AppConnect.model01.Roles.FirstOrDefault(x => x.ID == 2);
            AppConnect.model01.Users.Add(new User { ID = AppConnect.model01.NextUserId(), Name = TbName.Text.Trim(), BirthDate = DpBirthDate.SelectedDate, Experience = exp, Login = TbLogin.Text.Trim(), Password = PbPassword.Password, Mail = TbMail.Text.Trim(), Phone = TbPhone.Text.Trim(), RoleID = role?.ID ?? 2, Role = role });
            AppConnect.model01.SaveChanges();
            MessageBox.Show("Пользователь создан");
            AppFrame.frmMain.Navigate(new Auth());
        }
        private void BtnBack_Click(object sender, RoutedEventArgs e) => AppFrame.frmMain.Navigate(new Auth());
    }
}
