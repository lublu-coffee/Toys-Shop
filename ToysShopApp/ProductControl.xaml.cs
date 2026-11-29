using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ToysShopApp
{
    public partial class ProductControl : UserControl
    {
        public Product currentProduct;
        DBEntities context = DBEntities.GetContext();
        public event Action DeleteProductAction;

        public ProductControl(Product product)
        {
            InitializeComponent();
            currentProduct = product;
            LoadData();
            AuthCheck();
        }

        /// <summary>
        /// Проверка авторизации
        /// </summary>
        void AuthCheck()
        {
            if (AuthUser.Role == "Администратор")
            {
                DeleteBtn.Visibility = Visibility.Visible;
                DeleteBtn.IsEnabled = true;
            }
        }

        /// <summary>
        /// загрузка данных
        /// </summary>
        void LoadData()
        {
            var cat = currentProduct.Category.First();
            var provider = currentProduct.Provider.First();
            var producer = currentProduct.Producer.First();

            TitleAndCategory.Text = $"{cat.title} | {currentProduct.title}";
            Description.Text = $"Описание: {currentProduct.description}";
            Producer.Text = $"Производитель: {producer.title}";
            Provider.Text = $"Поставщик: {provider.title}";

            if (currentProduct.sale > 0)
            {
                if (currentProduct.sale > 17) border.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFDEAD"));
                int finalPrice = currentProduct.price - (currentProduct.price * currentProduct.sale) / 100;
                Finalprice.Text = $"{finalPrice} руб";
                Price.Text = currentProduct.price.ToString();
            }
            else Finalprice.Text = $"{currentProduct.price} руб";

            Count.Text = $"Количество на складе: {currentProduct.count}";
            Sale.Text = $"{currentProduct.sale} %";
            if (currentProduct.image != null)
                Image.Source = new BitmapImage(new Uri($"Images/{currentProduct.image}", UriKind.Relative));
            if (currentProduct.count == 0) border.BorderBrush = new SolidColorBrush(Colors.Blue);
        }

        /// <summary>
        /// Редактирование товара
        /// </summary>
        private void EditProduct(object sender, MouseButtonEventArgs e)
        {
            new AddEditProductWindow(currentProduct).ShowDialog();
            LoadData();
        }

        /// <summary>
        /// Удаление товара
        /// </summary>
        private void DeleteProduct(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(
                    $"Вы точно хотите удалить товар {currentProduct.title} ?",
                    "Удаление товара",
                    MessageBoxButton.YesNo, 
                    MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

            context.Product.Remove(currentProduct);
            context.SaveChanges();
            DeleteProductAction?.Invoke();
        }
    }
}
