using System.ComponentModel;

namespace gallery
{
    class Session
    {
        public static bool IsAdmin { get; set; }
        public static bool IsAuthenticated { get; set; } = false;
        public static string UserLogin { get; set; } = "";
        public static int idUser { get ; set; }

        public static bool isRated {  get; set; }
        public static bool isFavorite { get; set; }

        public static event PropertyChangedEventHandler staticPropertyChanged;

        public static bool isAdmin
        {
            get => IsAdmin;
            set
            {
                if (IsAdmin != value)
                {
                    IsAdmin = value;
                    onStaticPropertyChanged(nameof(IsAdmin));
                }
            }
        }
        public static bool isAuthenticated
        {
            get => IsAuthenticated;
            set
            {
                if (IsAuthenticated != value)
                {
                    IsAuthenticated = value;
                    onStaticPropertyChanged(nameof(IsAuthenticated));
                }
            }
        }
        public static string userLogin
        {
            get => UserLogin;
            set
            {
                if (UserLogin != value)
                {
                    UserLogin = value;
                    onStaticPropertyChanged(nameof(UserLogin));
                }
            }
        }

        public static int IdUser
        {
            get => idUser;
            set
            {
                if (idUser != value)
                {
                    idUser = value;
                    onStaticPropertyChanged(nameof(idUser));
                }
            }
        }
        private static void onStaticPropertyChanged(string propertyName)
        {
            staticPropertyChanged?.Invoke(null, new PropertyChangedEventArgs(propertyName));
        }
    }
}
