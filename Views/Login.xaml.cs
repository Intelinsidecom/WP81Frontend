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
using WP81Frontend.Helpers;

namespace WP81Frontend.Views
{
    public partial class Login : PhoneApplicationPage
    {
        SoundService S = new SoundService();
        UserSettings U = new UserSettings();
        public Login()
        {
            InitializeComponent();
            UsernameBox.Text = "Username";
            UsernameBox.Foreground = new SolidColorBrush(Colors.Gray);
            // for errors
            Status.Foreground = (SolidColorBrush)Application.Current.Resources["RbxRed1"];
        }

        private void UsernameBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (UsernameBox.Text == "Username")
            {
                UsernameBox.Text = "";
                UsernameBox.Foreground = new SolidColorBrush(Colors.Black);
            }
        }

        private void UsernameBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameBox.Text))
            {
                UsernameBox.Text = "Username";
                UsernameBox.Foreground = new SolidColorBrush(Colors.Gray);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                S.PlayAudio(Strings.ButtonPressSound);
                NavigationService.GoBack();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // if not temp guest false, user would need to restart the app to be able to use it.
            // someone investigate why is it true anyways?
            U.SaveSetting(UserSettings.LoggedIn, true);
            UserSettings.TempGuest = false;
            NavigationService.Navigate(new Uri("/MainPage.xaml", UriKind.Relative));
        }
    }
}