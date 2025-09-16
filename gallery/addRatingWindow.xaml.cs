using gallery.Models;
using System.Windows;


namespace gallery
{
    /// <summary>
    /// Логика взаимодействия для addRatingWindow.xaml
    /// </summary>
    public partial class addRatingWindow : Window
    {
        GalleryDirectoryContext db = new GalleryDirectoryContext();
        public int pictureId;
        public addRatingWindow(int id)
        {
            InitializeComponent();
            pictureId = id;
        }
        public void RatingNum(int rating)
        {
            var existingRating = db.Ratingpictures
                .FirstOrDefault(r => r.IdPicture == pictureId && r.IdUser == Session.idUser);

            if (existingRating != null)
            {
                existingRating.Rating = rating;
            }
            else
            {
                var newRating = new Ratingpicture
                {
                    IdPicture = pictureId,
                    Rating = rating,
                    IdUser = Session.idUser
                };
                db.Ratingpictures .Add(newRating);
            }
            db.SaveChanges();
        }
        private void btn_1Rating_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Оценка поставлена");
            RatingNum(1);
        }

        private void btn_2Rating_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Оценка поставлена");
            RatingNum(2);
        }

        private void btn_3Rating_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Оценка поставлена");
            RatingNum(3);
        }

        private void btn_4Rating_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Оценка поставлена");
            RatingNum(4);
        }

        private void btn_5Rating_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Оценка поставлена");
            RatingNum(5);
        }

        private void done_btn_Click(object sender, RoutedEventArgs e)
        {
            PictureInfoWindow window = new PictureInfoWindow(pictureId);
            window.Show();

            this.Close();
        }
    }
}
