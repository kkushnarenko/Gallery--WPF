using gallery.Models;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using System.Windows.Controls;



namespace gallery
{
    /// <summary>
    /// Логика взаимодействия для galleryInfoWindow.xaml
    /// </summary>
    public partial class galleryInfoWindow : Window
    {
        private int idGallery;
        GalleryDirectoryContext db = new GalleryDirectoryContext();
        public galleryInfoWindow(int id)
        {
            InitializeComponent();
            idGallery = id;

            showPictureAndGalleryInfo();
         
        }

      
        private void showPictureAndGalleryInfo()
        {
            var pictureInfo = db.Galleries.Include(d => d.StorageOfPaintings)
               .ThenInclude(p => p.Picture).FirstOrDefault(e => e.Id == idGallery);

            GalleryInfo.Content = pictureInfo;
        }
        private void Back_btn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();

            this.Close();
        }

        private void Change_btn_Click(object sender, RoutedEventArgs e)
        {
            ChangeGalleryInfoWindow window = new ChangeGalleryInfoWindow(idGallery);
            window.Show();

            this.Close();
        }

        private void delete_gallery_click(object sender, RoutedEventArgs e)
        {
            var gallery = db.Galleries.Include(d => d.StorageOfPaintings).FirstOrDefault(e => e.Id == idGallery);
           
            db.StorageOfPaintings.RemoveRange(gallery.StorageOfPaintings);
            db.Galleries.Remove(gallery);

            db.SaveChanges();

            MainWindow window = new MainWindow();
            window.Show();
            this.Close();
        }

        private void Add_pic_btn_Click(object sender, RoutedEventArgs e)
        {
            AddPicToGalleryWindow addPicToGalleryWindow = new AddPicToGalleryWindow(idGallery);
            addPicToGalleryWindow.Show();

            this.Close();
        }

        private void Delete_picture_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            int pictureId = (int)button.Tag;

            var delete_pic = db.StorageOfPaintings.FirstOrDefault(e => e.PictureId == pictureId);
            db.StorageOfPaintings.Remove(delete_pic);
            db.SaveChanges();

            galleryInfoWindow window = new galleryInfoWindow(idGallery);
            window.Show();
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
