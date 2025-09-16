
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using gallery.Models;
using Microsoft.EntityFrameworkCore;


namespace gallery
{
    /// <summary>
    /// Логика взаимодействия для PictureInfoWindow.xaml
    /// </summary>
    public partial class PictureInfoWindow : Window
    {
        private GalleryDirectoryContext db = new GalleryDirectoryContext();

        private int pictureId;
        public PictureInfoWindow(int id)
        {
            InitializeComponent();

            pictureId = id;

            showPictureInfo();
            PictureInfo.Loaded += PictureInfo_Loaded;
        }

        private Button FindButtonInContentControl(string buttonName)
        {
            ContentPresenter contentPresenter = FindVisualChild<ContentPresenter>(PictureInfo);
            if (contentPresenter != null)
            {
                return contentPresenter.ContentTemplate.FindName(buttonName, contentPresenter) as Button;
            }
            return null;
        }

        private static T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T tChild)
                    return tChild;

                var result = FindVisualChild<T>(child);
                if (result != null)
                    return result;
            }
            return null;
        }
        public void showPictureInfo()
        {
            var pictureWithRating = db.Pictures
            .Where(p => p.Id == pictureId)
            .Select(p => new PictureRatingModel
            {
                FilePath = p.FilePath,
                Name = p.Name,
                Author = p.Author,
                Description = p.Description,
                ID = p.Id,
                Rating = db.Ratingpictures
                    .Where(r => r.IdPicture == p.Id)
                    .Average(r => (double?)r.Rating) ?? 0
            })
            .FirstOrDefault();

            PictureInfo.DataContext = pictureWithRating;

        }


        private void Image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            ImageWindow imageWindow = new ImageWindow(pictureId);
            imageWindow.Show();
        }

        private void Change_btn_Click(object sender, RoutedEventArgs e)
        {
            ChangePictureInfoWindow window = new ChangePictureInfoWindow(pictureId);
            window.Show();

            this.Close();
        }

        private void Delete_btn__Click(object sender, RoutedEventArgs e)
        {
            var picture = db.Pictures
            .Include(p => p.StorageOfPaintings)
            .Include(p => p.Expositions)
            .Include(p => p.Ratingpictures)
            .Include(p => p.Favorites)
            .FirstOrDefault(p => p.Id == pictureId);

            db.Pictures.Remove(picture);
            db.SaveChanges();

            MainWindow window = new MainWindow();
            window.Show();

            this.Close();
        }
        private void Back_btn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();

            this.Close();
        }

        private bool isFavorite = false;

        private void PictureInfo_Loaded(object sender, RoutedEventArgs e)
        {
            var addRateBtn = FindButtonInContentControl("addRate_btn");
            var favoritsBtn = FindButtonInContentControl("Favorits_btn");

            if (addRateBtn != null)
            {
                if (isRate)
                {
                    addRateBtn.Content = "Убрать оценку";
                }
                else
                {
                    addRateBtn.Content = "Поставить оценку";
                }
            }

            if (favoritsBtn != null)
            {
                if (isFavorite)
                {
                    favoritsBtn.Content = "Удалить из избранного";
                }
                else
                {
                    favoritsBtn.Content = "Добавить в избранное";
                }
            }
        }
        private void Favorits_btn_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;

            var favoriteToDelete = db.Favorites
            .FirstOrDefault(f => f.UserId == Session.idUser && f.PictureId == pictureId);
            if (favoriteToDelete != null)
            {
                db.Favorites.Remove(favoriteToDelete);
                db.SaveChanges();
                Session.isFavorite = false;
            }
            else
            {
                var favorite = new Favorite
                {
                    UserId = Session.idUser,
                    PictureId = pictureId
                };
                db.Favorites.Add(favorite);
                db.SaveChanges();
                Session.isFavorite = true;
            }
            UpdateButtonsTextForFavoritBtn();
        }

        public bool isRate = false;

        private void addRate_btn_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;

            var RateToDelete = db.Ratingpictures.FirstOrDefault(f => f.IdUser == Session.idUser && f.IdPicture == pictureId);
            if (RateToDelete != null)
            {
                db.Ratingpictures.Remove(RateToDelete);
                db.SaveChanges();

                isRate = false;

                UpdateButtonsTextForRateBtn();
            }
            else
            {
                addRatingWindow window = new addRatingWindow(pictureId);
                window.Show();

                isRate = true;

                this.Close();
            }

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            isFavorite = db.Favorites.Any(f => f.UserId == Session.idUser && f.PictureId == pictureId);
            isRate = db.Ratingpictures.Any(r => r.IdUser == Session.idUser && r.IdPicture == pictureId);

        }
        private void UpdateButtonsTextForRateBtn()
        {
            var addRateBtn = FindButtonInContentControl("addRate_btn");
            if (addRateBtn != null)
            {
                if (Session.isRated)
                {
                    addRateBtn.Content = "Убрать оценку";
                }
                else
                {
                    addRateBtn.Content = "Поставить оценку";
                }
            }
        }
        private void UpdateButtonsTextForFavoritBtn()
        {
            var favoritsBtn = FindButtonInContentControl("Favorits_btn");
            if (favoritsBtn != null)
            {
                if (Session.isFavorite)
                {
                    favoritsBtn.Content = "Удалить из избранного";
                }
                else
                {
                    favoritsBtn.Content = "Добавить в избранное";
                }
            }
        }
    }
      
}
