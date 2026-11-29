using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ToysShopApp
{
    public partial class OrderControl : UserControl
    {
        Order order;
        DBEntities context = DBEntities.GetContext();
        public event Action DeleteOrderAction;

        public OrderControl(Order ord)
        {
            InitializeComponent();
            order = ord;
            LoadData();
            if (AuthUser.Role == "Администратор")
            {
                DeleteBtn.Visibility = Visibility.Visible;
                DeleteBtn.IsEnabled = true;
            }
        }

        void LoadData()
        {
            Articul.Text = order.code_receive.ToString();
            Status.Text = order.status ? "Новый" : "Завершен";
            Address.Text = order.PickUpPoint.First().address;
            OrderDate.Text = order.order_date.ToString("d");
            DeliveryDate.Text = order.delivery_date.ToString("d");
        }

        private void EditOrder(object sender, MouseButtonEventArgs e)
        {
            new AddEditOrderWindow(order).ShowDialog();
            LoadData();
        }

        private void Delete(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(
                    $"Вы точно хотите удалить заказ {order.code_receive} ?",
                    "Удаление заказа",
                    MessageBoxButton.YesNo, 
                    MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

            order.Order_Product.Clear();
            order.PickUpPoint.Clear();
            context.Order.Remove(order);
            context.SaveChanges();
            DeleteOrderAction?.Invoke();
        }
    }
}
