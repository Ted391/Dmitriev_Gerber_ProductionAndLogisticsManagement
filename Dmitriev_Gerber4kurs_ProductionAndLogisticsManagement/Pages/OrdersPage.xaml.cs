using Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Model;
using Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;

namespace Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        private Dmitriev_Gerber_PR10ProductionAndLogisticsManagementEntities _context;
        private Employers _employer;

        public OrdersPage(Employers employer)
        {
            InitializeComponent();
            _context = DBHelper.GetContext();
            _employer = employer;
            LoadPage();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditOrderPage(_employer));
        }

        private void cmbFiterStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var result = _context.Orders.Where(p => p.OrderStatus_ID == cmbFiterStatus.SelectedIndex + 1).ToList();
            LViewOrders.ItemsSource = result;
        }

        private void LViewOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            NavigationService.Navigate(new AddEditOrderPage(_employer, LViewOrders.SelectedItem as Orders));
        }

        private void LoadPage()
        {
            cmbFiterStatus.ItemsSource = _context.OrderStatuses.Select(os => os.Name).ToList();

            var orders = _context.Orders.ToList();
            LViewOrders.ItemsSource = orders;
        }
    }
}
