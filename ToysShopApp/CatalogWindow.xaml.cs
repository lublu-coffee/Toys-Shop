using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ToysShopApp
{
    public partial class CatalogWindow : Window
    {
        DBEntities context = DBEntities.GetContext();
        Dictionary<string, int> sortDict = new Dictionary<string, int>()
        {
            ["Не выбрано"] = 0,
            ["По возрастанию цены"] = 1,
            ["По убыванию цены"] = 2,
            ["По возрастанию количества товара"] = 3,
            ["По убыванию количества товара"] = 4
        };

        public CatalogWindow()
        {
            InitializeComponent();
            FilterData();
            LoadData();
            AuthCheck();
        }

        /// <summary>
        /// Проверка авторизации
        /// </summary>
        void AuthCheck()
        {
            if (AuthUser.IsAuth)
            {
                currentUserName.Text = AuthUser.UserName;
                if (AuthUser.Role == "Авторизированный клиент") return;
                ShowOrderBtn.Visibility = Visibility.Visible;
                ShowOrderBtn.IsEnabled = true;
                FilterBlock.Visibility = Visibility.Visible;

                if (AuthUser.Role == "Администратор")
                {
                    AddBtn.Visibility = Visibility.Visible;
                    AddBtn.IsEnabled = true;           
                }
            }
        }

        /// <summary>
        /// заугрзка данных фильтров
        /// </summary>
        void FilterData()
        {
            // фильтры
            var providers = context.Provider.Select(p => p.title).ToList();
            providers.Insert(0, "Все поставщики");
            Filtration.ItemsSource = providers;
            Filtration.SelectedIndex = 0;
            // сортировка по цене
            Sorting.ItemsSource = sortDict.Keys;
            Sorting.SelectedIndex = 0;
        }

        /// <summary>
        /// загрузка данных каталога товаров
        /// </summary>
        void LoadData()
        {
            CatalogList.Items.Clear();
            string search = Search.Text.Trim().ToLower();
            int sort = sortDict[Sorting.SelectedValue as string];
            string filter = Filtration.SelectedValue as string;

            IQueryable<Product> query = context.Product;
            // поиск
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => 
                p.title.ToLower().Contains(search) ||
                p.description.ToLower().Contains(search) ||
                p.articul.ToLower().Contains(search)
                );
            }
            // сортировка
            switch (sort)
            {
                case 1: query = query.OrderBy(p => p.price); break;
                case 2: query = query.OrderByDescending(p => p.price); break;
                case 3: query = query.OrderBy(p => p.count); break;
                case 4: query = query.OrderByDescending(p => p.count); break;
            }
            // фильтрация
            if (Filtration.SelectedIndex > 0) query = query.Where(p => p.Provider.Any(pr => pr.title == filter));
            
            var data = query.ToList();
            foreach (var item in data)
            {
                var pr = new ProductControl(item);
                pr.DeleteProductAction += LoadData;             
                CatalogList.Items.Add(pr);
            }
        }

        /// <summary>
        /// Выход
        /// </summary>
        private void Exit(object sender, RoutedEventArgs e)
        {
            if (AuthUser.IsAuth)
            {
                AuthUser.Logout();
                new MainWindow().Show();
            }
            Close();
        }

        /// <summary>
        /// Смена фильтров
        /// </summary>
        private void SearchChanged(object sender, TextChangedEventArgs e)
        {
            try { LoadData(); }
            catch { }            
        }

        /// <summary>
        /// Смена фильтров
        /// </summary>
        private void SortOrFilterChanged(object sender, SelectionChangedEventArgs e)
        {
            try { LoadData(); }
            catch { }
        }
        
        /// <summary>
        /// Добавление товара
        /// </summary>
        private void AddProduct(object sender, RoutedEventArgs e)
        {
            new AddEditProductWindow().ShowDialog();
            LoadData();
        }

        /// <summary>
        /// открыть окно списка заказов
        /// </summary>
        private void ShowOrders(object sender, RoutedEventArgs e)
        {
            new OrderListWindow().ShowDialog();
        }
    }
}
