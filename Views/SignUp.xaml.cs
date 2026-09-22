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
    public partial class SignUp : PhoneApplicationPage
    {
        SoundService S = new SoundService();
        public SignUp()
        {
            InitializeComponent();
            // for errors
            Status.Foreground = (SolidColorBrush)Application.Current.Resources["RbxRed1"];
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                S.PlayAudio(Strings.ButtonPressSound);
            NavigationService.GoBack();
        }
    }
}