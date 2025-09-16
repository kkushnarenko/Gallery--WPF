
using gallery.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;


namespace gallery
{
    /// <summary>
    /// Логика взаимодействия для UserProfile.xaml
    /// </summary>
    public partial class UserProfile : Window
    {
        GalleryDirectoryContext db = new GalleryDirectoryContext();

        public UserProfile()
        {
            InitializeComponent();
            user();
            outputFavoritsPic();
        }

        public void user()
        {
            Login_text.Text = Session.UserLogin;

        }

        public void outputFavoritsPic()
        {
            var favoritePictures = db.Favorites
            .Include(f => f.Pictures)
            .Where(f => f.UserId == Session.idUser)
            .Select(f => f.Pictures) 
            .ToList();

            Favorit.ItemsSource = favoritePictures;
        }

        private void logout_btn_Click(object sender, RoutedEventArgs e)
        {
            Session.UserLogin = null;
            Session.IsAuthenticated = false;
            Session.idUser = 0;
            Session.IsAdmin = false;

            
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();

            this.Close();

        }

        private void back_btn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();

            this.Close();
        }

        private void TextBlock_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var textBlock = sender as TextBlock;
            int pictureId = (int)textBlock.Tag;

            PictureInfoWindow pictureInfoWindow = new PictureInfoWindow(pictureId);
            pictureInfoWindow.Show();

            this.Close();

        }
    }
}
