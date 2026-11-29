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

namespace WP81Frontend
{
    public partial class MainPage : PhoneApplicationPage
    {
        static Uri uri = new Uri(Strings.AddFriend, UriKind.Relative);
        ImageSource imgSource = new BitmapImage(uri);
        int _angle = 0;
        SoundService S = new SoundService();
        UserSettings US = new UserSettings();
        User U = new User();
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
            // insert games
            FillUpGameSections(Featured,9);
            FillUpGameSections(Popular,9);
            FillUpGameSections(RecentlyPlayed, 9);
            FillUpGameSections(Featured1, 9);
            FillUpGameSections(TopRated,9);
            PopulateFriends();
            PopulateFeed();
            for (int i = 0; i < 200; i++)
            {
                CreateFriendBox(MyFriends);
            }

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
                    new ApplicationBarIconButton(new Uri("/Assets/appbtn_search.png", UriKind.Relative))
                {
                    Text = "Search Users"
                };
                ApplicationBar.Buttons.Add(settingsButton);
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

        void PopulateFeed()
        {
            for (int i = 0; i < 8; i++)
            {
                AddFeed();
            }
        }
        void PopulateFriends()
        {
            for (int i = 0; i < 8; i++)
            {
                AddAFriend();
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
            NavigationService.Navigate(new Uri("/Views/Games.xaml?Type=" + obj.Tag, UriKind.Relative));
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }
        // i dont know how to use templates
        public void AddAFriend()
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
            __.CornerRadius = new CornerRadius(100);
            __.Background = (Brush)Application.Current.Resources["RbxGreen1"];
            __.Height = 105;
            Border ___ = new Border();
            __.Child = ___;
            ___.Width = 20;
            ___.Height = 20;
            ___.Background = (Brush)Application.Current.Resources["RbxGreen3"];
            ___.CornerRadius = new CornerRadius(100);
            ___.Margin = new Thickness(75, 75, 0, 0);
            TextBlock ____ = new TextBlock();
            _.Children.Add(____);
            ____.Text = "NDS";
            ____.HorizontalAlignment = HorizontalAlignment.Center;
            ____.VerticalAlignment = VerticalAlignment.Top;
            ____.Margin = new Thickness(0, -10, 0, 0);
            ____.SetValue(Grid.RowProperty, 1);
        }

        public void AddFeed()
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
            __.Background = (Brush)Application.Current.Resources["RbxGreen1"];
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
            ____.Margin = new Thickness(15,0,0,0);
            ____.Text = "Intel";
            TextBlock _____ = new TextBlock();
            ___.Children.Add(_____);
            _____.SetValue(Grid.RowProperty, 1);
            _____.VerticalAlignment = VerticalAlignment.Top;
            _____.HorizontalAlignment = HorizontalAlignment.Left;
            _____.Margin = new Thickness(30, 0, 0, 0);
            _____.TextWrapping = TextWrapping.Wrap;
            _____.Text = " Hello Everyone";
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

        public void CreateFriendBox(StackPanel stack)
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
            __.Background = (Brush)Application.Current.Resources["RbxGreen1"];
            __.CornerRadius = new CornerRadius(100);
            __.Width = 115;
            _.Children.Add(__);
            TextBlock ___ = new TextBlock();
            ___.Text = "Intel";
            ___.Margin = new Thickness(20, 10, 0, 0);
            ___.FontSize = 30;
            ___.TextWrapping = TextWrapping.Wrap;
            _.Children.Add(___);
            ___.SetValue(Grid.ColumnProperty, 1);
            Image ____ = new Image();
            ____.MouseLeftButtonDown += AddFriend_MouseLeftButtonDown;
            ____.LostMouseCapture += AddFriend_LostMouseCapture;
            ____.MouseLeftButtonUp += AddFriend_LostMouseCapture;
            _.Children.Add(____);
            ____.SetValue(Grid.ColumnProperty, 2);
            ____.Height = 50;

            ____.Source = imgSource;

        }
    }
}