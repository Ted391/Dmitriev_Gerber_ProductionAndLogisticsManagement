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
    /// Логика взаимодействия для AddEditOrderPage.xaml
    /// </summary>
    public partial class AddEditOrderPage : Page
    {
        private Dmitriev_Gerber_PR10ProductionAndLogisticsManagementEntities _context;
        private Orders _order;
        private Employers _employers;

        public AddEditOrderPage(Employers employer, Orders order = null)
        {
            InitializeComponent();
            _context = DBHelper.GetContext();
            _order = order;
            _employers = employer;
            LoadPage();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!IsValid())
                return;

            try
            {
                var newOrder = new Orders();

                newOrder.Client_ID = cmbClient.SelectedIndex + 1;
                newOrder.Products.Article = cmbProduct.SelectedValue.ToString();
                newOrder.Amount = int.Parse(tbAmount.Text);
                newOrder.OrderPriority_ID = cmbPriority.SelectedIndex + 1;
                newOrder.Deadline = DateTime.Parse(tbDeadline.Text);
                newOrder.OrderStatus_ID = 1;

                _context.Orders.Add(newOrder);
                _context.SaveChanges();

                MessageBox.Show("Успешное создание заказа", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService.Navigate(new OrdersPage(_employers));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (!IsValid())
                return;

            try
            {
                var order = _context.Orders.First(x => x.Order_ID == _order.Order_ID);

                order.Client_ID = cmbClient.SelectedIndex + 1;
                order.Products.Article = cmbProduct.SelectedValue.ToString();
                order.Amount = int.Parse(tbAmount.Text);
                order.OrderPriority_ID = cmbPriority.SelectedIndex + 1;
                order.Deadline = DateTime.Parse(tbDeadline.Text);
                order.OrderStatus_ID = cmbStatus.SelectedIndex + 1;

                _context.SaveChanges();

                MessageBox.Show("Успешное изменение заказа", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService.Navigate(new OrdersPage(_employers));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool IsValid()
        {
            var sb = new StringBuilder();

            if (!int.TryParse(tbAmount.Text, out int value) || value < 0 || value > int.MaxValue)
                sb.AppendLine("Количество должно быть заполнено, не может быть меньше 0 или больше максимально допустимого числа");
            if (DateTime.TryParse(tbDeadline.Text, out var date) || date < DateTime.Now)
                sb.AppendLine("некорректно выбранная дата, или выбрана дата ранее текущей");
            if (cmbClient.SelectedIndex == -1)
                sb.AppendLine("Клиент должен быть указан");
            if (cmbPriority.SelectedIndex == -1)
                sb.AppendLine("Приоритет должен быть указан");
            if (cmbProduct.SelectedIndex == -1)
                sb.AppendLine("Продукт должен быть указан");

            if (sb.Length != 0)
            {
                MessageBox.Show($"Проблема(ы) при создании/редактировании заказа: \n{sb.ToString()}", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void LoadPage()
        {
            cmbClient.ItemsSource = _context.Clients.Select(c => c.Title).ToList();

            cmbPriority.ItemsSource = _context.OrderPriorities.Select(p => p.Name).ToList();

            cmbProduct.ItemsSource = _context.Products.Select(p => p.Article).ToList();

            cmbStatus.ItemsSource = _context.OrderStatuses.Select(s => s.Name).ToList();

            if (_order == null)
            {
                btnAdd.Visibility = Visibility.Visible;
                return;
            }

            txtStatus.Visibility = Visibility.Visible;
            cmbStatus.Visibility = Visibility.Visible;
            btnUpdate.Visibility = Visibility.Visible;

            cmbClient.SelectedIndex = (int)_order.Client_ID + 1;
            cmbProduct.SelectedItem = _order.Products.Article;
            tbAmount.Text = _order.Amount.ToString();
            cmbPriority.SelectedIndex = (int)_order.OrderPriority_ID + 1;
            tbDeadline.Text = _order.Deadline.ToString();
        }
    }
}
