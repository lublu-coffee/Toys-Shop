using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ToysShopApp
{
    public partial class OrderListWindow : Window
    {
        DBEntities context = DBEntities.GetContext();
        public OrderListWindow()
        {
            InitializeComponent();
            AuthCheck();
            LoadData();
        }

        /// <summary>
        /// аутентификация
        /// </summary>
        void AuthCheck()
        {
            if (AuthUser.IsAuth)
            {
                currentUserName.Text = AuthUser.UserName;
                if (AuthUser.Role == "Администратор")
                {
                    AddBtn.Visibility = Visibility.Visible;
                    AddBtn.IsEnabled = true;
                }
            }
        }

        /// <summary>
        /// загрузка данных
        /// </summary>
        void LoadData()
        {
            OrderList.Items.Clear();
            var orders = context.Order.ToList();
            foreach (var order in orders)
            {
                var ord = new OrderControl(order);
                ord.DeleteOrderAction += LoadData;
                OrderList.Items.Add(ord);
            }
        }

        private void Exit(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void AddOrder(object sender, RoutedEventArgs e)
        {
            new AddEditOrderWindow().ShowDialog();
            LoadData();
        }
    }
}
