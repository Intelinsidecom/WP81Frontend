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
using System.Diagnostics;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;

namespace WP81Frontend.Views
{
    public partial class SignUp : PhoneApplicationPage
    {
        SoundService S = new SoundService();
        WebService W = new WebService();
        UserSettings U = new UserSettings();
        Regex r = new Regex("^[A-Z0-9_ ]$");
        public SignUp()
        {
            InitializeComponent();
            // for errors
            Status.Foreground = (SolidColorBrush)Application.Current.Resources["RbxRed1"];
            SelectedDate.ValueChanged += SelectedDate_ValueChanged;
            UsernameBox.TextChanged += ValidateUsername;
            PasswordBox.PasswordChanged += ValidatePassword;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                S.PlayAudio(Strings.ButtonPressSound);
            NavigationService.GoBack();
        }

        private void SelectedDate_ValueChanged(
    object sender,
    DateTimeValueChangedEventArgs e)
        {
            GetSelectedDate();
        }



        public DateTime GetSelectedDate()
        {
            var _ = (DateTime)SelectedDate.Value;
            _ = _.Date;
            Debug.WriteLine(_.ToString("yyyy MM dd"));
            return _;
        }

        public string GetGenderSelection()
        {
            if ((bool)Male.IsChecked)
            {
                return "Male";
            }
            if ((bool)Female.IsChecked)
            {
                return "Female";
            }
            return "unknown";
        }

        private async void SignUp_Click(object sender, RoutedEventArgs e)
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
                _.data = String.Format("username={0}&password={1}&birthday={2}&gender={3}", UsernameBox.Text, PasswordBox.Password, GetSelectedDate().ToString("yyyy MM dd"), GetGenderSelection());
                string w = await W.SendPOSTRequest(_, Strings.ApiBaseUrl + Strings.SignUpEndpoint, true);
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
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                HandleLogInError(false);
            }

        }

        public async void ValidateUsername(object sender, RoutedEventArgs e)
        {
            Status.Text = "";
            try
            {
                Helpers.WebRequest _ = new Helpers.WebRequest();
                string user = UsernameBox.Text;
                // check manually before pinging
                if (String.IsNullOrEmpty(user))
                {
                    UsernameBox.BorderBrush = (SolidColorBrush)Application.Current.Resources["Red"];
                    Status.Text = "Please Enter a Username";
                }
                if (user.Length < 3 || user.Length > 20)
                {
                    UsernameBox.BorderBrush = (SolidColorBrush)Application.Current.Resources["Red"];
                    Status.Text = "Names must be 3 to 20 Characters Long";
                    return;
                }

                //if (r.IsMatch(user))
                if (user.Any(c => !char.IsLetterOrDigit(c) && c != '_'))
                {
                    UsernameBox.BorderBrush = (SolidColorBrush)Application.Current.Resources["Red"];
                    Status.Text = "Only a-z, A-Z, 0-9, and _ are allowed in Usernames";
                    return;
                }


                string w = await W.SendGETRequest(_, Strings.ApiBaseUrl + Strings.UsernameValidateEndpoint + String.Format("?username={0}", user));
                // ensure isValid = true
                Debug.WriteLine(w);
                JObject __ = JSONParser.StringToJson(w);
                bool isValid = bool.Parse((string)__["IsValid"]);
                if (isValid)
                {
                    UsernameBox.BorderBrush = (SolidColorBrush)Application.Current.Resources["Green"];
                }
                else
                {
                    UsernameBox.BorderBrush = (SolidColorBrush)Application.Current.Resources["Red"];
                    UsernameBox.Text = "Username is already taken. Choose another one.";
                }
            }
            catch(Exception ex)
            {
                Debug.WriteLine(ex.Message);
                HandleLogInError(false);
            }

        }

        public async void ValidatePassword(object sender, RoutedEventArgs e)
        {
            Status.Text = "";
            try
            {
                Helpers.WebRequest _ = new Helpers.WebRequest();
                string user = PasswordBox.Password;
                // check manually before pinging
                if (String.IsNullOrEmpty(user))
                {
                    PasswordBox.BorderBrush = (SolidColorBrush)Application.Current.Resources["Red"];
                    Status.Text = "Please Enter a Username";
                }
                if (user.Length < 8)
                {
                    PasswordBox.BorderBrush = (SolidColorBrush)Application.Current.Resources["Red"];
                    Status.Text = "Password must be atleast 8 characters long.";
                    return;
                }

                //if (r.IsMatch(user))
                /*if (user.Any(c => !char.IsLetterOrDigit(c) && c != '_'))
                {
                    PasswordBox.BorderBrush = (SolidColorBrush)Application.Current.Resources["Red"];
                    Status.Text = "Only a-z, A-Z, 0-9, and _ are allowed in Usernames";
                    return;
                }*/


                string w = await W.SendGETRequest(_, Strings.ApiBaseUrl + Strings.PasswordValidateEndpoint + String.Format("?username={0}&password={1}", UsernameBox.Text, user));
                // ensure isValid = true
                Debug.WriteLine(w);
                JObject __ = JSONParser.StringToJson(w);
                bool isValid = bool.Parse((string)__["IsValid"]);
                if (isValid)
                {
                    UsernameBox.BorderBrush = (SolidColorBrush)Application.Current.Resources["Green"];
                }
                else
                {
                    UsernameBox.BorderBrush = (SolidColorBrush)Application.Current.Resources["Red"];
                    UsernameBox.Text = "Invalid Password.";
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                HandleLogInError(false);
            }

        }

        public void HandleLogInError(bool wanttologinagain, string Reason = "")
        {
            if (wanttologinagain == false)
            {
                Status.Text = "An Error Occurred and Sign Up Failed. Please try again later.";
            }
            else
            {
                Status.Text = "";
            }
        }
    }
}