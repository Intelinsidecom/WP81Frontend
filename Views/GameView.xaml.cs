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
using System.Windows.Media.Animation;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.Threading.Tasks;

namespace WP81Frontend.Views
{
    public partial class GameView : PhoneApplicationPage
    {
        SoundService S = new SoundService();
        GamesClass GG = new GamesClass();
        WebService W = new WebService();
        UserSettings US = new UserSettings();
        int PlaceID = 0;
        public static int UniverseID = 0;
        List<Thumbnails> PlaceThumbnails = new List<Thumbnails>();

        public GameView()
        {
            InitializeComponent();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            // insert games
            FetchGames();
            if (NavigationContext.QueryString.ContainsKey("PlaceID"))
            {
                PlaceID = int.Parse(NavigationContext.QueryString["PlaceID"]);
            }
            FetchThumbnails();
            await FetchPlaceInfo(PlaceID);
        }

        public void SetFavoriteButtonState(bool state)
        {
            if (state == true)
            {
                Uri uri = new Uri(Strings.FavoritedImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)FavoriteButton;
                bs = FavoriteButton as Image;
                bs.Source = imgSource;
            }
            else
            {
                Uri uri = new Uri(Strings.FavoriteImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)FavoriteButton;
                bs = FavoriteButton as Image;
                bs.Source = imgSource;
            }
        }

        public void SetVoteState(int state = 0)
        {
            if (state == 1)
            {
                Uri uri = new Uri(Strings.ThumbsUpFilledImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)Upvote;
                bs = Upvote as Image;
                bs.Source = imgSource;
                Uri uri1 = new Uri(Strings.ThumbsDownImage, UriKind.Relative);
                ImageSource imgSource1 = new BitmapImage(uri1);
                Image bs1 = (Image)Downvote;
                bs1 = Downvote as Image;
                bs1.Source = imgSource1;
            }
            else if (state == 2)
            {
                Uri uri = new Uri(Strings.ThumbsDownFilledImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)Downvote;
                bs = Downvote as Image;
                bs.Source = imgSource;
                Uri uri1 = new Uri(Strings.ThumbsUpImage, UriKind.Relative);
                ImageSource imgSource1 = new BitmapImage(uri1);
                Image bs1 = (Image)Upvote;
                bs1 = Upvote as Image;
                bs1.Source = imgSource1;
            }
            else
            {
                Uri uri = new Uri(Strings.ThumbsDownImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)Downvote;
                bs = Downvote as Image;
                bs.Source = imgSource;
                Uri uri1 = new Uri(Strings.ThumbsUpImage, UriKind.Relative);
                ImageSource imgSource1 = new BitmapImage(uri1);
                Image bs1 = (Image)Upvote;
                bs1 = Upvote as Image;
                bs1.Source = imgSource1;
            }
        }

        

