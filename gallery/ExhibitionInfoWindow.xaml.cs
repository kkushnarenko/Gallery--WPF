using gallery.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;


namespace gallery
{
    /// <summary>
    /// Логика взаимодействия для ExhibitionInfoWindow.xaml
    /// </summary>
    public partial class ExhibitionInfoWindow : Window
    {
        GalleryDirectoryContext db = new GalleryDirectoryContext();

        private int idExhibition;
        public ExhibitionInfoWindow(int id)
        {
            InitializeComponent();
            idExhibition = id;

            showPictureAndExhibition();
         
        }

  
        public void showPictureAndExhibition()
        {
            var pictureInfo = db.Exhibitions.Include(d => d.Expositions)
                .ThenInclude(p => p.Pictures).FirstOrDefault(e => e.Id == idExhibition);

            ExhibitionInfo.Content = pictureInfo;
        }
        private void Change_btn_Click(object sender, RoutedEventArgs e)
        {
            ChangeExhibitionInfoWindow window = new ChangeExhibitionInfoWindow(idExhibition);
            window.Show();

            this.Close();
        }

        private void Back_btn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();

            this.Close();
        }

        private void Add_pic_btn_Click(object sender, RoutedEventArgs e)
        {
            AddPicToExpositionWindow window = new AddPicToExpositionWindow(idExhibition);
            window.Show();

            this.Close();
        }

        private void Delete_picture_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            int pictureId = (int)button.Tag;

            var delete_pic = db.Expositions.FirstOrDefault(e => e.PictureId == pictureId);
            db.Expositions.Remove(delete_pic);
            db.SaveChanges();

            ExhibitionInfoWindow window = new ExhibitionInfoWindow(idExhibition);
            window.Show();
            this.Close();
        }

        private void delete_exhibition_click(object sender, RoutedEventArgs e)
        {
            var exhibition = db.Exhibitions.Include(d => d.Expositions).FirstOrDefault(e=> e.Id == idExhibition);

            db.Expositions.RemoveRange(exhibition.Expositions);
            db.Exhibitions.Remove(exhibition);

            db.SaveChanges();

            MainWindow window = new MainWindow();
            window.Show();
            this.Close();

        }

        private void TextBlock_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var textBlock = sender as TextBlock;
            int pictureId = (int)textBlock.Tag;

            PictureInfoWindow pictureInfoWindow = new PictureInfoWindow(pictureId);
            pictureInfoWindow.Show();

            this.Close();
        }
    }
}
