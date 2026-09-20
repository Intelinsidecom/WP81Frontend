using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WP81Frontend.Helpers
{
    public class User
    {
        // for saving stuff
        WP81Frontend.Helpers.UserSettings Sa = new WP81Frontend.Helpers.UserSettings();
        public string CurrentUsername = "";
        public string CurrentUserCookie = "";
        public bool LoggedIn = false;

        public User()
        {
            // add more later
            CurrentUsername = Sa.RetrieveSettingString(UserSettings.CurrentUsername);
            CurrentUserCookie = Sa.RetrieveSettingString(UserSettings.CurrentUserCookie);
            LoggedIn = Sa.RetrieveSettingBool(UserSettings.LoggedIn);
        }

        public void LogOutUser()
        {
            Sa.SaveSetting(UserSettings.CurrentUserCookie, "");
            Sa.SaveSetting(UserSettings.CurrentUsername, "");
            Sa.SaveSetting(UserSettings.LoggedIn, false);
        }
    }
}
