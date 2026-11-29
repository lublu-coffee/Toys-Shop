using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace ToysShopApp
{
    public partial class AddEditOrderWindow : Window
    {
        Order editOrder = null;
        DBEntities context = DBEntities.GetContext();
        public AddEditOrderWindow(Order order = null)
        {
            InitializeComponent();
            editOrder = order;
            LoadData();
        }

        /// <summary>
        /// загрузка данных
        /// </summary>
        void LoadData()
        {
            var addresses = context.PickUpPoint.ToList();
            AddressCombo.ItemsSource = addresses;
            AddressCombo.DisplayMemberPath = "address";
            AddressCombo.SelectedValuePath = "id_pick_up_point";

            List<string> Statuses = new List<string> { "Завершен", "Новый" };
            StatusCombo.ItemsSource = Statuses;

            if (editOrder != null)
            {
                Title = "Редактирование заказа";
                Articul.Text = editOrder.code_receive.ToString();
                AddressCombo.SelectedValue = editOrder.PickUpPoint.First().id_pick_up_point;
                StatusCombo.SelectedIndex = editOrder.status ? 1 : 0;
                DateOrder.SelectedDate = editOrder.order_date;
                DateDelivery.SelectedDate = editOrder.delivery_date;
            }
            else
            {
                AddressCombo.SelectedIndex = 0;
                StatusCombo.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// сохранение изменений
        /// </summary>
        private void Save(object sender, RoutedEventArgs e)
        {
            DateTime now = DateTime.Now;
            if (DateOrder.SelectedDate == null || DateDelivery.SelectedDate == null)
            {
                MessageBox.Show(
                    "Все поля должны быть заполнены",
                    "Ошибка сохранения",
                    MessageBoxButton.OK, MessageBoxImage.Error
                );
                return;
            }
            DateTime orderDate = DateOrder.SelectedDate.Value;
            DateTime deliveryDate = DateDelivery.SelectedDate.Value;

            if (orderDate > now || orderDate < now.AddYears(-2))
            {
                MessageBox.Show(
                    "Дата заказа не может быть в будущем, а также не может быть позднее 2-х лет с текущей даты",
                    "Ошибка сохранения",
                    MessageBoxButton.OK, MessageBoxImage.Error
                );
                return;
            }
            if (orderDate > deliveryDate || deliveryDate > now.AddYears(2))
            {
                MessageBox.Show(
                    "Дата доставки не может быть раньше даты заказа, а также не может быть больше 2-х лет с текущей даты",
                    "Ошибка сохранения",
                    MessageBoxButton.OK, MessageBoxImage.Error
                );
                return;
            }

            var address = context.PickUpPoint.Where(p =>
                p.id_pick_up_point == (int)AddressCombo.SelectedValue).First();
            if (editOrder != null)
            {
                editOrder.status = StatusCombo.SelectedIndex == 1;
                editOrder.order_date = (DateTime)DateOrder.SelectedDate;
                editOrder.delivery_date = (DateTime)DateDelivery.SelectedDate;
                editOrder.PickUpPoint.Clear();
                editOrder.PickUpPoint.Add(address);
            }
            else
            {
                int lastId = 1;
                int lastCode = 100;
                if (context.Order.Any())
                {
                    lastId = context.Order.Max(o => o.id_order) + 1; 
                    lastCode = context.Order.Max(o => o.id_order) + 1; 
                }
               
                Order newOrder = new Order()
                {
                    id_order = lastId,
                    code_receive = lastCode,
                    status = StatusCombo.SelectedIndex == 1,
                    delivery_date = (DateTime)DateDelivery.SelectedDate,
                    order_date = (DateTime)DateOrder.SelectedDate,
                };
                context.Order.Add(newOrder);
                context.SaveChanges();
                newOrder.PickUpPoint.Add(address);
            }
            context.SaveChanges();
            MessageBox.Show(
                    "Изменения сохранены успешно !!",
                    "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information
                );
            Close();
        }

        private void Exit(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
