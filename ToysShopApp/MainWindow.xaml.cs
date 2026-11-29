using System.Linq;
using System.Windows;

namespace ToysShopApp
{
    public partial class MainWindow : Window
    {
        DBEntities context = DBEntities.GetContext();
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Войти как гость
        /// </summary>
        private void EnterGuest(object sender, RoutedEventArgs e)
        {
            new CatalogWindow().ShowDialog();
        }

        /// <summary>
        /// Выход
        /// </summary>
        private void Exit(object sender, RoutedEventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Авторизация
        /// </summary>
        private void Login(object sender, RoutedEventArgs e)
        {
            var user = context.User.Where(u => u.login == UserLogin.Text && u.password == UserPassword.Text).FirstOrDefault();
            if (user == null)
            {
                MessageBox.Show("Логин или пароль не верный", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            AuthUser.Login(user.full_name, user.Role.First().title);
            new CatalogWindow().Show();
            this.Close();
        }
    }
}
