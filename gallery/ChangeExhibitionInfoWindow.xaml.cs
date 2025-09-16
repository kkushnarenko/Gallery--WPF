using gallery.Models;
using System.Globalization;
using System.Windows;
using System.Windows.Media;


namespace gallery
{
    /// <summary>
    /// Логика взаимодействия для ChangeExhibitionInfoWindow.xaml
    /// </summary>
    public partial class ChangeExhibitionInfoWindow : Window
    {
        GalleryDirectoryContext db = new GalleryDirectoryContext();
        private int idExhibition;
        public ChangeExhibitionInfoWindow(int id)
        {
            InitializeComponent();
            idExhibition = id;
        }

        private void Back_btn_Click(object sender, RoutedEventArgs e)
        {
            ExhibitionInfoWindow window = new ExhibitionInfoWindow(idExhibition);
            window.Show();

            this.Close();
        }

        private const string DatePlaceholder = "MM-DD-YYYY";

        private void addDone_btn_Click(object sender, RoutedEventArgs e)
        {
            var existingExhibition = db.Exhibitions.Find(idExhibition);

            if (!string.IsNullOrWhiteSpace(nameExhibition.Text))
            {
                existingExhibition.Name = nameExhibition.Text;
            }

            if (!string.IsNullOrWhiteSpace(addressExhibition.Text))
            {
                existingExhibition.Address = addressExhibition.Text;
            }

            string form = "MM-DD-YYYY";

            if (!string.IsNullOrWhiteSpace(DateStart.Text) && DateStart.Text != DatePlaceholder)
            {
                if (!DateOnly.TryParseExact(DateStart.Text, form, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly dateStart))
                {
                    DateStart.BorderBrush = new SolidColorBrush(Colors.Red);
                    errorDateStart.Text = "Введите дату в формате MM-DD-YYYY";
                    return;
                }

                existingExhibition.DateStart = dateStart;
            }

            if (!string.IsNullOrWhiteSpace(DateFinish.Text) && DateFinish.Text != DatePlaceholder)
            {
                if (!DateOnly.TryParseExact(DateFinish.Text, form, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly dateFinish))
                {
                    DateFinish.BorderBrush = new SolidColorBrush(Colors.Red);
                    errorDateFinish.Text = "Введите дату в формате MM-DD-YYYY";
                    return;
                }
                existingExhibition.DateFinish = dateFinish;
            }

            db.SaveChanges();

            ExhibitionInfoWindow window = new ExhibitionInfoWindow(idExhibition);
            window.Show();

            this.Close();
        }

        private bool isFirstFocusDateStart = true;
        private bool isFirstFocusDateFinish = true;
        private void DateStart_GotFocus(object sender, RoutedEventArgs e)
        {
            if (isFirstFocusDateStart)
            {
                DateStart.Clear();
                DateStart.Foreground = new SolidColorBrush(Colors.Black);
                isFirstFocusDateStart = false;
            }
        }

        private void DateFinish_GotFocus(object sender, RoutedEventArgs e)
        {
            if (isFirstFocusDateFinish)
            {
                DateFinish.Clear();
                DateFinish.Foreground = new SolidColorBrush(Colors.Black);
                isFirstFocusDateFinish = false;
            }
        }
    }
}
