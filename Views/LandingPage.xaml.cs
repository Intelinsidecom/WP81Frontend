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
using System.ComponentModel;

namespace WP81Frontend.Views
{
    public partial class LandingPage : PhoneApplicationPage
    {
        SoundService S = new SoundService();
        public LandingPage()
        {
            InitializeComponent();
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            UserSettings.TempGuest = true;
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            S.PlayAudio(Strings.ButtonPressSound);
            NavigationService.Navigate(new Uri("/Views/Login.xaml", UriKind.Relative));
        }

        private void Login_Click_1(object sender, RoutedEventArgs e)
        {
            S.PlayAudio(Strings.ButtonPressSound);
            NavigationService.Navigate(new Uri("/Views/Login.xaml", UriKind.Relative));
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            S.PlayAudio(Strings.ButtonPressSound);
            NavigationService.Navigate(new Uri("/Views/SignUp.xaml", UriKind.Relative));
        }

        protected override void OnBackKeyPress(CancelEventArgs e)
        {
            // prevent going to main page, they will appear as a guest but it will just feel wrong doing that.
            e.Cancel = true;
        }
    }
}