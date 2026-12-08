using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Shell;
using System.Windows.Media;
using System.Diagnostics;
using WP81Frontend.Helpers;
using Newtonsoft.Json.Linq;
using System.Windows.Media.Imaging;

namespace WP81Frontend.Views
{
    public partial class Games : PhoneApplicationPage
    {
        SoundService S = new SoundService();
        WebService W = new WebService();
        User U = new User();
        GamesClass G = new GamesClass();
        static int StartRow = 0;
        string type = "";
        public Games()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (NavigationContext.QueryString.ContainsKey("Type"))
            {
                type = NavigationContext.QueryString["Type"];
                StartRow = 0;
            }
            TopText.Text = type + " Games";
            int textcount = TopText.Text.Length;
            double baseFontSize = 800;
            // ai idea
            TopText.FontSize = baseFontSize / textcount;
            FetchGames(20, StartRow);
            StartRow = StartRow + 20;
        }

        public async void FetchGames(int MaxRows = 20, int StartRows = 0)
        {
            Helpers.WebRequest _1 = new Helpers.WebRequest();
            try
            {
                if (type == Strings.RecentlyPlayed || type == Strings.FavoriteGames)
                {
                    string w1 = "";
                    if (type == Strings.RecentlyPlayed)
                    {
                        w1 = await W.SendGETRequest(_1, Strings.WWWBaseUrl + Strings.RecentlyVisitedEndpoint);
                        JObject __ = JSONParser.StringToJson(w1);
                        List<Game> Games = new List<Game>();
                        foreach (JToken Game in __["Data"]["GameDisplayModels"].Children())
                        {
                            string gameUrl = (string)Game["GameDetailReferralUrl"];
                            int id = int.Parse(gameUrl.Split('/').Last());
                            Games.Add(new Game((string)Game["Name"], (string)Game["Thumbnail"]["Url"], id));
                        }

                        if (_1.Status == 200)
                        {
                            Content.Children.Clear();
                            foreach (Game Game in Games)
                            {
                                AddGame(Game.Url, Game.gameId);
                            }
                        }
                        else
                        {
                            // intruder
                            //U.LogOutUser();
                            //NavigationService.Navigate(new Uri("/Views/LandingPage.xaml", UriKind.Relative));
                        }
                    }
                    if (type == Strings.FavoriteGames)
                    {
                        w1 = await W.SendGETRequest(_1, Strings.WWWBaseUrl + Strings.FavoriteGamesEndpoint);
                        JObject __ = JSONParser.StringToJson(w1);
                        List<Game> Games = new List<Game>();
                        foreach (JToken Game in __["Data"]["GameDisplayModels"].Children())
                        {
                            string gameUrl = (string)Game["GameDetailReferralUrl"];
                            int id = int.Parse(gameUrl.Split('/').Last());
                            Games.Add(new Game((string)Game["Name"], (string)Game["Thumbnail"]["Url"], id));
                        }

                        if (_1.Status == 200)
                        {
                            Content.Children.Clear();
                            foreach (Game Game in Games)
                            {
                                AddGame(Game.Url, Game.gameId);
                            }
                        }
                        else
                        {
                            // intruder
                            //U.LogOutUser();
                            //NavigationService.Navigate(new Uri("/Views/LandingPage.xaml", UriKind.Relative));
                        }
                    }
                    return;

                }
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
                            if (GameType.Name.Contains(Strings.Popular) && type == "Popular")
                            {
                                AddGame(Game.Url, Game.gameId);
                            }
                            if (GameType.Name.Contains(Strings.Featured) && type == "Featured")
                            {
                                AddGame(Game.Url, Game.gameId);
                            }
                            if (GameType.Name.Contains(Strings.TopRated) && type == "Top Rated")
                            {
                                AddGame(Game.Url, Game.gameId);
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button bs = (Button)sender;
            bs = sender as Button;
            S.PlayAudio(Strings.ButtonPressSound);
            NavigationService.Navigate(new Uri("/Views/GameView.xaml?PlaceID=" + bs.Tag, UriKind.Relative));
        }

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
                        var _ = new Button();
                        grid.Children.Add(_);
                        _.BorderThickness = new Thickness(0);
                        _.Click += Button_Click;
                        // it enumerates from 0
                        _.SetValue(Grid.ColumnProperty, grid.Children.Count - 1);
                        // unhardcode to some sexy fitting color "#FFFFC700"
                        _.Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0xC7, 0x00));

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
                                                          // unhardcode to some sexy fitting color "#FFFFC700"
                    ___.Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0xC7, 0x00));
                    myThickness.Bottom = -6;
                    myThickness.Left = -6;
                    myThickness.Right = -6;
                    myThickness.Top = -6;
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

        private void GamesView_LayoutUpdated(object sender, EventArgs e)
        {
            ScrollViewer sv = (ScrollViewer)GamesView;
            sv = GamesView as ScrollViewer;

            if (sv == null)
                return;

            if (sv.ScrollableHeight > 0 &&
                sv.VerticalOffset >= sv.ScrollableHeight - 50)
            {

                StartRow += 20;
                FetchGames(0, StartRow);
            }
        }

        private void Button_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
                Uri uri = new Uri(Strings.BackImageHold, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;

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

    }
}