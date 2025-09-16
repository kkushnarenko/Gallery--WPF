
using System.Windows;
using System.Windows.Input;
using gallery.Models;


namespace gallery
{
    /// <summary>
    /// Логика взаимодействия для ImageWindow.xaml
    /// </summary>
    public partial class ImageWindow : Window
    {
        private int pictureID;

        private bool isZoom = false;
        public ImageWindow(int id)
        {
            InitializeComponent();

            pictureID = id;
            showImage();
        }

        public void showImage()
        {
            using GalleryDirectoryContext context = new GalleryDirectoryContext();

            var idImage = context.Pictures.Find(pictureID);
            ImageBox.DataContext = idImage;
        }

        private void ImageBox_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!isZoom)
            {
                ImageScale.ScaleX = 2;
                ImageScale.ScaleY = 2;
                isZoom = true;
            }
            else
            {
                ImageScale.ScaleX = 1;
                ImageScale.ScaleY = 1;
                isZoom = false;
            }
           
        }
    }
}
