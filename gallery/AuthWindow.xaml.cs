using System.Windows;
using System.Windows.Media;
using gallery.Models;


namespace gallery
{
    /// <summary>
    /// Логика взаимодействия для AuthWindow.xaml
    /// </summary>
    public partial class AuthWindow : Window
    {
        public AuthWindow()
        {
            InitializeComponent();
        }

        private void auth(string login, string password)
        {
            using GalleryDirectoryContext context = new GalleryDirectoryContext();

            Hashing hash = new Hashing();
            string hashPassword = hash.Hash(password);

            var user = context.UserAccs.FirstOrDefault(x => x.Login == login && x.Password == hashPassword);
            if (user == null)
            {
                ErrorAuthBlock.Text = "Не верный логин или пароль";
            }
            else
            {
                Session.IsAuthenticated = true;
                Session.UserLogin = login;
                Session.idUser = user.Id;

                MainWindow window = new MainWindow();
                window.Show();
                this.Close();
            }
        }

        private void auth_btn_Click(object sender, RoutedEventArgs e)
        {
            string password;
            string login = loginField.Text;

            if (passwordTextField.Visibility == Visibility.Visible)
            {
                password = passwordTextField.Text;
            }
            else
            {
                password = PasswordBoxField.Password;
            }

            if (string.IsNullOrEmpty(login) && string.IsNullOrEmpty(password))
            {
                ErrorAuthBlock.Text = "Поля логин и пароль пустые";
                return;
            }

            auth(login, password);

        }

        private void showPassword_Checked(object sender, RoutedEventArgs e)
        {
            passwordTextField.Text = PasswordBoxField.Password; // скопируем в TextBox из PasswordBox
            passwordTextField.Visibility = Visibility.Visible; // TextBox - отобразить
            PasswordBoxField.Visibility = Visibility.Collapsed; // PasswordBox - скрыть
        }

        private void showPassword_Unchecked(object sender, RoutedEventArgs e)
        {
            PasswordBoxField.Password = passwordTextField.Text;
            passwordTextField.Visibility = Visibility.Collapsed;
            PasswordBoxField.Visibility = Visibility.Visible;
        }

        private void PasswordField_GotFocus(object sender, RoutedEventArgs e)
        {
            passwordTextField.BorderBrush = new SolidColorBrush(Colors.Gray);
            PasswordBoxField.BorderBrush = new SolidColorBrush(Colors.Gray);
        }

        private void btn_toMainWin_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();
            this.Close();
        }
    }
}
