using Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Model;
using Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Pages
{
    /// <summary>
    /// Логика взаимодействия для MaterialsPage.xaml
    /// </summary>
    public partial class MaterialsPage : Page
    {
        private Dmitriev_Gerber_PR10ProductionAndLogisticsManagementEntities _context;
        private Employers _employer;

        public MaterialsPage(Employers employer)
        {
            InitializeComponent();
            _context = DBHelper.GetContext();
            _employer = employer;
            LoadPage();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddMaterialOrderPage(_employer));
        }

        private void LoadPage()
        {
            var orders = _context.MaterialOrders.ToList();

            LViewOrders.ItemsSource = orders;
        }
    }
}
