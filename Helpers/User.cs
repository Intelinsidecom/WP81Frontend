using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WP81Frontend.Helpers
{
    public class AcceptFriendRequestData
    {
        public string targetUserID { get; set; }
        public int invitationID { get; set; }
    }

    public class Feed
    {
        public string Username = "";
        public int Id = 0;
        public string AvatarUri = "";
        public string Message = "";
        // maybe i do add this? i recently learned about dates more
        public DateTime Created;

        public Feed(string U, int UA, string A, string AT = "", DateTime DT = new DateTime())
        {
            Username = U;
            Id = UA;
            AvatarUri = A;
            Message = AT;
            Created = DT;
        }
    }

    public class Friend
    {
        public string Username = "";
        public int UserId = 0;
        public string AvatarUri = "";
        public string AlternateText = "";
        public bool Infriendship;

        public Friend(string U, int UA, string A, string AT = "", bool I = false)
        {
            Username = U;
            UserId = UA;
            AvatarUri = A;
            AlternateText = AT;
            Infriendship = I;
        }
    }

    

    public class User
    {
        // for saving stuff
        WP81Frontend.Helpers.UserSettings Sa = new WP81Frontend.Helpers.UserSettings();
        public string CurrentUsername = "";
        public string CurrentUserCookie = "";
        public string CurrentRobux = "0";
        public string UserId = "1";
        public bool LoggedIn = false;

        public User()
        {
            // add more later
            CurrentUsername = Sa.RetrieveSettingString(UserSettings.CurrentUsername);
            CurrentUserCookie = Sa.RetrieveSettingString(UserSettings.CurrentUserCookie);
            CurrentRobux = Sa.RetrieveSettingString(UserSettings.CurrentRobux);
            UserId = Sa.RetrieveSettingString(UserSettings.UserID);
            LoggedIn = Sa.RetrieveSettingBool(UserSettings.LoggedIn);
        }

        public void LogOutUser()
        {
            Sa.SaveSetting(UserSettings.CurrentUserCookie, "");
            Sa.SaveSetting(UserSettings.CurrentUsername, "");
            Sa.SaveSetting(UserSettings.CurrentRobux, "0");
            Sa.SaveSetting(UserSettings.UserID, "");
            Sa.SaveSetting(UserSettings.LoggedIn, false);
        }
    }
}
