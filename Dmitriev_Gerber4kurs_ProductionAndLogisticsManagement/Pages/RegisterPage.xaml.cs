using Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Model;
using Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Services;
using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Pages
{
    /// <summary>
    /// Логика взаимодействия для RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {
        private Dmitriev_Gerber_PR10ProductionAndLogisticsManagementEntities _context;

        public RegisterPage()
        {
            InitializeComponent();
            _context = DBHelper.GetContext();
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (!IsValid())
                return;

            var user = _context.Employers.FirstOrDefault(u => u.Login == tbLogin.Text);

            if (user != null)
            {
                MessageBox.Show("Пользователь с данным логином или паролем уже существует", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                var newEmployer = new Employers();
                newEmployer.Login = tbLogin.Text;
                newEmployer.Password = tbPassword.Text;
                newEmployer.FirstName = tbFirstname.Text;
                newEmployer.LastName = tbLastname.Text;
                newEmployer.MiddleName = tbMiddlename.Text;
                newEmployer.Post_ID = 1;
                newEmployer.Departament_ID = 1;
                newEmployer.Qualification_ID = 1;
                newEmployer.Rate_ID = 1;
                newEmployer.EmployerStatus_ID = 1;
                newEmployer.UserRole_ID = 1;

                _context.Employers.Add(newEmployer);
                _context.SaveChanges();

                MessageBox.Show("Успешная регистрация", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new MainPage(newEmployer));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool IsValid()
        {
            var sb = new StringBuilder();

            if (string.IsNullOrEmpty(tbFirstname.Text))
                sb.AppendLine("Имя должно быть заполнено");
            if (string.IsNullOrEmpty(tbLastname.Text))
                sb.AppendLine("Фамилия должна быть заполнена");
            if (string.IsNullOrEmpty(tbLogin.Text))
                sb.AppendLine("Логин должен быть заполнен");
            if (string.IsNullOrEmpty(tbPassword.Text))
                sb.AppendLine("Пароль должен быть заполнен");

            if (sb.Length != 0)
            {
                MessageBox.Show($"Проблема(ы) при регистрации: \n{sb.ToString()}", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }
    }
}
