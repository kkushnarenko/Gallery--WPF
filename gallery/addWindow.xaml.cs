using Microsoft.Win32;
using System.IO;
using System.Windows;
using gallery.Models;


namespace gallery
{
    /// <summary>
    /// Логика взаимодействия для addWindow.xaml
    /// </summary>
    public partial class addWindow : Window
    {
        public addWindow()
        {
            InitializeComponent();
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

        private void addDone_btn_Click(object sender, RoutedEventArgs e)
        {
            using GalleryDirectoryContext db = new GalleryDirectoryContext();
            Picture newPic = new Picture
            {
                Name = namePic.Text,
                Author = authorPic.Text,
                Description = descriptionPic.Text,
                FilePath = filepath_label1.Text
            };

            db.Pictures.Add(newPic);
            db.SaveChanges();
            MessageBox.Show("Данные успешно добавлены!");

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
    }
}
