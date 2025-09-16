using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using gallery.Models;

namespace gallery;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
   public GalleryDirectoryContext _context = new GalleryDirectoryContext();

    public MainWindow()
    {
        InitializeComponent();

        try
        {
            _context.Database.EnsureCreated();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}");
        }

        using (var db = new GalleryDirectoryContext())
        {
            var user = db.UserAccs.FirstOrDefault(u => u.Id == Session.idUser);
            if (user != null)
            {
                Session.IsAdmin = user.RoleUser == true;
            }
        }

        UpdateAuthUI();
        accessRights();
        
        outputPictureInfo();

    }
    public void accessRights()
    {
        add_btn.Visibility = Visibility.Collapsed;
        addExhibition_btn.Visibility = Visibility.Collapsed;
        addGallery_btn.Visibility = Visibility.Collapsed;

        if (Session.IsAdmin == true)
        {
            add_btn.Visibility = Visibility.Visible;
            addExhibition_btn.Visibility = Visibility.Visible;
            addGallery_btn.Visibility = Visibility.Visible;
        }
    }

    public void UpdateAuthUI()
    {
        if (Session.IsAuthenticated)
        {
            btn_registration.Visibility = Visibility.Collapsed;
            auth_btn.Visibility = Visibility.Collapsed;

            userLoginTextBlock.Text = Session.UserLogin;
            userLoginTextBlock.Visibility = Visibility.Visible;
        }
        else
        {
            btn_registration.Visibility = Visibility.Visible;
            auth_btn.Visibility = Visibility.Visible;
            userLoginTextBlock.Visibility = Visibility.Collapsed;
        }
    }

    public void outputPictureInfo()
    {
        var picture = _context.Pictures.ToList();
        PictureInfo.ItemsSource = picture;

    }
    private void Button_Click(object sender, RoutedEventArgs e)
    {
        addWindow addWin = new addWindow();
        addWin.Show();

        this.Close();
    }
    private void picInfo_btn_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        int id = (int)button.Tag;

        PictureInfoWindow window = new PictureInfoWindow(id);
        window.Show();

        this.Close();

    }

    private async void Search_Click(object sender, RoutedEventArgs e)
    {
        string nameSearch = SearchField.Text;

        var picture = await _context.Pictures.Where(p => p.Name.Contains(nameSearch)).ToListAsync();
        PictureInfo.ItemsSource = picture;

        var exhibition = await _context.Exhibitions.Where(p => p.Name.Contains(nameSearch)).ToListAsync();
        ExhibitionInfo.ItemsSource = exhibition;

        var gallery = await _context.Galleries.Where(p => p.Name.Contains(nameSearch)).ToListAsync();
        GalleryInfo.ItemsSource = gallery;
    }

    private void SearchField_GotFocus(object sender, RoutedEventArgs e)
    {
        var textSearch = sender as TextBox;
        if (textSearch != null && textSearch.Text == "Поиск")
        {
            textSearch.Text = null;
        }
    }

    private void auth_btn_Click(object sender, RoutedEventArgs e)
    {
        
        AuthWindow authWindow = new AuthWindow();
        authWindow.Show();
        this.Close();
    }

    private void btn_registration_Click(object sender, RoutedEventArgs e)
    {
        RegistrationWindow registrationWindow = new RegistrationWindow();
        registrationWindow.Show();
        this.Close();
    }

    private void userLoginTextBlock_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        UserProfile userProfile = new UserProfile();
        userProfile.Show();

        this.Close();

    }
    private void exhibition_output()
    {
        var exhibition = _context.Exhibitions.ToList();
        ExhibitionInfo.ItemsSource = exhibition;
    }

    private bool isExhibition = false;
    private void Exhibition_btn_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        var galleryButton = Gallery_btn;

        if (!isExhibition)
        {
            SetVisibilityForMode("Exhibition");

            button.Content = "Картины";
            galleryButton.Content = "Галерея";

            exhibition_output();
            isExhibition = true;
        }
        else
        {
            SetVisibilityForMode("Picture");

            button.Content = "Выставки";
            galleryButton.Content = "Галерея";

            outputPictureInfo();
            isExhibition = false;
        }
        UpdateAddButtonsVisibility();
    }

    private void gallery_output()
    {
        var gallery = _context.Galleries.ToList();
        GalleryInfo.ItemsSource = gallery;
    }

    private void SetVisibilityForMode(string mode)
    {
        Scroll.Visibility = Visibility.Collapsed;
        ScrollExhibition.Visibility = Visibility.Collapsed;
        ScrollGallery.Visibility = Visibility.Collapsed;

        switch (mode)
        {
            case "Exhibition":
                ScrollExhibition.Visibility = Visibility.Visible;
                break;
            case "Gallery":
                ScrollGallery.Visibility = Visibility.Visible;
                break;
            case "Picture":
                Scroll.Visibility = Visibility.Visible;
                break;
        }
    }


    private bool isGallery = false;
    private void Gallery_btn_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        var exhibitionButton = Exhibition_btn;

        if (!isGallery)
        {
            SetVisibilityForMode("Gallery");

            button.Content = "Картины";
            exhibitionButton.Content = "Выставки";

            gallery_output();
            isGallery = true;
        }
        else
        {
            SetVisibilityForMode("Picture");

            button.Content = "Галерея";
            exhibitionButton.Content = "Выставки";

            outputPictureInfo();
            isGallery = false;
        }
        UpdateAddButtonsVisibility();
    }

    
    private void UpdateAddButtonsVisibility()
    {
        if(Session.IsAdmin)
        {
            if (isExhibition)
            {
                addExhibition_btn.Visibility = Visibility.Visible;
                addGallery_btn.Visibility = Visibility.Collapsed;
                add_btn.Visibility = Visibility.Collapsed;
            }
            else if (isGallery)
            {
                addGallery_btn.Visibility = Visibility.Visible;
                addExhibition_btn.Visibility = Visibility.Collapsed;
                add_btn.Visibility = Visibility.Collapsed;
            }
            else
            {
                add_btn.Visibility = Visibility.Visible;
                addExhibition_btn.Visibility = Visibility.Collapsed;
                addGallery_btn.Visibility = Visibility.Collapsed;
            }
        }
    }

    private void galleryInfoBtn_click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        int idGallery = (int)button.Tag;

        galleryInfoWindow galleryInfoWindow = new galleryInfoWindow(idGallery);
        galleryInfoWindow.Show();

        this.Close();

    }


    private void addExhibition_btn_Click(object sender, RoutedEventArgs e)
    {  
        AddExhibitionWindow window = new AddExhibitionWindow();
        window.Show();

        this.Close();
    }

    private void addGallery_btn_Click(object sender, RoutedEventArgs e)
    {
        AddGalleryWindow window = new AddGalleryWindow();
        window.Show();

        this.Close();
    }

    private void exhibitionInfo_btn_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        int idExhibition = (int)button.Tag;

        ExhibitionInfoWindow window = new ExhibitionInfoWindow(idExhibition);
        window.Show();
        this.Close();
    }
}
