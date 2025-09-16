using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using gallery.Models;

namespace gallery
{
    /// <summary>
    /// Логика взаимодействия для RegistrationWindow.xaml
    /// </summary>
    public partial class RegistrationWindow : Window
    {

        private GalleryDirectoryContext db = new GalleryDirectoryContext();

        public RegistrationWindow()
        {
            InitializeComponent();
        }

        private bool validationEmail(string emailAddress)
        {
            string emailPattern = @"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$";
            if(!Regex.IsMatch(emailAddress, emailPattern))
            {
                mailAddressField.BorderBrush = new SolidColorBrush(Colors.Red);
                mailAddressField.Clear();
                ErrorEmailBox.Text = "Введен не правильный адрес электронной почты";
                return false;
            }
            return true;
        }
        private void mailAddressField_GotFocus(object sender, RoutedEventArgs e)
        {
            mailAddressField.BorderBrush = new SolidColorBrush(Colors.Gray);
            ErrorPasswordBox.Text = null;
        }
        private bool validationPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                passwordTextBoxField.BorderBrush = new SolidColorBrush(Colors.Red);
                PasswordBoxField.BorderBrush = new SolidColorBrush(Colors.Red);

                ErrorPasswordBox.Text = "Поле с паролем не заполнено";

                return false;
            }

            int lenghtPasswordBox = password.Length;
            

            if(lenghtPasswordBox >= 1 && lenghtPasswordBox < 6)
            {
                passwordTextBoxField.BorderBrush = new SolidColorBrush(Colors.Red);
                PasswordBoxField.BorderBrush = new SolidColorBrush(Colors.Red);

                ErrorPasswordBox.Text = "Пароль должен быть больше 6 символов";
                return false;
            }

            var hasNumber = new Regex(@"[0-9]+");
            var hasUpperChar = new Regex(@"[A-Z]+");
            var hasLowerChar = new Regex(@"[a-z]+");
            var hasSymbols = new Regex(@"[!@#$%^&*()_+=\[{\]};:<>|./?-]");

            if (!hasLowerChar.IsMatch(password))
            {
                passwordTextBoxField.BorderBrush = new SolidColorBrush(Colors.Red);
                PasswordBoxField.BorderBrush = new SolidColorBrush(Colors.Red);

                ErrorPasswordBox.Text = "Пароль должен содержать хотя бы одну строчную букву";
                return false;
            }
            else if (!hasUpperChar.IsMatch(password))
            {
                passwordTextBoxField.BorderBrush = new SolidColorBrush(Colors.Red);
                PasswordBoxField.BorderBrush = new SolidColorBrush(Colors.Red);

                ErrorPasswordBox.Text = "Пароль должен содержать хотя бы одну заглавную букву";
                return false;
            }
          
            else if (!hasNumber.IsMatch(password))
            {
                passwordTextBoxField.BorderBrush = new SolidColorBrush(Colors.Red);
                PasswordBoxField.BorderBrush = new SolidColorBrush(Colors.Red);

                ErrorPasswordBox.Text = "Пароль должен содержать хотя бы одно числовое значение";
                return false;
            }

            else if (!hasSymbols.IsMatch(password))
            {
                passwordTextBoxField.BorderBrush = new SolidColorBrush(Colors.Red);
                PasswordBoxField.BorderBrush = new SolidColorBrush(Colors.Red);

                ErrorPasswordBox.Text = "Пароль должен содержать хотя бы один спец. символ";
                return false;
            }

            return true;

        }
        private void PasswordField_GotFocus(object sender, RoutedEventArgs e)
        {
            passwordTextBoxField.BorderBrush = new SolidColorBrush(Colors.Gray);
            PasswordBoxField.BorderBrush = new SolidColorBrush(Colors.Gray);

            ErrorPasswordBox.Text = null;
        }
        private void registation()
        {
            string emailAddress = mailAddressField.Text;
            bool isCorrectEmail = validationEmail(emailAddress);

            bool Login = db.UserAccs.Any(x => x.Login == loginField.Text);
            if (Login)
            {
                ErrorLoginBox.Text = "Пользователь с таким логином уже существует";
                loginField.BorderBrush = new SolidColorBrush(Colors.Red);
                loginField.Clear();

                return;
            }

            string password;
            if (passwordTextBoxField.Visibility == Visibility.Visible)
            {
                password = passwordTextBoxField.Text;
            }
            else
            {
                password = PasswordBoxField.Password;
            }

            bool isPasswordValid = validationPassword(password);
            if (!isPasswordValid || !isCorrectEmail)
            {
                return;
            }

            string repeatPassword = PasswordBoxField2.Password;
            if (repeatPassword != password)
            {
                ErrorRepeatPasswordBox.Text = "Пароли не совпадают";
                passwordTextField2.BorderBrush = new SolidColorBrush(Colors.Red);
                PasswordBoxField2.BorderBrush = new SolidColorBrush(Colors.Red);

                passwordTextField2.Clear();
                PasswordBoxField2.Clear();

                return;
            }
            Hashing hash = new Hashing();

            string hashPassword = hash.Hash(password);
            
            UserAcc userAcc = new UserAcc
            {
                Login = loginField.Text,
                Password = hashPassword,
                Email = emailAddress,
                RoleUser = false
            };
            db.UserAccs.Add(userAcc);
            Session.IsAdmin = false;
            db.SaveChanges();

            MessageBox.Show("Вы зарегистрировались!");

            AuthWindow authWindow = new AuthWindow();
            authWindow.Show(); 
            this.Close();

        }
        private void Registration_btn_Click(object sender, RoutedEventArgs e)
        {
            registation();
        }

        private void showPassword_Checked(object sender, RoutedEventArgs e)
        {
            passwordTextBoxField.Text = PasswordBoxField.Password; // скопируем в TextBox из PasswordBox
            passwordTextBoxField.Visibility = Visibility.Visible; // TextBox - отобразить
            PasswordBoxField.Visibility = Visibility.Collapsed; // PasswordBox - скрыть
        }

        private void showPassword_Unchecked(object sender, RoutedEventArgs e)
        {
            PasswordBoxField.Password = passwordTextBoxField.Text; 
            passwordTextBoxField.Visibility = Visibility.Collapsed; 
            PasswordBoxField.Visibility = Visibility.Visible;
        }

        private void showPassword1_Unchecked(object sender, RoutedEventArgs e)
        {
            PasswordBoxField2.Password = passwordTextField2.Text; 
            passwordTextField2.Visibility = Visibility.Collapsed; 
            PasswordBoxField2.Visibility = Visibility.Visible; 
        }

        private void showPassword1_Checked(object sender, RoutedEventArgs e)
        {
            passwordTextField2.Text = PasswordBoxField2.Password; 
            passwordTextField2.Visibility = Visibility.Visible;
            PasswordBoxField2.Visibility = Visibility.Collapsed; 
        }

        private void btn_toMainWin_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();
            this.Close();
        }
    }
}
