using gallery.Models;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;


namespace gallery
{
    /// <summary>
    /// Логика взаимодействия для ChangeGalleryInfoWindow.xaml
    /// </summary>
    public partial class ChangeGalleryInfoWindow : Window
    {
        GalleryDirectoryContext db = new GalleryDirectoryContext();
        private int idGallery;
        public ChangeGalleryInfoWindow(int id)
        {
            InitializeComponent();
            idGallery = id;
        }
        private void Back_btn_Click(object sender, RoutedEventArgs e)
        {
            galleryInfoWindow galleryInfoWindow = new galleryInfoWindow(idGallery);
            galleryInfoWindow.Show();

            this.Close();
        }
        private const string NumberPlaceholder = "+79999999999";
        private void addDone_btn_Click(object sender, RoutedEventArgs e)
        {
            var existingGallery = db.Galleries.Find(idGallery);

            if (!string.IsNullOrWhiteSpace(nameGallery.Text))
            {
                existingGallery.Name = nameGallery.Text;
            }

            if (!string.IsNullOrWhiteSpace(addressGalery.Text))
            {
                existingGallery.Address = addressGalery.Text;
            }

            var patternEmail = @"^[\w\.-]+@([\w-]+\.)+[a-zA-Z]{2,7}$";
            var patternPhoneNumber = @"^\+7\d{10}$";

            if (!string.IsNullOrWhiteSpace(phoneNumber.Text) && phoneNumber.Text != NumberPlaceholder)
            {
                if (!Regex.IsMatch(phoneNumber.Text, patternPhoneNumber))
                {
                    phoneNumber.BorderBrush = new SolidColorBrush(Colors.Red);
                    errorNumberPhone.Text = "Номер телефона введен неверно";
                    return;
                }

                existingGallery.PhoneNumber = phoneNumber.Text;
            }

            if (!string.IsNullOrWhiteSpace(email.Text))
            {
                if (!Regex.IsMatch(email.Text, patternEmail))
                {
                    email.BorderBrush = new SolidColorBrush(Colors.Red);
                    errorEmail.Text = "Введен неверный формат электронной почты";
                    return;
                }
                existingGallery.Email = email.Text;
            }
            db.SaveChanges();

            galleryInfoWindow galleryInfoWindow = new galleryInfoWindow(idGallery);
            galleryInfoWindow.Show();

            this.Close();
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
