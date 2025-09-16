using gallery.Models;
using System.Windows;
using System.Windows.Media;


namespace gallery
{
    /// <summary>
    /// Логика взаимодействия для AddExhibitionWindow.xaml
    /// </summary>
    public partial class AddExhibitionWindow : Window
    {
        GalleryDirectoryContext db = new GalleryDirectoryContext();
        public AddExhibitionWindow()
        {
            InitializeComponent();
        }

        private void Back_btn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();

            this.Close();
        }
    
        private void addExhibitions()
        {
            string format = "MM-dd-yyyy";
            bool isStartValid = DateOnly.TryParseExact(DateStart.Text, format, null, System.Globalization.DateTimeStyles.None, out DateOnly dateStart);
            bool isFinishValid = DateOnly.TryParseExact(DateFinish.Text, format, null, System.Globalization.DateTimeStyles.None, out DateOnly dateFinish);

            if (!isStartValid)
            {
                DateStart.BorderBrush = new SolidColorBrush(Colors.Red);
                errorDateStartFormat.Text = "Введите дату в формате ММ-DD-YYYY";
                return;
            }

            if (!isFinishValid)
            {
                DateFinish.BorderBrush = new SolidColorBrush(Colors.Red);
                errorDateFinsihFormat.Text = "Введите дату в формате ММ-DD-YYYY";
                return;
            }
            Exhibition exhibition = new Exhibition
            {
                Name = nameExhibition.Text,
                Address = addressExhibition.Text,
                DateStart = dateStart,
                DateFinish = dateFinish
            };
            db.Add(exhibition);
            db.SaveChanges();

            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();

            this.Close();
        }

        private void addDone_btn_Click(object sender, RoutedEventArgs e)
        {
            addExhibitions();
        }

        private bool isDateStartFirstFocus = true;
        private bool isDateFinishFirstFocus = true;
        private void DateStart_GotFocus(object sender, RoutedEventArgs e)
        {
            if (isDateStartFirstFocus)
            {
                DateStart.Clear();
                DateStart.Foreground = new SolidColorBrush(Colors.Black);
                isDateStartFirstFocus = false;
            }
        }

        private void DateFinish_GotFocus(object sender, RoutedEventArgs e)
        {
            if (isDateFinishFirstFocus)
            {
                DateFinish.Clear();
                DateFinish.Foreground = new SolidColorBrush(Colors.Black);
                isDateFinishFirstFocus = false;
            }
        }
    }
}
