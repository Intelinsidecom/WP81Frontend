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
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.Threading.Tasks;

namespace WP81Frontend.Views
{
    public partial class Login : PhoneApplicationPage
    {
        WebService W = new WebService();
        SoundService S = new SoundService();
        UserSettings U = new UserSettings();
        public Login()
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

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            S.PlayAudio(Strings.ButtonPressSound);
            HandleLogInError(true);
            try
            {
                // if not temp guest false, user would need to restart the app to be able to use it.
                // someone investigate why is it true anyways?
                Helpers.WebRequest _ = new Helpers.WebRequest();
                //_.Headers[0] = "username: " + UsernameBox.Text;
                //_.Headers[1] = "password: " + PasswordBox.Password;
                //string w = "";
                string w = await W.SendPOSTRequest(_, Strings.ApiBaseUrl + Strings.ApiLoginEndpoint + String.Format("?username={0}&password={1}", UsernameBox.Text, PasswordBox.Password), true);
                if (!w.Contains(Strings.WebErrorMessageIdentifier) || String.IsNullOrEmpty(w))
                {
                    JObject __ = JSONParser.StringToJson(w);
                    if (!String.IsNullOrEmpty((string)__["userId"]))
                    {
                        U.SaveSetting(UserSettings.LoggedIn, true);
                        U.SaveSetting(UserSettings.UserID, (string)__["userId"]);
                        UserSettings.TempGuest = false;
                        NavigationService.Navigate(new Uri("/MainPage.xaml", UriKind.Relative));
                    }
                    else
                    {
                        HandleLogInError(false);
                    }
                }
                
            }
            catch(Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }

        }

        public void HandleLogInError(bool wanttologinagain, string Reason = "")
        {
            if (wanttologinagain == false)
            {
                Status.Text = "An Error Occurred and Log In Failed. Please Review Entered Credentials and try again.";
            }
            else
            {
                Status.Text = "";
            }
        }
    }
}