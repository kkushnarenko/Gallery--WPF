using Microsoft.Win32;
using System.IO;
using System.Windows;
using gallery.Models;


namespace gallery
{
    /// <summary>
    /// Логика взаимодействия для ChangePictureInfoWindow.xaml
    /// </summary>
    public partial class ChangePictureInfoWindow : Window
    {
        private int picId;
        private GalleryDirectoryContext db = new GalleryDirectoryContext();
        public ChangePictureInfoWindow(int id)
        {
            InitializeComponent();

            picId = id;
        }
        public string filePath { get; set; }
        private void btn_filepath_image_Click(object sender, RoutedEventArgs e)
        {
            openFileDialog();

            string destinationFolder = "C:\\Users\\Администратор\\source\\repos\\gallery\\gallery\\picture";

            filePath = copyFileInNewFolder(filePath, destinationFolder);

            filepath_label1.Text = filePath;
        }

        //реализация загрузки изображения

        public bool openFileDialog()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

            if (openFileDialog.ShowDialog() == true)
            {
                filePath = openFileDialog.FileName;
                return true;
            }
            return false;
        }
        public string copyFileInNewFolder(string oldPath, string newPath)
        {
            try
            {
                string fileName = Path.GetFileName(oldPath);
                string newFilePath = Path.Combine(newPath, fileName);

                File.Copy(oldPath, newFilePath, overwrite: true);

                return newFilePath;
            }
            catch (ArgumentNullException)
            {
                return null;
            }
       
        }

        private void chooseUpdate()
        {
            var existingPic = db.Pictures.Find(picId);

            if (!string.IsNullOrWhiteSpace(namePic.Text))
            {
                existingPic.Name = namePic.Text; 
            }

            if (!string.IsNullOrWhiteSpace(authorPic.Text))
            {
                existingPic.Author = authorPic.Text;
            }

            if (!string.IsNullOrWhiteSpace(descriptionPic.Text))
            {
                existingPic.Description = descriptionPic.Text;
            }

            if (!string.IsNullOrWhiteSpace(filepath_label1.Text))
            {
                existingPic.FilePath = filepath_label1.Text;
            }
        }

        private void addDone_btn_Click(object sender, RoutedEventArgs e)
        {
            chooseUpdate();

            db.SaveChanges();
            
            MessageBox.Show("Данные обновлены!");

            PictureInfoWindow window = new PictureInfoWindow(picId);
            window.Show();

            this.Close();

        }

        private void Back_btn_Click(object sender, RoutedEventArgs e)
        {
            PictureInfoWindow window = new PictureInfoWindow(picId);
            window.Show();

            this.Close();
        }
    }
}
