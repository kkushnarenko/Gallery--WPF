using gallery.Models;
using System.Windows;
using System.Windows.Controls;

namespace gallery
{
    /// <summary>
    /// Логика взаимодействия для AddPicToExpositionWindow.xaml
    /// </summary>
    public partial class AddPicToExpositionWindow : Window
    {
        private int idExhibition;
        private GalleryDirectoryContext db = new GalleryDirectoryContext();
        public AddPicToExpositionWindow(int id)
        {
            InitializeComponent();
            idExhibition = id;

            showPicture();
        }

        private void showPicture()
        {
            var picture = db.Pictures.ToList();
            PictureInfo.ItemsSource = picture;
        }

        private void Back_btn_Click(object sender, RoutedEventArgs e)
        {
            ExhibitionInfoWindow window = new ExhibitionInfoWindow(idExhibition);
            window.Show();

            this.Close();
        }

        private void addDone_btn_Click(object sender, RoutedEventArgs e)
        {
            db.SaveChanges();

            ExhibitionInfoWindow window = new ExhibitionInfoWindow(idExhibition);
            window.Show();
            this.Close();
        }

        private void addPic_btn_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            int pictureId = (int)button.Tag;

            bool exists = db.Expositions.Any(expo => expo.ExhibitionId == idExhibition && expo.PictureId == pictureId);
            if(exists)
            {
                MessageBox.Show("Картина уже добавлена");
                return;
            }
            var exposition = new Exposition
            {
                PictureId = pictureId,
                ExhibitionId = idExhibition
            };
            db.Expositions.Add(exposition);

            MessageBox.Show("Картина добавлена");
        }
    }
}