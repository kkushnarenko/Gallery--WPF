using gallery.Models;
using System.Windows;
using System.Windows.Controls;


namespace gallery
{
    /// <summary>
    /// Логика взаимодействия для AddPicToGalleryWindow.xaml
    /// </summary>
    public partial class AddPicToGalleryWindow : Window
    {
        private int idGallery;
        GalleryDirectoryContext db = new GalleryDirectoryContext();

        public AddPicToGalleryWindow(int id)
        {
            InitializeComponent();

            idGallery = id;

            showPicture();
        }
        private void showPicture()
        {
            var picture = db.Pictures.ToList();
            PictureInfo.ItemsSource = picture;
        }
        private void Back_btn_Click(object sender, RoutedEventArgs e)
        {
            galleryInfoWindow galleryInfoWindow = new galleryInfoWindow(idGallery);
            galleryInfoWindow.Show();

            this.Close();
        }
        private void addPic_btn_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            int pictureId = (int)button.Tag;

            bool exists = db.StorageOfPaintings.Any(expo => expo.GalleryId == idGallery && expo.PictureId == pictureId);
            if (exists)
            {
                MessageBox.Show("Картина уже добавлена");
                return;
            }
            var storageOfPaintings = new StorageOfPainting
            {
                PictureId = pictureId,
                GalleryId = idGallery
            };
            db.StorageOfPaintings.Add(storageOfPaintings);

            MessageBox.Show("Картина добавлена");
        }
        private void addDone_btn_Click(object sender, RoutedEventArgs e)
        {
            db.SaveChanges();

            galleryInfoWindow galleryInfoWindow = new galleryInfoWindow(idGallery);
            galleryInfoWindow.Show();

            this.Close();
        }
    }
}
