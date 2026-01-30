using Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Model;
using Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        private Dmitriev_Gerber_PR10ProductionAndLogisticsManagementEntities _context;

        public AuthPage()
        {
            InitializeComponent();
            _context = DBHelper.GetContext();
        }

        private void btnAuth_Click(object sender, RoutedEventArgs e)
        {
            var employer = _context.Employers.FirstOrDefault(emp => emp.Login == tbLodin.Text && emp.Password == tbPassword.Text);

            if (employer == null)
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            NavigationService.Navigate(new MainPage(employer));
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }
    }
}
