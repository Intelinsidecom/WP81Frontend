using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.IsolatedStorage;

namespace WP81Frontend.Helpers
{
    public class UserSettings
    {
        // define all garbage here
        public static bool TempGuest = false;
        public static string LoggedIn
        {
            get
            {
                return "LoggedIn";
            }
        }
        public static string CurrentUsername
        {
            get
            {
                return "LoggedIn";
            }
        }
        public static string CurrentUserCookie
        {
            get
            {
                return "LoggedIn";
            }
        }

        private string settingvalue;
        private bool settingvaluebool;
        IsolatedStorageSettings settings = IsolatedStorageSettings.ApplicationSettings;
        public void SaveSetting(string setting, object value)
        {
            settings[setting] = value;
            settings.Save();
        }

        public string RetrieveSettingString(string setting)
        {
            if (settings.TryGetValue(setting, out settingvalue))
            {
                return settingvalue;
            }
            return string.Empty;
        }

        public bool RetrieveSettingBool(string setting)
        {
            if (settings.TryGetValue(setting, out settingvaluebool))
            {
                return settingvaluebool;
            }
            return false;
        }
    }
}
