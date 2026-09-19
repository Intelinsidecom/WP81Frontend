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

namespace WP81Frontend
{
    public partial class MainPage : PhoneApplicationPage
    {
        SoundService S = new SoundService();
        UserSettings US = new UserSettings();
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
                MainPivot.Items.Remove(Home);
                MainPivot.Items.Remove(Avatar);
            }
            if (US.RetrieveSettingBool(UserSettings.LoggedIn))
            {
                ApplicationBarIconButton settingsButton =
    new ApplicationBarIconButton(
        new Uri("/Assets/appbtn_search.png", UriKind.Relative))
    {
        Text = "Search Users"
    };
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
    }
}