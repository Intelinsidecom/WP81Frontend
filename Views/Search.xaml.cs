using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Shell;
using System.Windows.Input;
using System.Windows.Media;
using System.Collections.ObjectModel;
using System.Windows.Media.Imaging;
using WP81Frontend.Helpers;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.Threading.Tasks;

namespace WP81Frontend.Views
{
    public partial class Search : PhoneApplicationPage
    {
        SoundService S = new SoundService();
        WebService W = new WebService();
        User U = new User();
        GamesClass G = new GamesClass();
        UserSettings US = new UserSettings();
        static int StartRow = 0;
        string type = "";
        string keyword = "";
        public Search()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (NavigationContext.QueryString.ContainsKey("type"))
            {
                type = NavigationContext.QueryString["type"];
            }
            if (String.IsNullOrEmpty(keyword))
                Content.Children.Clear();
            SearchBox1.Text = "Search " + type;
        }

        public void ProgressBarHandler(bool enable)
        {
            ProgressBarTop.IsEnabled = enable;
            ProgressBarTop.IsIndeterminate = enable;

        }

        private async void TextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            keyword = SearchBox.Text;
            if (SearchBox.Text == "" || keyword == "")
            {
                SearchBox1.Text = "Search " + type;
            }
            else
            {
                SearchBox1.Text = "";
            }
            if (e.Key == Key.Enter)
            {
                Content.Children.Clear();
                ProgressBarHandler(true);
                if (type == "Games")
                {
                    await FetchGames(0, StartRow);
                }
                if (type == "Users")
                {
                    await FetchFriendsSearching(keyword);
                }
                ProgressBarHandler(false);
            }
        }

        // update to have tags for universe/place ids later
        public void PopulateBoxes(int count)
        {
            var myThickness = new Thickness();
            
            for (int i = 0; i < count; i++)
            {
                // llm offered this since my way wasnt good and created more than needed
                bool placed = false;
                // get all grids there currently are
                // if exists, populate in one of them
                foreach (Grid grid in Content.Children.OfType<Grid>())
                {
                    
                    // assume it has collumn property already
                    if (grid.Children.Count < 3)
                    {
                        // move to function maybe?
                        // add the border
                        var _ = new Border();
                        grid.Children.Add(_);
                        // it enumerates from 0
                        _.SetValue(Grid.ColumnProperty, grid.Children.Count - 1);
                        // unhardcode to some sexy fitting color "#FFFFC700"
                        _.Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0xC7, 0x00));
                        
                        myThickness.Bottom = 6;
                        myThickness.Left = 6;
                        myThickness.Right = 6;
                        myThickness.Top = 6;
                        _.Margin = myThickness;
                        // it means there was a good grid
                        placed = true;
                    }
                    else
                    {
                        // its already full, check other grid
                    }
                }
                // grr, no grid, create one and add something to it
                if (placed == false)
                {
                    // create the grid and add first element
                    var __ = new Grid();
                    Content.Children.Add(__);
                    __.MinHeight = 150;
                    __.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    __.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    __.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    // move to function maybe?
                    // add the border
                    var ___ = new Border();
                    __.Children.Add(___);
                    // it enumerates from 0
                    ___.SetValue(Grid.ColumnProperty, 0); // the first element
                                                          // unhardcode to some sexy fitting color "#FFFFC700"
                    ___.Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0xC7, 0x00));
                    myThickness.Bottom = 6;
                    myThickness.Left = 6;
                    myThickness.Right = 6;
                    myThickness.Top = 6;
                    ___.Margin = myThickness;
                }
            }
        }

        public void AddGame(string IconUrl, int PlaceID)
        {
            var myThickness = new Thickness();

            // llm offered this since my way wasnt good and created more than needed
            bool placed = false;
            // get all grids there currently are
            // if exists, populate in one of them
            foreach (Grid grid in Content.Children.OfType<Grid>())
            {

                // assume it has collumn property already
                if (grid.Children.Count < 3)
                {
                    // move to function maybe?
                    // add the border
                    var _ = new Button();
                    grid.Children.Add(_);
                    _.BorderThickness = new Thickness(0);
                    _.Click += Button_Click;
                    // it enumerates from 0
                    _.SetValue(Grid.ColumnProperty, grid.Children.Count - 1);
                    ImageBrush __ = new ImageBrush();
                    __.ImageSource = new BitmapImage(new Uri(IconUrl));
                    _.Background = __;
                    _.Tag = PlaceID;

                    myThickness.Bottom = -6;
                    myThickness.Left = -6;
                    myThickness.Right = -6;
                    myThickness.Top = -6;
                    _.Margin = myThickness;
                    // it means there was a good grid
                    placed = true;
                }
                else
                {
                    // its already full, check other grid
                }
            }
            // grr, no grid, create one and add something to it
            if (placed == false)
            {
                // create the grid and add first element
                var __ = new Grid();
                Content.Children.Add(__);
                __.MinHeight = 150;
                __.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                __.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                __.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                // move to function maybe?
                // add the border
                var ___ = new Button();
                __.Children.Add(___);
                ___.BorderThickness = new Thickness(0);
                ___.Click += Button_Click;
                // it enumerates from 0
                ___.SetValue(Grid.ColumnProperty, 0); // the first element
                ImageBrush __1 = new ImageBrush();
                __1.ImageSource = new BitmapImage(new Uri(IconUrl));
                ___.Background = __1;
                myThickness.Bottom = -6;
                myThickness.Left = -6;
                myThickness.Right = -6;
                myThickness.Top = -6;
                ___.Margin = myThickness;
                ___.Tag = PlaceID;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button bs = (Button)sender;
            bs = sender as Button;
            S.PlayAudio(Strings.ButtonPressSound);
            NavigationService.Navigate(new Uri("/Views/GameView.xaml?PlaceID=" + bs.Tag, UriKind.Relative));
        }

        public async Task FetchGames(int MaxRows = 20, int StartRows = 0)
        {
            try
            {
                List<Sort> GameTypes = await G.Sorts();
                string w = "";
                Helpers.WebRequest _ = new Helpers.WebRequest();
                
                w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.GameListEndpoint + String.Format("?keyword={0}&StartRows={1}&MaxRows={2}&filterByDevice=true", keyword, StartRows, MaxRows));
                JArray __ = JArray.Parse(w);
                    List<Game> Games = new List<Game>();
                    foreach (JToken Game in __.Children())
                    {
                        Games.Add(new Game((string)Game["Name"], Strings.WWWBaseUrl + Strings.AssetThumbnailEndpoint + String.Format("?width=300&height=300&assetId={0}&ignorePlaceMediaItems=true", (int)Game["PlaceID"]), (int)Game["PlaceID"]));
                    }

                    if (_.Status == 200)
                    {
                    if (Games.Count > 0)
                    {
                        foreach (Game Game in Games)
                        {
                            AddGame(Game.Url, Game.gameId);

                        }
                    }
                    else
                    {
                        CreateNoSomething("Games");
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

        public void CreateNoSomething(string type)
        {
            Grid _ = new Grid();
            Content.Children.Add(_);
            _.Height = 70;
            TextBlock __ = new TextBlock();
            _.Children.Add(__);
            __.VerticalAlignment = VerticalAlignment.Center;
            __.HorizontalAlignment = HorizontalAlignment.Center;
            __.FontSize = 30;
            __.Text = String.Format("No {0} Found under keyword: {1}", type, keyword);
        }

        public void CreateFriendBox(StackPanel stack, string Username, string Uri, int Id, bool Friend = false)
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
            if (US.RetrieveSettingString(UserSettings.CurrentUsername) != Username)
            {
                Image ____ = new Image();
                Uri uri = new Uri(Strings.AddFriend, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                ____.Source = imgSource;
                if (Friend == false)
                {
                    ____.MouseLeftButtonDown += AddFriend_MouseLeftButtonDown;
                    ____.LostMouseCapture += AddFriend_LostMouseCapture;
                    ____.MouseLeftButtonUp += AddFriend_LostMouseCapture;
                    ____.Tap += FriendImage_Tap;
                }
                else
                {
                    uri = new Uri(Strings.AddFriendHold, UriKind.Relative);
                    imgSource = new BitmapImage(uri);
                    ____.Source = imgSource;
                }
                _.Children.Add(____);
                ____.Tag = Id;
                ____.SetValue(Grid.ColumnProperty, 2);
                ____.Height = 50;
                
            }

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

        public async Task FetchFriendsSearching(string keyword)
        {
            try
            {
                Helpers.WebRequest _ = new Helpers.WebRequest();
                string w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.UserSearchEndpoint + String.Format("?keyword={0}&maxRows={1}&startIndex={2}", keyword, 12, StartRow));
                JObject __ = JSONParser.StringToJson(w);
                List<Friend> Friends = new List<Friend>();
                w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.UserFriendshipEndpoint + ReturnUsersRelationsString(__));
                if (_.Status == 200)
                {

                    foreach (JToken User in __["UserSearchResults"].Children())
                    {
                        
                        JObject __1 = JSONParser.StringToJson(w);
                        bool infriendship = false;
                        foreach (JToken Relate in __1["PlayerRelationships"].Children())
                        {
                            if ((int)Relate["UserId"] == (int)User["UserId"])
                            {
                                if ((string)Relate["FriendshipStatus"] == "Friends")
                                {
                                    infriendship = true;
                                }
                            }
                        }
                        
                        Friends.Add(new Friend((string)User["Name"], (int)User["UserId"], Strings.WWWBaseUrl + (string)User["Thumbnail"]["Url"], "", infriendship));
                    }
                    
                    if (Friends.Count > 0)
                    {
                        foreach (Friend Friend in Friends)
                        {
                            CreateFriendBox(Content, Friend.Username, Friend.AvatarUri, Friend.UserId, Friend.Infriendship);
                        }
                    }
                    else
                    {
                        CreateNoSomething("Friends");
                    }
                    
                    
                    
                }


            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        public string ReturnUsersRelationsString(JObject __)
        {
            string Final = "?";
            foreach (JToken User in __["UserSearchResults"].Children())
            {
                Final += "userIds=" + User["UserId"] + "&";
            }
            return Final.Remove(Final.Length - 1);
        }

        private void SearchView_LayoutUpdated(object sender, EventArgs e)
        {
            ScrollViewer sv = (ScrollViewer)SearchView;
            sv = SearchView as ScrollViewer;

            if (sv == null)
                return;

            if (sv.ScrollableHeight > 0 &&
                sv.VerticalOffset >= sv.ScrollableHeight - 50)
            {

                StartRow += 100;
                if (type == "Games")
                {
                    FetchGames(0, StartRow);
                }
                if (type == "Users")
                {
                    FetchFriendsSearching(keyword);
                }

            }
        }

        private void SearchBox_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {
            SearchBox1.Text = "";
        }

        private async void FriendImage_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {
            Image bs = (Image)sender;
            bs = sender as Image;
            Helpers.WebRequest _ = new Helpers.WebRequest();
            _.data = String.Format("{\"targetUserID\": {0}}", bs.Tag);
            string w = await W.SendPOSTRequest(_, Strings.WWWBaseUrl + Strings.FriendUserEndpoint);
            JObject __ = JSONParser.StringToJson(w);
            if (_.Status == 200)
            {
                Content.Children.Clear();
                await FetchFriendsSearching(keyword);
            }
        }

        private void BackImage_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Uri uri = new Uri(Strings.BackImage, UriKind.Relative);
            ImageSource imgSource = new BitmapImage(uri);
            Image bs = (Image)sender;
            bs = sender as Image;
            bs.Source = imgSource;


        }

        private void BackImage_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {
            if (NavigationService.CanGoBack)
                S.PlayAudio(Strings.ButtonPressSound);
            NavigationService.GoBack();

        }

        private void BackImage_LostMouseCapture(object sender, System.Windows.Input.MouseEventArgs e)
        {
            Uri uri = new Uri(Strings.BackImage, UriKind.Relative);
            ImageSource imgSource = new BitmapImage(uri);
            Image bs = (Image)sender;
            bs = sender as Image;
            bs.Source = imgSource;

        }

        private void BackImage_ManipulationStarted(object sender, System.Windows.Input.ManipulationStartedEventArgs e)
        {
            Uri uri = new Uri(Strings.BackImageHold, UriKind.Relative);
            ImageSource imgSource = new BitmapImage(uri);
            Image bs = (Image)sender;
            bs = sender as Image;
            bs.Source = imgSource;

        }

        private void BackImage_ManipulationCompleted(object sender, System.Windows.Input.ManipulationCompletedEventArgs e)
        {
            Uri uri = new Uri(Strings.BackImage, UriKind.Relative);
            ImageSource imgSource = new BitmapImage(uri);
            Image bs = (Image)sender;
            bs = sender as Image;
            bs.Source = imgSource;
        }

        private void Button_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Uri uri = new Uri(Strings.BackImageHold, UriKind.Relative);
            ImageSource imgSource = new BitmapImage(uri);
            Image bs = (Image)sender;
            bs = sender as Image;
            bs.Source = imgSource;

        }
    }
}