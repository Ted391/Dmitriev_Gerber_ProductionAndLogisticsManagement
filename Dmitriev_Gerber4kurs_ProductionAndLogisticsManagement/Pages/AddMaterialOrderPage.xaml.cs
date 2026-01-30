using Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Model;
using Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddMaterialOrderPage.xaml
    /// </summary>
    public partial class AddMaterialOrderPage : Page
    {
        private Dmitriev_Gerber_PR10ProductionAndLogisticsManagementEntities _context;
        MaterialOrders _materialOrder = new MaterialOrders();
        List<PurchaseMaterialReceipts> _orderMaterials = new List<PurchaseMaterialReceipts>();
        decimal _totalPrice = 0;

        public AddMaterialOrderPage(Employers employer)
        {
            InitializeComponent();
            _context = DBHelper.GetContext();
            cmbSupplier.ItemsSource = _context.Suppliers.Select(s => s.Title).ToList();
            cmbMaterial.ItemsSource = _context.Materials.Select(m => m.Name).ToList();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedMaterial = cmbMaterial.SelectedItem as Materials;

                int materialCount = int.Parse(tbCount.Text);

                if (selectedMaterial == null)
                {
                    MessageBox.Show("Выберите материал", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (materialCount <= 0)
                {
                    MessageBox.Show("Укажите количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                PurchaseMaterialReceipts ordrMaterial = new PurchaseMaterialReceipts();

                ordrMaterial.Material_ID = selectedMaterial.Material_ID;
                ordrMaterial.Count = materialCount;
                ordrMaterial.Price = decimal.Parse(materialCount.ToString()) * selectedMaterial.TotalPrice;

                _totalPrice += ordrMaterial.Price;

                _orderMaterials.Add(ordrMaterial);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedSupplier = cmbSupplier.SelectedItem as Suppliers;

                DateTime date = DateTime.Parse(tbDate.Text);

                if (selectedSupplier == null)
                {
                    MessageBox.Show("Выберите поставщика", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (date == null)
                {
                    MessageBox.Show("Укажите дату", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _materialOrder.Supplier_ID = selectedSupplier.INN;
                _materialOrder.AllPrice = _totalPrice;
                _materialOrder.Date = date;

                _context.MaterialOrders.Add(_materialOrder);
                _context.SaveChanges();

                foreach (var material in _orderMaterials)
                {
                    material.MaterialOrder_ID = _materialOrder.MaterialOrder_ID;
                    _context.PurchaseMaterialReceipts.Add(material);
                }

                _context.SaveChanges();

                MessageBox.Show("Информация сохранена", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