        public async Task FetchPlaceInfo(int PlaceID)
        {
            try
            {
                Helpers.WebRequest _ = new Helpers.WebRequest();
                        string w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.PlaceDetailEndpoint + "?assetId=" + PlaceID);

                    JObject __ = JSONParser.StringToJson(w);


                if (_.Status == 200)
                {
                    GameName.Text = (string)__["Name"];
                    Description.Text = (string)__["Description"];
                    Visits.Text = "Visits: " + (string)__["VisitedCount"];
                    Playing.Text = "Playing: " + (string)__["OnlineCount"];
                    MaxPlayers.Text = "Max Player Size: " + (string)__["MaxPlayers"];
                    Created.Text = "Created: " + (string)__["Created"];
                    Updated.Text = "Updated: " + (string)__["Updated"];
                    UniverseID = (int)__["UniverseId"];
                    Updoots.Text = (string)__["TotalUpVotes"];
                    Downvotes.Text = (string)__["TotalDownVotes"];
                    int pp = GamesClass.CalculateVotePercentage((int)__["TotalUpVotes"], (int)__["TotalDownVotes"]);
                    if (pp > 15)
                    {
                        E.Background = (Brush)Application.Current.Resources["RbxRed2"];
                    }
                    if (pp > 25)
                    {
                        D.Background = (Brush)Application.Current.Resources["RbxRed2"];
                    }
                    if (pp > 50)
                    {
                        C.Background = (Brush)Application.Current.Resources["RbxRed2"];
                    }
                    if (pp > 75)
                    {
                        B.Background = (Brush)Application.Current.Resources["RbxRed2"];
                    }
                    if (pp == 100)
                    {
                        A.Background = (Brush)Application.Current.Resources["RbxRed2"];
                    }
                    bool favorited = (bool)__["IsFavoritedByUser"];
                    if (favorited)
                    {
                        SetFavoriteButtonState(true);
                    }
                    else
                    {
                        SetFavoriteButtonState(false);
                    }
                    if (US.RetrieveSettingBool(UserSettings.LoggedIn) == true)
                    {

                    
                    bool? voted = (bool?)__["UserVote"];
                    if (voted == true)
                    {
                        SetVoteState(1);
                    }
                    else if (voted == false)
                    {
                        SetVoteState(2);
                    }
                    else if (voted == null)
                    {
                        SetVoteState(0);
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
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        private void Button_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Source - https://stackoverflow.com/a/4567065
            // Posted by thomasmartinsen
            // Retrieved 2026-09-24, License - CC BY-SA 2.5
            if (sender != CarouselForward && sender != FavoriteButton)
            {
                Uri uri = new Uri(Strings.BackImageHold, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }
            else if (sender == FavoriteButton || sender == FavoriteButton1)
            {
                Uri uri = new Uri(Strings.FavoritedImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;

            }
            else
            {
                Uri uri = new Uri(Strings.ForwardImageHold, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }

        }

        private void BackImage_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender != CarouselForward && sender != FavoriteButton)
            {
                Uri uri = new Uri(Strings.BackImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }
            else if (sender == FavoriteButton || sender == FavoriteButton1)
            {
                Uri uri = new Uri(Strings.FavoriteImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;

            }
            else
            {
                Uri uri = new Uri(Strings.ForwardImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }

        }

        private void BackImage_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {
            if (NavigationService.CanGoBack)
                S.PlayAudio(Strings.ButtonPressSound);
            NavigationService.GoBack();

        }

        private void BackImage_LostMouseCapture(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (sender != CarouselForward && sender != FavoriteButton)
            {
                Uri uri = new Uri(Strings.BackImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }
            else if (sender == FavoriteButton || sender == FavoriteButton1)
            {
                Uri uri = new Uri(Strings.FavoriteImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;

            }
            else
            {
                Uri uri = new Uri(Strings.ForwardImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }
        }

        private void BackImage_ManipulationStarted(object sender, System.Windows.Input.ManipulationStartedEventArgs e)
        {

            if (sender != CarouselForward && sender != FavoriteButton)
            {
                Uri uri = new Uri(Strings.BackImageHold, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }
            else if (sender == FavoriteButton || sender == FavoriteButton1)
            {
                Uri uri = new Uri(Strings.FavoritedImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;

            }
            else
            {
                Uri uri = new Uri(Strings.ForwardImageHold, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }
        }

        private void BackImage_ManipulationCompleted(object sender, System.Windows.Input.ManipulationCompletedEventArgs e)
        {

            if (sender != CarouselForward && sender != FavoriteButton)
            {
                Uri uri = new Uri(Strings.BackImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }
            else if (sender == FavoriteButton || sender == FavoriteButton1)
            {
                Uri uri = new Uri(Strings.FavoriteImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;

            }
            else
            {
                Uri uri = new Uri(Strings.ForwardImage, UriKind.Relative);
                ImageSource imgSource = new BitmapImage(uri);
                Image bs = (Image)sender;
                bs = sender as Image;
                bs.Source = imgSource;
            }
        }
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

        private void Game_Click(object sender, RoutedEventArgs e)
        {
            Border obj;
            obj = sender as Border;
            var PlaceID = obj.Tag;
            S.PlayAudio(Strings.ButtonPressSound);
            NavigationService.Navigate(new Uri("/Views/GameView.xaml?PlaceID=" + PlaceID, UriKind.Relative));
        }

        public async void FetchGames(int MaxRows = 50, int StartRows = 0)
        {
            try
            {
                
                List<Sort> GameTypes = await GG.Sorts();
                string w = "";
                Helpers.WebRequest _ = new Helpers.WebRequest();
                foreach (Sort GameType in GameTypes)
                {
                    if (GameType.Name.Contains(Strings.Featured))
                    {
                        w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.GameListEndpoint + String.Format("?sortFilter={0}&StartRows={1}&MaxRows={2}&searchAllGames=false&filterByDevice=true", GameType.ID, StartRows, MaxRows));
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

                                if (GameType.Name.Contains(Strings.Featured))
                                {
                                    AddGame(Featured, Game.Url, Game.gameId);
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



            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        private async void FavoriteButton_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {
            if (US.RetrieveSettingBool(UserSettings.LoggedIn) == true)
            {
                S.PlayAudio(Strings.ButtonPressSound);
                Helpers.WebRequest _ = new Helpers.WebRequest();
                var bitmapImage = FavoriteButton.Source as BitmapImage;

                if (bitmapImage != null && bitmapImage.UriSource != null)
                {
                    if (bitmapImage.UriSource.ToString().Contains(Strings.FavoritedImage))
                    {

                        string w = await W.SendPOSTRequest(_, Strings.WWWBaseUrl + Strings.FavoriteToggleEndpoint + String.Format("?assetId={0}", PlaceID));

                        JObject __ = JSONParser.StringToJson(w);


                        if (_.Status == 200)
                        {
                            SetFavoriteButtonState(false);
                        }

                    }
                    if (bitmapImage.UriSource.ToString().Contains(Strings.FavoriteImage))
                    {

                        string w = await W.SendPOSTRequest(_, Strings.WWWBaseUrl + Strings.FavoriteToggleEndpoint + String.Format("?assetId={0}", PlaceID));

                        JObject __ = JSONParser.StringToJson(w);


                        if (_.Status == 200)
                        {
                            SetFavoriteButtonState(true);
                        }

                    }
                }
            }
        }

        public async void FetchVotes()
        {
            try
            {
                Helpers.WebRequest _ = new Helpers.WebRequest();
                string w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.PlaceDetailEndpoint + "?assetId=" + PlaceID);

                JObject __ = JSONParser.StringToJson(w);


                if (_.Status == 200)
                {
                    
                    Updoots.Text = (string)__["TotalUpVotes"];
                    Downvotes.Text = (string)__["TotalDownVotes"];
                    bool favorited = (bool)__["IsFavoritedByUser"];
                    int pp = GamesClass.CalculateVotePercentage((int)__["TotalUpVotes"], (int)__["TotalDownVotes"]);
                    if (pp < 15)
                    {
                        E.Background = (Brush)Application.Current.Resources["RbxGreen1"];
                        D.Background = (Brush)Application.Current.Resources["RbxGreen1"];
                        C.Background = (Brush)Application.Current.Resources["RbxGreen1"];
                        B.Background = (Brush)Application.Current.Resources["RbxGreen1"];
                        A.Background = (Brush)Application.Current.Resources["RbxGreen1"];
                    }
                    if (pp > 15)
                    {
                        E.Background = (Brush)Application.Current.Resources["RbxRed2"];
                        D.Background = (Brush)Application.Current.Resources["RbxGreen1"];
                        C.Background = (Brush)Application.Current.Resources["RbxGreen1"];
                        B.Background = (Brush)Application.Current.Resources["RbxGreen1"];
                        A.Background = (Brush)Application.Current.Resources["RbxGreen1"];
                    }
                    if (pp > 25)
                    {
                        D.Background = (Brush)Application.Current.Resources["RbxRed2"];
                        C.Background = (Brush)Application.Current.Resources["RbxGreen1"];
                        B.Background = (Brush)Application.Current.Resources["RbxGreen1"];
                        A.Background = (Brush)Application.Current.Resources["RbxGreen1"];
                    }
                    if (pp > 50)
                    {
                        C.Background = (Brush)Application.Current.Resources["RbxRed2"];
                        B.Background = (Brush)Application.Current.Resources["RbxGreen1"];
                        A.Background = (Brush)Application.Current.Resources["RbxGreen1"];
                    }
                    if (pp > 75)
                    {
                        B.Background = (Brush)Application.Current.Resources["RbxRed2"];
                        A.Background = (Brush)Application.Current.Resources["RbxGreen1"];
                    }
                    if (pp == 100)
                    {
                        A.Background = (Brush)Application.Current.Resources["RbxRed2"];
                    }
                    if (favorited)
                    {
                        SetFavoriteButtonState(true);
                    }
                    else
                    {
                        SetFavoriteButtonState(false);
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
        

        private async void Upvote_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {
            if (US.RetrieveSettingBool(UserSettings.LoggedIn) == true)
            {
                S.PlayAudio(Strings.ButtonPressSound);
                Helpers.WebRequest _ = new Helpers.WebRequest();
                var bitmapImage = Upvote.Source as BitmapImage;

                if (bitmapImage != null && bitmapImage.UriSource != null)
                {
                    if (bitmapImage.UriSource.ToString().Contains(Strings.ThumbsUpFilledImage))
                    {

                        string w = await W.SendPOSTRequest(_, Strings.WWWBaseUrl + Strings.PlaceVoteEndpoint + String.Format("?assetId={0}&vote={1}", PlaceID, "null"));

                        JObject __ = JSONParser.StringToJson(w);

                        if (_.Status == 200)
                        {
                            SetVoteState(0);
                            FetchVotes();
                        }

                    }
                    if (bitmapImage.UriSource.ToString().Contains(Strings.ThumbsUpImage))
                    {

                        string w = await W.SendPOSTRequest(_, Strings.WWWBaseUrl + Strings.PlaceVoteEndpoint + String.Format("?assetId={0}&vote={1}", PlaceID, "true"));

                        JObject __ = JSONParser.StringToJson(w);

                        if (_.Status == 200)
                        {
                            SetVoteState(1);
                            FetchVotes();
                        }

                    }
                }
            }
            
        }

        private async void Downvote_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {
            if (US.RetrieveSettingBool(UserSettings.LoggedIn) == true)
            {
                S.PlayAudio(Strings.ButtonPressSound);
                Helpers.WebRequest _ = new Helpers.WebRequest();
                var bitmapImage = Downvote.Source as BitmapImage;

                if (bitmapImage != null && bitmapImage.UriSource != null)
                {
                    if (bitmapImage.UriSource.ToString().Contains(Strings.ThumbsDownFilledImage))
                    {

                        string w = await W.SendPOSTRequest(_, Strings.WWWBaseUrl + Strings.PlaceVoteEndpoint + String.Format("?assetId={0}&vote={1}", PlaceID, "null"));

                        JObject __ = JSONParser.StringToJson(w);


                        if (_.Status == 200)
                        {
                            SetVoteState(0);
                            FetchVotes();
                        }

                    }
                    if (bitmapImage.UriSource.ToString().Contains(Strings.ThumbsDownImage))
                    {

                        string w = await W.SendPOSTRequest(_, Strings.WWWBaseUrl + Strings.PlaceVoteEndpoint + String.Format("?assetId={0}&vote={1}", PlaceID, "false"));

                        JObject __ = JSONParser.StringToJson(w);


                        if (_.Status == 200)
                        {
                            SetVoteState(2);
                            FetchVotes();
                        }

                    }
                }
            }

        }

        public async void FetchThumbnails()
        {
            try
            {
                Helpers.WebRequest _ = new Helpers.WebRequest();
                string w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.ThumbnailsEndpoint + "?placeId=" + PlaceID);

                JObject __ = JSONParser.StringToJson(w);

                bool first = true;
                if (_.Status == 200)
                {
                    foreach (JToken Thumbnail in __["thumbnails"].Children())
                    {
                        
                        PlaceThumbnails.Add(new Thumbnails((string)Thumbnail["Url"], first));
                        first = false;
                        AddThumbnail((string)Thumbnail["Url"]);

                    }
                    if (Thumbs.Children.Count == 2)
                    {
                        Controls.Visibility = Visibility.Collapsed;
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

        public void AddThumbnail(string Uri)
        {
            var _ = new Border();
            Thumbs.Children.Add(_);
            // it enumerates from 0
            //_.Width = 170;
            _.Height = 240;
            ImageBrush __ = new ImageBrush();
            __.ImageSource = new BitmapImage(new Uri(Uri));
            _.Background = __;
            if (Thumbs.Children.Count == 2)
            {
                _.Opacity = 1;
            }
            else
            {
                _.Opacity = 0;
            }
            _.Tag = Thumbs.Children.Count - 1;
        }

        public void ThumbnailTransition(Border b, bool Appear)
        {
            var anim = new DoubleAnimation
            {
                To = Appear ? 1 : 0,
                Duration = TimeSpan.FromMilliseconds(250)
            };
            Storyboard.SetTarget(anim, b);
            Storyboard.SetTargetProperty(anim, new PropertyPath("Opacity"));

            var sb = new Storyboard();
            sb.Children.Add(anim);
            sb.Begin();
        }

        public int NextTag(Border B, bool Forward)
        {
            int current = int.Parse(B.Tag.ToString());

            if (Forward)
            {
                return current + 1 >= Thumbs.Children.Count ? 1 : current + 1;
            }

            return current - 1 < 1 ? Thumbs.Children.Count - 1 : current - 1;
        }

        private void CarouselPrevious_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {
            foreach (Border B in Thumbs.Children)
            {
                if (B.Tag != null && B.Opacity == 1)
                {
                    int target = NextTag(B, false);
                    Border next = Thumbs.Children.OfType<Border>()
                        .FirstOrDefault(x => x.Tag != null && (int)x.Tag == target);

                    if (next != null)
                    {
                        ThumbnailTransition(B, false);
                        ThumbnailTransition(next, true);
                    }
                }
            }
        }

        private void CarouselForward_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {
            foreach (Border B in Thumbs.Children)
            {
                if (B.Tag != null && B.Opacity == 1)
                {
                    int target = NextTag(B, true);
                    Border next = Thumbs.Children.OfType<Border>()
                        .FirstOrDefault(x => x.Tag != null && (int)x.Tag == target);

                    if (next != null)
                    {
                        ThumbnailTransition(B, false);
                        ThumbnailTransition(next, true);
                    }
                }
            }
        }
    }
} 