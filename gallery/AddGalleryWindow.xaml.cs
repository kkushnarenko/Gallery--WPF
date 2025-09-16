using gallery.Models;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;

namespace gallery
{
    /// <summary>
    /// Логика взаимодействия для AddGalleryWindow.xaml
    /// </summary>
    public partial class AddGalleryWindow : Window
    {
        GalleryDirectoryContext db = new GalleryDirectoryContext();
        public AddGalleryWindow()
        {
            InitializeComponent();
        }

        private void Back_btn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();

            this.Close();
        }
        private const string NumberPlaceholder = "+79999999999";
        private bool addGallery()
        {
            var patternEmail = @"^[\w\.-]+@([\w-]+\.)+[a-zA-Z]{2,7}$";
            var patternPhoneNumber = @"^\+7\d{10}$";

            if (!Regex.IsMatch(phoneNumber.Text, patternPhoneNumber) && phoneNumber.Text != NumberPlaceholder)
            {
                phoneNumber.BorderBrush = new SolidColorBrush(Colors.Red);
                errorNumberFormat.Text = "Не верный формат номера телефона";
                return false;
            }
            if(!Regex.IsMatch(email.Text, patternEmail))
            {
                email.BorderBrush = new SolidColorBrush(Colors.Red);
                errorEmail.Text = "Не верный формат электронной почты";
                return false;
            }

            Gallery gallery = new Gallery
            {
                Name = nameGallery.Text,
                Address = addressGallery.Text,
                PhoneNumber = phoneNumber.Text,
                Email = email.Text,
            };
            db.Add(gallery);

            return true;

        }

        private void addDone_btn_Click(object sender, RoutedEventArgs e)
        {
            if (addGallery())
            {
                db.SaveChanges();

                MessageBox.Show("Данные о галереи добавлены");

                MainWindow window = new MainWindow();
                window.Show();
                this.Close();
            }
         
        }
        private bool isFirstFocus = true;
        private void phoneNumber_GotFocus(object sender, RoutedEventArgs e)
        {
            if (isFirstFocus)
            {
                phoneNumber.Clear();
                phoneNumber.Foreground = new SolidColorBrush(Colors.Black);
                isFirstFocus = false;
            }
        }
    }
}
