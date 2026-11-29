using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace ToysShopApp
{
    public partial class AddEditProductWindow : Window
    {
        Product editProduct = null;
        DBEntities context = DBEntities.GetContext();

        public AddEditProductWindow(Product product = null)
        {
            InitializeComponent();
            editProduct = product;
            LoadData();
        }

        void LoadData()
        {
            var category = context.Category.ToList();
            var producers = context.Producer.ToList();
            var providers = context.Provider.ToList();

            Categories.ItemsSource = category;
            Categories.DisplayMemberPath = "title";
            Categories.SelectedValuePath = "id_category";

            Provideres.ItemsSource = providers;
            Provideres.DisplayMemberPath = "title";
            Provideres.SelectedValuePath = "id_provider";

            Produceres.ItemsSource = producers;
            Produceres.DisplayMemberPath = "title";
            Produceres.SelectedValuePath = "id_producer";

            if (editProduct != null)
            {
                Title = "Редактирование товара";
                Articul.Text = editProduct.articul;
                TitlePr.Text = editProduct.title;
                Description.Text = editProduct.description;
                Price.Text = editProduct.price.ToString();
                Count.Text = editProduct.count.ToString();
                Sale.Text = editProduct.sale.ToString();
                if (editProduct.image != null)
                    Image.Source = new BitmapImage(new Uri($"Images/{editProduct.image}", UriKind.Relative));

                Categories.SelectedValue = editProduct.Category.First().id_category;
                Provideres.SelectedValue = editProduct.Provider.First().id_provider;
                Produceres.SelectedValue = editProduct.Producer.First().id_producer;
            }
            else
            {
                Categories.SelectedIndex = 0;
                Provideres.SelectedIndex = 0;
                Produceres.SelectedIndex = 0;
            }
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            decimal price;
            int count;
            int sale;

            // проверка
            if (string.IsNullOrEmpty(TitlePr.Text))
            {
                MessageBox.Show(
                    "Название не может быть пустым",
                    "Ошибка сохранения",
                    MessageBoxButton.OK, MessageBoxImage.Error
                );
                return;
            }
            else if (!decimal.TryParse(Price.Text, out price) || price < 0)
            {
                MessageBox.Show(
                    "Цена товара должна быть числом и не может быть отрицательной",
                    "Ошибка сохранения",
                    MessageBoxButton.OK, MessageBoxImage.Error
                );
                return;
            }
            else if (!int.TryParse(Count.Text, out count) || count < 0)
            {
                MessageBox.Show(
                    "Количество товара должно быть числом и не может быть отрицательным",
                    "Ошибка сохранения",
                    MessageBoxButton.OK, MessageBoxImage.Error
                );
                return;
            }
            else if (!int.TryParse(Sale.Text, out sale) || sale < 0)
            {
                MessageBox.Show(
                    "Скидка на товар должна быть числом и не может быть отрицательной",
                    "Ошибка сохранения",
                    MessageBoxButton.OK, MessageBoxImage.Error
                );
                return;
            }

            var selectedCategory = context.Category.Where(c => c.id_category == (int)Categories.SelectedValue).First();
            var selectedProvider = context.Provider.Where(c => c.id_provider == (int)Provideres.SelectedValue).First();
            var selectedProducer = context.Producer.Where(c => c.id_producer == (int)Produceres.SelectedValue).First();

            if (editProduct != null)
            {
                editProduct.title = TitlePr.Text;
                editProduct.description = Description.Text;
                editProduct.price = (int)price;
                editProduct.sale = sale;
                editProduct.count = count;

                editProduct.Category.Clear();
                editProduct.Category.Add(selectedCategory);

                editProduct.Provider.Clear();
                editProduct.Provider.Add(selectedProvider);

                editProduct.Producer.Clear();
                editProduct.Producer.Add(selectedProducer);
            }
            else
            {
                string articul = Guid.NewGuid().ToString("N").Substring(0, 5).ToUpper();
                Product newProduct = new Product()
                {
                    articul = articul,
                    title = TitlePr.Text,
                    description = Description.Text,
                    price = (int)price,
                    sale = sale,
                    count = count,

                };
                context.Product.Add(newProduct);
                context.SaveChanges();
                newProduct.Category.Add(selectedCategory);
                newProduct.Provider.Add(selectedProvider);
                newProduct.Producer.Add(selectedProducer);
            }
            context.SaveChanges();
            MessageBox.Show(
                    "Изменения сохранены успешно !",
                     "Изменения сохранены",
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
