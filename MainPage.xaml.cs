using System;
using System.Net;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Shell;
using WP81Frontend.Helpers;
using System.ComponentModel;

namespace WP81Frontend
{
    public partial class MainPage : PhoneApplicationPage
    {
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
    }
}