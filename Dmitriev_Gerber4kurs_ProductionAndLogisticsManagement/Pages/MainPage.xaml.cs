using Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        private Employers _employer;

        public MainPage(Employers employer)
        {
            InitializeComponent();
            _employer = employer;
        }

        private void btnOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersPage(_employer));
        }

        private void btnMaterials_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MaterialsPage(_employer));
        }
    }
}
