using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.IsolatedStorage;
using System.Diagnostics;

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
                return "username";
            }
        }
        public static string CurrentRobux
        {
            get
            {
                return "robux";
            }
        }
        public static string CurrentUserCookie
        {
            get
            {
                return "cookie";
            }
        }

        public static string UserID
        {
            get
            {
                return "userId";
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
            try
            {
                if (settings.TryGetValue(setting, out settingvalue))
                {
                    return settingvalue;
                }
            }
            catch (Exception EX)
            {
                Debug.WriteLine(EX.Message);
            }
            return string.Empty;
        }

        public int RetrieveSettingInt(string setting)
        {
            if (settings.TryGetValue(setting, out settingvalue))
            {
                return int.Parse(settingvalue);
            }
            return 0;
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
