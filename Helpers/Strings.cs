using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WP81Frontend.Helpers
{
    public static class Strings
    {
        public static string SwipeSound
        {
            get
            {
                return "Assets/Music/ScreenChange.wav";
            }
            set
            {
                SwipeSound = value;
            }
        }

        public static string ButtonPressSound
        {
            get
            {
                return "Assets/Music/ButtonPress.wav";
            }
            set
            {
                ButtonPressSound = value;
            }
        }

        public static string OverlayOpenSound
        {
            get
            {
                return "Assets/Music/OverlayOpen.wav";
            }
            set
            {
                ButtonPressSound = value;
            }
        }

        public static string Featured
        {
            get
            {
                return "Featured";
            }
        }

        public static string Popular
        {
            get
            {
                return "Popular";
            }
        }

        public static string TopRated
        {
            get
            {
                return "Top Rated";
            }
        }

        public static string BackImage
        {
            get
            {
                return "/Assets/appbtn_back.png";
            }
        }

        public static string BackImageHold
        {
            get
            {
                return "/Assets/appbtn_back_hold.png";
            }
        }

        public static string ForwardImage
        {
            get
            {
                return "/Assets/appbtn_forward.png";
            }
        }

        public static string ForwardImageHold
        {
            get
            {
                return "/Assets/appbtn_forward_hold.png";
            }
        }

        public static string FavoriteImage
        {
            get
            {
                return "/Assets/favorite.png";
            }
        }

        public static string FavoritedImage
        {
            get
            {
                return "/Assets/favorited.png";
            }
        }

        public static string SearchImage
        {
            get
            {
                return "/Assets/icon_search_white.png";
            }
        }

        public static string SearchImageBlack
        {
            get
            {
                return "/Assets/icon_search_black.png";
            }
        }

        public static string AddFriend
        {
            get
            {
                return "/Assets/ic-add.png";
            }
        }

        public static string AddFriendHold
        {
            get
            {
                return "/Assets/ic-add-down.png";
            }
        }
    }
}
