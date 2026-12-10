using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Shell;
using WP81Frontend.Helpers;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Threading;
using System.Windows.Threading;
using System.Diagnostics;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace WP81Frontend
{
    public partial class MainPage : PhoneApplicationPage
    {
        static Uri uri = new Uri(Strings.AddFriend, UriKind.Relative);
        ImageSource imgSource = new BitmapImage(uri);
        SoundService S = new SoundService();
        UserSettings US = new UserSettings();
        WebService W = new WebService();
        User U = new User();
        GamesClass G = new GamesClass();
        private ApplicationBarIconButton settingsButton;
        private ApplicationBarMenuItem LogOutButton;

        // Constructor
        public MainPage()
        {
            InitializeComponent();
            // Set the data context of the listbox control to the sample data
            DataContext = App.ViewModel;
        }

        // Load data for the ViewModel Items
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            
            ProgressBarHandler(true);
            if (US.RetrieveSettingBool(UserSettings.LoggedIn) == true)
            {
                
                FetchUserInfo();
                FetchFriends();
                FetchRecentlyPLayed();
                FetchFavorited();
                FetchFeed();
                SetAvatar();
                FetchFriendsTab();
                FetchFriendRequests();
                
            }


            FetchGames();


            ProgressBarHandler(false);

            if (US.RetrieveSettingBool(UserSettings.LoggedIn) == false && UserSettings.TempGuest == false)
            {
                NavigationService.Navigate(new Uri("/Views/LandingPage.xaml", UriKind.Relative));
            }
            if (UserSettings.TempGuest == true)
            {
                if (MainPivot.Items.Contains(Home))
                {
                    MainPivot.Items.Remove(Home);
                }
                if (MainPivot.Items.Contains(Avatar))
                {
                    MainPivot.Items.Remove(Avatar);
                }
                if (MainPivot.Items.Contains(Avatar))
                {
                    MainPivot.Items.Remove(Avatar);
                }
                if (MainPivot.Items.Contains(FriendsTab))
                {
                    MainPivot.Items.Remove(FriendsTab);
                }
            }
            // ai suggestion, => means foreach here
            bool hasSearchUsers = ApplicationBar.Buttons
  .OfType<ApplicationBarIconButton>()
  .Any(b => b.Text == "Search Users");

            bool hasLogOut = ApplicationBar.MenuItems
              .OfType<ApplicationBarMenuItem>()
              .Any(m => m.Text == "Log Out");
            if (UserSettings.TempGuest)
            {
                // what if the user decides to make an account???
                if (!ApplicationBar.MenuItems
              .OfType<ApplicationBarMenuItem>()
              .Any(m => m.Text == "Log In / Sign Up"))
                {


                    ApplicationBarMenuItem SignUpButton = new ApplicationBarMenuItem
                    {
                        Text = "Log In / Sign Up"
                    };
                    // gemini offered this when i searched on how to catch a click, i dont know what lambdas are.
                    SignUpButton.Click += (s, ev) =>
                    {
                        U.LogOutUser(); // for good measures
                    NavigationService.Navigate(new Uri("/Views/LandingPage.xaml", UriKind.Relative));
                        S.PlayAudio(Strings.OverlayOpenSound);
                    };
                    ApplicationBar.MenuItems.Add(SignUpButton);
                }

                // get rid of log out, search users buttons in case of user trying to find any bugs
                if (ApplicationBar.Buttons.Contains(settingsButton))
                {
                    ApplicationBar.Buttons.Remove(settingsButton);
                }
                if (ApplicationBar.MenuItems.Contains(LogOutButton))
                {
                    ApplicationBar.MenuItems.Remove(LogOutButton);
                }

            }

            if (US.RetrieveSettingBool(UserSettings.LoggedIn))
            {
                if (!hasSearchUsers)
                {
                    settingsButton =
                        new ApplicationBarIconButton(new Uri("/Assets/SearchUsers.png", UriKind.Relative))
                        {
                            Text = "Search Users"
                        };
                    ApplicationBar.Buttons.Add(settingsButton);
                    settingsButton.Click += ApplicationBarIconButton_Click_2;
                }

                if (!hasLogOut)
                {
                    LogOutButton = new ApplicationBarMenuItem
                    {
                        Text = "Log Out"
                    };
                    // gemini offered this when i searched on how to catch a click, i dont know what lambdas are.
                    LogOutButton.Click += (s, ev) =>
                    {
                        U.LogOutUser();
                        S.PlayAudio(Strings.OverlayOpenSound);
                        NavigationService.Navigate(new Uri("/Views/LandingPage.xaml", UriKind.Relative));
                    };
                    ApplicationBar.MenuItems.Add(LogOutButton);
                }
            }


            if (!App.ViewModel.IsDataLoaded)
            {
                App.ViewModel.LoadData();
            }

           
        }

        // used as a stub
        void FillUpGameSections(StackPanel WhichGrid, int count)
        {
            var myThickness = new Thickness();
            // 3 should work as you cant scroll them and can only click them
            for (int i = 0; i < count; i++)
            {

                // assume it has collumn property already
                if (WhichGrid.Children.Count < count)
                {
                    // move to function maybe?
                    // add the border
                    var _ = new Border();
                    WhichGrid.Children.Add(_);
                    // it enumerates from 0
                    _.Width = 170;
                    _.Height = 170;
                    _.SetValue(Grid.ColumnProperty, WhichGrid.Children.Count - 1);
                    // unhardcode to some sexy fitting color "#FFFFC700"
                    _.Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0xC7, 0x00));

                    myThickness.Bottom = 6;
                    myThickness.Left = 6;
                    myThickness.Right = 6;
                    myThickness.Top = 6;
                    _.Margin = myThickness;
                }
                else
                {
                }

            }
        }

        void AddGame(StackPanel WhichGrid, string Uri, int ID)
        {
            var myThickness = new Thickness();
            // 3 should work as you cant scroll them and can only click them
            // move to function maybe?
            // add the border
            var _ = new Border();
            WhichGrid.Children.Add(_);
            // it enumerates from 0
            _.Width = 170;
            _.Height = 170;
            _.SetValue(Grid.ColumnProperty, WhichGrid.Children.Count - 1);
            ImageBrush __ = new ImageBrush();
            __.ImageSource = new BitmapImage(new Uri(Uri));
            _.Background = __;

            myThickness.Bottom = 6;
            myThickness.Left = 6;
            myThickness.Right = 6;
            myThickness.Top = 6;

            _.Margin = myThickness;
            // used when its clicked
            _.Tag = ID;
            _.Tap += Game_Click;

        }

        private void Panorama_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            S.PlayAudio(Strings.SwipeSound);
        }

        private void ApplicationBarIconButton_Click(object sender, EventArgs e)
        {
            // it must be hidden
            if (US.RetrieveSettingBool(UserSettings.LoggedIn) == true)
            {
                NavigationService.Navigate(new Uri("/Views/Search.xaml?type=Users", UriKind.Relative));
            }
        }

        private void ApplicationBarIconButton_Click_1(object sender, EventArgs e)
        {
            NavigationService.Navigate(new Uri("/Views/Search.xaml?type=Games", UriKind.Relative));
        }

        private void ApplicationBarIconButton_Click_2(object sender, EventArgs e)
        {
            NavigationService.Navigate(new Uri("/Views/Search.xaml?type=Users", UriKind.Relative));
        }

        private void ApplicationBarMenuItem_Click(object sender, EventArgs e)
        {
            NavigationService.Navigate(new Uri("/Views/About.xaml", UriKind.Relative));
        }
        private void ApplicationBarMenuItemSettings_Click(object sender, EventArgs e)
        {
            NavigationService.Navigate(new Uri("/Views/Settings.xaml", UriKind.Relative));
        }

        private void Featured_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {
            TextBlock obj;
            Grid obj1;
            S.PlayAudio(Strings.ButtonPressSound);
            if (sender.GetType() == typeof(TextBlock))
            {
                obj = sender as TextBlock;
                NavigationService.Navigate(new Uri("/Views/Games.xaml?Type=" + obj.Tag, UriKind.Relative));
            }
            if (sender.GetType() == typeof(Grid))
            {
                obj1 = sender as Grid;
                NavigationService.Navigate(new Uri("/Views/Games.xaml?Type=" + obj1.Tag, UriKind.Relative));
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button obj;
            obj = sender as Button;
            var type = obj.Tag;
            S.PlayAudio(Strings.ButtonPressSound);
            NavigationService.Navigate(new Uri("/Views/Games.xaml?Type=" + obj.Tag, UriKind.Relative));
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }
        // i dont know how to use templates
        public void AddAFriend(string Username, string AvatarUri, string LastSeen = "")
        {
            Grid _ = new Grid();
            Friends.Children.Add(_);
            _.Margin = new Thickness(15, 0, 0, 0);
            _.Width = 110;
            RowDefinition Row = new RowDefinition();
            RowDefinition Row1 = new RowDefinition();
            Row.Height = new GridLength(5, GridUnitType.Star);
            _.RowDefinitions.Add(Row);
            _.RowDefinitions.Add(Row1);
            Border __ = new Border();
            _.Children.Add(__);
            ImageBrush ___1 = new ImageBrush();
            ___1.ImageSource = new BitmapImage(new Uri(AvatarUri));
            __.Background = ___1;
            __.CornerRadius = new CornerRadius(100);
            //__.Background = (Brush)Application.Current.Resources["RbxGreen1"];
            __.Height = 105;
            Border ___ = new Border();

            ___.Width = 20;
            ___.Height = 20;
            ___.Visibility = Visibility.Collapsed;
            // just name yourself online and you will always be online!
            if (LastSeen.Contains("is online"))
            {
                ___.Background = (Brush)Application.Current.Resources["Green"];
                ___.Visibility = Visibility.Visible;
            }
            if (LastSeen.Contains("in Studio"))
            {
                ___.Background = (Brush)Application.Current.Resources["Amber"];
                ___.Visibility = Visibility.Visible;
            }

            ___.CornerRadius = new CornerRadius(100);
            ___.Margin = new Thickness(75, 75, 0, 0);
            __.Child = ___;
            TextBlock ____ = new TextBlock();
            _.Children.Add(____);
            ____.Text = Username;
            ____.HorizontalAlignment = HorizontalAlignment.Center;
            ____.VerticalAlignment = VerticalAlignment.Top;
            ____.Margin = new Thickness(0, -10, 0, 0);
            ____.SetValue(Grid.RowProperty, 1);
        }

        public void AddFeed(string Username, string AvatarUri, string Message, DateTime Created = new DateTime())
        {
            Grid _ = new Grid();
            FeedContent.Children.Add(_);
            ColumnDefinition Column1 = new ColumnDefinition();
            ColumnDefinition Column2 = new ColumnDefinition();
            Column2.Width = new GridLength(3, GridUnitType.Star);
            _.ColumnDefinitions.Add(Column1);
            _.ColumnDefinitions.Add(Column2);
            Border __ = new Border();
            __.VerticalAlignment = VerticalAlignment.Top;
            __.Margin = new Thickness(0, 20, 0, 0);
            __.HorizontalAlignment = HorizontalAlignment.Right;
            __.CornerRadius = new CornerRadius(100);
            ImageBrush ___1 = new ImageBrush();
            ___1.ImageSource = new BitmapImage(new Uri(AvatarUri));
            __.Background = ___1;
            __.Height = 90;
            __.Width = 90;
            _.Children.Add(__);
            Grid ___ = new Grid();
            _.Children.Add(___);
            ___.SetValue(Grid.ColumnProperty, 1);
            RowDefinition Row1 = new RowDefinition();
            RowDefinition Row2 = new RowDefinition();
            RowDefinition Row3 = new RowDefinition();
            Row1.Height = new GridLength(3, GridUnitType.Star);
            Row2.Height = new GridLength(4, GridUnitType.Star);
            Row3.Height = new GridLength(2, GridUnitType.Star);
            ___.RowDefinitions.Add(Row1);
            ___.RowDefinitions.Add(Row2);
            ___.RowDefinitions.Add(Row3);
            TextBlock ____ = new TextBlock();
            ___.Children.Add(____);
            ____.SetValue(Grid.RowProperty, 0);
            ____.VerticalAlignment = VerticalAlignment.Bottom;
            ____.HorizontalAlignment = HorizontalAlignment.Left;
            ____.Margin = new Thickness(15, 0, 0, 0);
            ____.Text = Username;
            TextBlock _____ = new TextBlock();
            ___.Children.Add(_____);
            _____.SetValue(Grid.RowProperty, 1);
            _____.VerticalAlignment = VerticalAlignment.Top;
            _____.HorizontalAlignment = HorizontalAlignment.Left;
            _____.Margin = new Thickness(30, 0, 0, 0);
            _____.TextWrapping = TextWrapping.Wrap;
            _____.Text = Message;
            TextBlock ______ = new TextBlock();
            ___.Children.Add(______);
            ______.SetValue(Grid.RowProperty, 2);
            ______.VerticalAlignment = VerticalAlignment.Top;
            ______.HorizontalAlignment = HorizontalAlignment.Left;
            ______.Margin = new Thickness(15, 0, 0, 0);
            ______.TextWrapping = TextWrapping.Wrap;
            ______.Text = Created.ToString();
        }

        private void Search_ManipulationCompleted(object sender, System.Windows.Input.ManipulationCompletedEventArgs e)
        {
            Uri uri = new Uri(Strings.SearchImage, UriKind.Relative);
            ImageSource imgSource = new BitmapImage(uri);
            Image bs = (Image)sender;
            bs = sender as Image;
            bs.Source = imgSource;
        }

        private void Search_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Uri uri = new Uri(Strings.SearchImage, UriKind.Relative);
            ImageSource imgSource = new BitmapImage(uri);
            Image bs = (Image)sender;
            bs = sender as Image;
            bs.Source = imgSource;
        }

        private void Search_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {
            S.PlayAudio(Strings.ButtonPressSound);
            NavigationService.Navigate(new Uri("/Views/Search.xaml?type=Games", UriKind.Relative));

        }

        private void Search_LostMouseCapture(object sender, System.Windows.Input.MouseEventArgs e)
        {
            Uri uri = new Uri(Strings.SearchImage, UriKind.Relative);
            ImageSource imgSource = new BitmapImage(uri);
            Image bs = (Image)sender;
            bs = sender as Image;
            bs.Source = imgSource;
        }

        private void Search_ManipulationStarted(object sender, System.Windows.Input.ManipulationStartedEventArgs e)
        {
            Uri uri = new Uri(Strings.SearchImageBlack, UriKind.Relative);
            ImageSource imgSource = new BitmapImage(uri);
            Image bs = (Image)sender;
            bs = sender as Image;
            bs.Source = imgSource;
        }
        private void Button_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Uri uri = new Uri(Strings.SearchImageBlack, UriKind.Relative);
            ImageSource imgSource = new BitmapImage(uri);
            Image bs = (Image)sender;
            bs = sender as Image;
            bs.Source = imgSource;
        }

        private void AddFriend_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Uri uri = new Uri(Strings.AddFriendHold, UriKind.Relative);
            ImageSource imgSource = new BitmapImage(uri);
            Image bs = (Image)sender;
            bs = sender as Image;
            bs.Source = imgSource;

        }

        private void AddFriend_LostMouseCapture(object sender, System.Windows.Input.MouseEventArgs e)
        {
            Uri uri = new Uri(Strings.AddFriend, UriKind.Relative);
            ImageSource imgSource = new BitmapImage(uri);
            Image bs = (Image)sender;
            bs = sender as Image;
            bs.Source = imgSource;
        }

        public void CreateFriendBox(StackPanel stack, string Username, string Uri)
        {
            Grid _ = new Grid();
            stack.Children.Add(_);
            _.Height = 140;
            ColumnDefinition Column1 = new ColumnDefinition();
            ColumnDefinition Column2 = new ColumnDefinition();
            ColumnDefinition Column3 = new ColumnDefinition();
            Column2.Width = new GridLength(1.5, GridUnitType.Star);
            Column3.Width = new GridLength(0.5, GridUnitType.Star);
            _.ColumnDefinitions.Add(Column1);
            _.ColumnDefinitions.Add(Column2);
            _.ColumnDefinitions.Add(Column3);
            Border __ = new Border();
            __.Height = 115;
            ImageBrush ___1 = new ImageBrush();
            ___1.ImageSource = new BitmapImage(new Uri(Uri));
            __.Background = ___1;
            __.CornerRadius = new CornerRadius(100);
            __.Width = 115;
            _.Children.Add(__);
            TextBlock ___ = new TextBlock();
            ___.Text = Username;
            ___.Margin = new Thickness(20, 10, 0, 0);
            ___.FontSize = 30;
            ___.TextWrapping = TextWrapping.Wrap;
            _.Children.Add(___);
            ___.SetValue(Grid.ColumnProperty, 1);
            //Image ____ = new Image();
            //____.MouseLeftButtonDown += AddFriend_MouseLeftButtonDown;
            //____.LostMouseCapture += AddFriend_LostMouseCapture;
            //____.MouseLeftButtonUp += AddFriend_LostMouseCapture;
            //_.Children.Add(____);
            //____.SetValue(Grid.ColumnProperty, 2);
            //____.Height = 50;

            //____.Source = imgSource;

        }

        public async void FetchFriends()
        {
            try
            {
                Helpers.WebRequest _ = new Helpers.WebRequest();
                string w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.FriendsEndpoint + String.Format("?userId={0}&currentPage=0&pageSize=10000&friendsType=1", US.RetrieveSettingString(UserSettings.UserID)));
                JObject __ = JSONParser.StringToJson(w);
                List<Friend> Friends = new List<Friend>();
                foreach (JToken Friend in __["Friends"].Children())
                {
                    Friends.Add(new Friend((string)Friend["Username"], (int)Friend["UserId"], (string)Friend["AvatarUri"], (string)Friend["OnlineStatus"]["AlternateText"]));
                }

                if (_.Status == 200)
                {
                    this.Friends.Children.Clear();
                    foreach (Friend Friend in Friends)
                    {
                        AddAFriend(Friend.Username, Friend.AvatarUri, Friend.AlternateText);
                    }
                }
                else
                {
                    // intruder
                    //U.LogOutUser();
                    //NavigationService.Navigate(new Uri("/Views/LandingPage.xaml", UriKind.Relative));
                }


            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        public async void FetchRecentlyPLayed()
        {
            try
            {
                Helpers.WebRequest _ = new Helpers.WebRequest();
                string w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.RecentlyVisitedEndpoint);
                JObject __ = JSONParser.StringToJson(w);
                List<Game> Games = new List<Game>();
                foreach (JToken Game in __["Data"]["GameDisplayModels"].Children())
                {
                    string gameUrl = (string)Game["GameDetailReferralUrl"];
                    int id = int.Parse(gameUrl.Split('/').Last());
                    Games.Add(new Game((string)Game["Name"], (string)Game["Thumbnail"]["Url"], id));
                }

                if (_.Status == 200)
                {
                    RecentlyPlayed.Children.Clear();
                    foreach (Game Game in Games)
                    {
                        AddGame(RecentlyPlayed, Game.Url, Game.gameId);
                    }
                }
                else
                {
                    // intruder
                    //U.LogOutUser();
                    //NavigationService.Navigate(new Uri("/Views/LandingPage.xaml", UriKind.Relative));
                }


            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        public async void FetchFavorited()
        {
            try
            {
                Helpers.WebRequest _ = new Helpers.WebRequest();
                string w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.FavoriteGamesEndpoint);
                JObject __ = JSONParser.StringToJson(w);
                List<Game> Games = new List<Game>();
                foreach (JToken Game in __["Data"]["GameDisplayModels"].Children())
                {
                    string gameUrl = (string)Game["GameDetailReferralUrl"];
                    int id = int.Parse(gameUrl.Split('/').Last());
                    Games.Add(new Game((string)Game["Name"], (string)Game["Thumbnail"]["Url"], id));
                }

                if (_.Status == 200)
                {
                    Favorited.Children.Clear();
                    foreach (Game Game in Games)
                    {
                        AddGame(Favorited, Game.Url, Game.gameId);
                    }
                }
                else
                {
                    // intruder
                    //U.LogOutUser();
                    //NavigationService.Navigate(new Uri("/Views/LandingPage.xaml", UriKind.Relative));
                }


            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        public async void FetchFeed()
        {
            try
            {
                
                Helpers.WebRequest _ = new Helpers.WebRequest();
                string w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.MyFeedEndpoint);
                JObject __ = JSONParser.StringToJson(w);
                List<Feed> Entries = new List<Feed>();
                foreach (JToken Entry in __["Entries"].Children())
                {
                    DateTime myDate = DateTime.ParseExact((string)Entry["Created"], "M/d/yyyy h:mm:ss tt", System.Globalization.CultureInfo.InvariantCulture);
                    Entries.Add(new Feed((string)Entry["PosterUserName"], (int)Entry["Id"], (string)Entry["AvatarUri"], (string)Entry["Message"], myDate));
                }

                if (_.Status == 200)
                {
                    FeedContent.Children.Clear();
                    foreach (Feed Entry in Entries)
                    {
                        AddFeed(Entry.Username, Entry.AvatarUri, Entry.Message, Entry.Created);
                    }
                }
                else
                {
                    // intruder
                    //U.LogOutUser();
                    //NavigationService.Navigate(new Uri("/Views/LandingPage.xaml", UriKind.Relative));
                }


            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        public async void FetchUserInfo()
        {
            // get robux count
            try
            {
                Helpers.WebRequest _ = new Helpers.WebRequest();
                string w = await W.SendGETRequest(_, Strings.ApiBaseUrl + Strings.BalanceEndpoint);
                // ensure isValid = true
                JObject __ = JSONParser.StringToJson(w);
                string Robux = "";
                if (_.Status == 200)
                {
                    Robux = (string)__["robux"];
                    US.SaveSetting(UserSettings.CurrentRobux, Robux);
                }
                else
                {
                    // intruder
                    //U.LogOutUser();
                    //NavigationService.Navigate(new Uri("/Views/LandingPage.xaml", UriKind.Relative));
                }

                RobuxImage.Visibility = Visibility.Visible;
                RobuxCount.Visibility = Visibility.Visible;
                RobuxCount.Text = Robux.ToString();

                w = await W.SendGETRequest(_, Strings.ApiBaseUrl + Strings.UserInfoEndpoint);
                // ensure isValid = true
                __ = JSONParser.StringToJson(w);
                string Username = "User";
                if (_.Status == 200)
                {
                    Username = (string)__["username"];
                    US.SaveSetting(UserSettings.CurrentUsername, Username);
                }
                else
                {
                    // hmm, what if the website is just down?
                    U.LogOutUser();
                    NavigationService.Navigate(new Uri("/Views/LandingPage.xaml", UriKind.Relative));
                }

                string url = String.Format(Strings.WWWBaseUrl + Strings.HeadshotEndpoint + "?userId={0}&width=150&height=150&format=Png", US.RetrieveSettingString(UserSettings.UserID));
                UserImage.ImageSource = new BitmapImage(new Uri(url));

                UsernameText.Text = "Hello, " + Username;

            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        private async void UpdateStatus_Click(object sender, RoutedEventArgs e)
        {
            S.PlayAudio(Strings.ButtonPressSound);
            if (!String.IsNullOrEmpty(FeedTextbox.Text))
            {
                try
                {
                    Helpers.WebRequest _ = new Helpers.WebRequest();
                    _.data = "status=" + FeedTextbox.Text;
                    _.Headers[0] = "status=" + FeedTextbox.Text;
                    // it didnt even help
                    Random R = new Random();
                    int WhyAmIDoingTthis = R.Next();
                    string w = await W.SendPOSTRequest(_, Strings.WWWBaseUrl + Strings.SetStatusEndpoint + "?Sommething=" + WhyAmIDoingTthis, false, "application/x-www-form-urlencoded");
                    JObject __ = JSONParser.StringToJson(w);


                    if (_.Status == 200)
                    {
                        FetchFeed();
                    }
                    else
                    {
                        // intruder
                        //U.LogOutUser();
                        //NavigationService.Navigate(new Uri("/Views/LandingPage.xaml", UriKind.Relative));
                    }


                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                }
            }
        }

        public async void FetchGames(int MaxRows = 20, int StartRows = 0)
        {
            try
            {
                Popular.Children.Clear();
                Featured.Children.Clear();
                TopRated.Children.Clear();
                List<Sort> GameTypes = await G.Sorts();
                string w = "";
                Helpers.WebRequest _ = new Helpers.WebRequest();
                foreach (Sort GameType in GameTypes)
                {
                    if (GameType.Name.Contains(Strings.Popular))
                    {
                        w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.GameListEndpoint + String.Format("?sortFilter={0}&StartRows={1}&MaxRows={2}&searchAllGames=false&filterByDevice=true", GameType.ID, StartRows, MaxRows));
                    }
                    if (GameType.Name.Contains(Strings.Featured))
                    {
                        w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.GameListEndpoint + String.Format("?sortFilter={0}&StartRows={1}&MaxRows={2}&searchAllGames=false&filterByDevice=true", GameType.ID, StartRows, MaxRows));
                    }
                    if (GameType.Name.Contains(Strings.TopRated))
                    {
                        w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.GameListEndpoint + String.Format("?sortFilter={0}&StartRows={1}&MaxRows={2}&searchAllGames=false&filterByDevice=true", GameType.ID, StartRows, MaxRows));
                    }
                    
                    JArray __ = JArray.Parse(w);
                    List<Game> Games = new List<Game>();
                    foreach (JToken Game in __.Children())
                    {
                        Games.Add(new Game((string)Game["Name"], Strings.WWWBaseUrl + Strings.AssetThumbnailEndpoint + String.Format("?width=300&height=300&assetId={0}&ignorePlaceMediaItems=true", (int)Game["PlaceID"]), (int)Game["PlaceID"]));
                    }

                    if (_.Status == 200)
                    {
                        
                        foreach (Game Game in Games)
                        {
                            
                            if (GameType.Name.Contains(Strings.Popular))
                            {
                                AddGame(Popular, Game.Url, Game.gameId);
                            }
                            
                            if (GameType.Name.Contains(Strings.Featured))
                            {
                                AddGame(Featured, Game.Url, Game.gameId);
                            }
                            
                            if (GameType.Name.Contains(Strings.TopRated))
                            {
                                AddGame(TopRated, Game.Url, Game.gameId);
                            }
                            
                        }
                    }
                    else
                    {
                        // intruder
                        //U.LogOutUser();
                        //NavigationService.Navigate(new Uri("/Views/LandingPage.xaml", UriKind.Relative));
                    }
                }
                


            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        private void Game_Click(object sender, RoutedEventArgs e)
        {
            Border obj;
            obj = sender as Border;
            var PlaceID = obj.Tag;
            S.PlayAudio(Strings.ButtonPressSound);
            NavigationService.Navigate(new Uri("/Views/GameView.xaml?PlaceID=" + PlaceID, UriKind.Relative));
        }

        public void SetAvatar()
        {
            try
            {
                Username.Text = US.RetrieveSettingString(UserSettings.CurrentUsername);
                ImageSource __ = new BitmapImage(new Uri(Strings.WWWBaseUrl + Strings.AvatarEndpoint + String.Format("?width=324&height=576&userId={0}&ignorePlaceMediaItems=true", US.RetrieveSettingString(UserSettings.UserID))));
                AvatarImage.Source = __;
            }
            catch (Exception EX)
            {
                Debug.WriteLine(EX.Message);
            }
            
        }

        public async void FetchFriendsTab()
        {
            try
            {
                Helpers.WebRequest _ = new Helpers.WebRequest();
                string w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.FriendsEndpoint + String.Format("?userId={0}&currentPage=0&pageSize=10000&friendsType=1", US.RetrieveSettingString(UserSettings.UserID)));
                JObject __ = JSONParser.StringToJson(w);
                List<Friend> Friends = new List<Friend>();
                

                if (_.Status == 200)
                {
                    
                    foreach (JToken Friend in __["Friends"].Children())
                    {
                        Friends.Add(new Friend((string)Friend["Username"], (int)Friend["UserId"], (string)Friend["AvatarUri"], (string)Friend["OnlineStatus"]["AlternateText"]));
                    }
                    FriendsPivot1.Header = String.Format("friends ({0})", Friends.Count);
                    MyFriends.Children.Clear();
                    foreach (Friend Friend in Friends)
                    {
                        CreateFriendBox(MyFriends, Friend.Username, Friend.AvatarUri);
                    }
                    // it seems it doesnt execute code after the if??
                    w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.WebsiteFriendsEndpoint + String.Format("?currentPage=0&friendsType=Following&imgHeight=100&imgWidth=100&pageSize=10000&userId={0}", US.RetrieveSettingString(UserSettings.UserID)));
                    __ = JSONParser.StringToJson(w);
                    Friends = new List<Friend>();
                    if (_.Status == 200)
                    {
                        foreach (JToken Friend in __["Friends"].Children())
                        {
                            Friends.Add(new Friend((string)Friend["Username"], (int)Friend["UserId"], (string)Friend["Thumbnail"]["Url"]));
                        }
                        Following.Header = String.Format("following ({0})", __["TotalFriends"]);
                        FollowingStack.Children.Clear();

                        foreach (Friend Friend in Friends)
                        {
                            CreateFriendBox(FollowingStack, Friend.Username, Friend.AvatarUri);
                        }
                        w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.WebsiteFriendsEndpoint + String.Format("?currentPage=0&friendsType=Followers&imgHeight=100&imgWidth=100&pageSize=10000&userId={0}", US.RetrieveSettingString(UserSettings.UserID)));
                        __ = JSONParser.StringToJson(w);
                        Friends = new List<Friend>();
                        if (_.Status == 200)
                        {
                            foreach (JToken Friend in __["Friends"].Children())
                            {
                                Friends.Add(new Friend((string)Friend["Username"], (int)Friend["UserId"], (string)Friend["Thumbnail"]["Url"]));
                            }
                            Followers.Header = String.Format("followers ({0})", __["TotalFriends"]);
                            FollowersStack.Children.Clear();
                            foreach (Friend Friend in Friends)
                            {
                                CreateFriendBox(FollowersStack, Friend.Username, Friend.AvatarUri);
                            }
                        }
                    }
                }
                

            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        public async void FetchFriendRequests()
        {
            try
            {
                Helpers.WebRequest _ = new Helpers.WebRequest();
                string w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.WebsiteFriendsEndpoint + String.Format("?currentPage=0&friendsType=FriendRequests&imgHeight=100&imgWidth=100&pageSize=10000&userId={0}", US.RetrieveSettingString(UserSettings.UserID)));
                JObject __ = JSONParser.StringToJson(w);
                List<Friend> Friends = new List<Friend>();
                if (_.Status == 200)
                {
                    foreach (JToken Friend in __["Friends"].Children())
                    {
                        Friends.Add(new Friend((string)Friend["Username"], (int)Friend["UserId"], (string)Friend["Thumbnail"]["Url"]));
                    }
                    Requests.Header = String.Format("requests ({0})", __["TotalFriends"]);
                    RequestsStack.Children.Clear();
                    foreach (Friend Friend in Friends)
                    {
                        AddRequest(RequestsStack, Friend.Username, Friend.AvatarUri, Friend.UserId);
                    }
                }
            }
            catch (Exception EX)
            {
                Debug.WriteLine(EX.Message);
            }
            
        }

        public void AddRequest(StackPanel stack, string Username, string Uri, int id)
        {
            Grid Main = new Grid();
            Grid _ = new Grid();
            Main.Height = 190;
            stack.Children.Add(Main);
            Main.Children.Add(_);
            ColumnDefinition C1 = new ColumnDefinition();
            ColumnDefinition C2 = new ColumnDefinition();
            ColumnDefinition C3 = new ColumnDefinition();
            C2.Width = new GridLength(1.5, GridUnitType.Star);
            C3.Width = new GridLength(0.5, GridUnitType.Star);
            _.ColumnDefinitions.Add(C1);
            _.ColumnDefinitions.Add(C2);
            _.ColumnDefinitions.Add(C3);
            Border __ = new Border();
            _.Children.Add(__);
            __.Height = 115;
            ImageBrush ___1 = new ImageBrush();
            ___1.ImageSource = new BitmapImage(new Uri(Uri));
            __.Background = ___1;
            __.CornerRadius = new CornerRadius(100);
            __.Width = 115;
            TextBlock ___ = new TextBlock();
            _.Children.Add(___);
            ___.Text = Username;
            ___.Margin = new Thickness(20, 10, 0, 0);
            ___.FontSize = 30;
            ___.TextWrapping = TextWrapping.Wrap;
            ___.SetValue(Grid.ColumnProperty, 1);
            Grid ____ = new Grid();
            Main.Children.Add(____);
            RowDefinition R1 = new RowDefinition();
            RowDefinition R2 = new RowDefinition();
            R1.Height = new GridLength(2, GridUnitType.Star);
            Main.RowDefinitions.Add(R1);
            Main.RowDefinitions.Add(R2);
            ____.SetValue(Grid.RowProperty, 1);
            ColumnDefinition C4 = new ColumnDefinition();
            ColumnDefinition C5 = new ColumnDefinition();
            ____.ColumnDefinitions.Add(C4);
            ____.ColumnDefinitions.Add(C5);
            Button B1 = new Button();
            ____.Children.Add(B1);
            B1.Padding = new Thickness(0, -5, 0, 0);
            B1.Content = "Accept";
            B1.Tag = id;
            B1.Click += Accept_Click;
            Button B2 = new Button();
            ____.Children.Add(B2);
            B2.Padding = new Thickness(0, -5, 0, 0);
            B2.Content = "Decline";
            B2.Tag = id;
            B2.Click += Decline_Click;
            B2.SetValue(Grid.ColumnProperty, 1);


        }

        private async void Accept_Click(object sender, RoutedEventArgs e)
        {
            S.PlayAudio(Strings.ButtonPressSound);
            Button bs = (Button)sender;
            bs = sender as Button;
            Helpers.WebRequest _ = new Helpers.WebRequest();
            AcceptFriendRequestData data = new AcceptFriendRequestData
            {
                targetUserID = bs.Tag.ToString(),
                invitationID = 1
            };
            //causes  System.TypeAccessException
            //var json = JsonConvert.SerializeObject(data);
            string json = "{\"targetUserID\":\"" + bs.Tag.ToString() + "\",\"invitationID\":1}";
            _.data = json;
            string w = await W.SendPOSTRequest(_, Strings.WWWBaseUrl + Strings.AcceptFriendRequestEndpoint);
            if (_.Status == 200)
            {
                FetchFriendRequests();
            }
        }

        private async void Decline_Click(object sender, RoutedEventArgs e)
        {
            S.PlayAudio(Strings.ButtonPressSound);
            Button bs = (Button)sender;
            bs = sender as Button;
            Helpers.WebRequest _ = new Helpers.WebRequest();
            AcceptFriendRequestData data = new AcceptFriendRequestData
            {
                targetUserID = bs.Tag.ToString(),
                invitationID = 1
            };
            //causes  System.TypeAccessException
            //var json = JsonConvert.SerializeObject(data);
            string json = "{\"targetUserID\":\"" + bs.Tag.ToString() + "\",\"invitationID\":1}";
            _.data = json;
            string w = await W.SendPOSTRequest(_, Strings.WWWBaseUrl + Strings.DeclineFriendRequestEndpoint);
            if (_.Status == 200)
            {
                FetchFriendRequests();
            }
        }

        public void ProgressBarHandler(bool enable)
        {
            ProgressBarTop.IsEnabled = enable;
            ProgressBarTop.IsIndeterminate = enable;

        }
    }
}