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

        public static string WebErrorMessageIdentifier
        {
            get
            {
                return "5N5DFG87D7BJSV67GGBMS";
            }
        }

        public static string BaseUrl
        {
            get
            {
                return "freblx.com";
            }
        }

        public static string WWWBaseUrl
        {
            get
            {
                return HttpsString + "www." + BaseUrl;
            }
        }

        public static string ApiBaseUrl
        {
            get
            {
                return HttpsString + "api." + BaseUrl;
            }
        }

        public static string HttpsString
        {
            get
            {
                return "https://";
            }
        }

        public static string HttpString
        {
            get
            {
                return "http://";
            }
        }

        public static string ApiLoginEndpoint
        {
            get
            {
                return "/login/v1";
            }
        }

        public static string UsernameValidateEndpoint
        {
            get
            {
                return "/signup/is-username-valid";
            }
        }

        public static string PasswordValidateEndpoint
        {
            get
            {
                return "/signup/is-password-valid";
            }
        }

        public static string SignUpEndpoint
        {
            get
            {
                return "/signup/v1";
            }
        }

        public static string BalanceEndpoint
        {
            get
            {
                return "/my/balance";
            }
        }

        public static string UserInfoEndpoint
        {
            get
            {
                return "/users/account-info";
            }
        }

        public static string AvatarEndpoint
        {
            get
            {
                return "/Thumbs/Avatar.ashx";
            }
        }

        public static string HeadshotEndpoint
        {
            get
            {
                return "/headshot-thumbnail/image";
            }
        }

        public static string FriendsEndpoint
        {
            get
            {
                return "/friends/json";
            }
        }

        public static string RecentlyVisitedEndpoint
        {
            get
            {
                return "/home/recently-visited-places";
            }
        }

        public static string FavoriteGamesEndpoint
        {
            get
            {
                return "/user/favorites/places";
            }
        }

        // never existed on official roblox
        public static string MyFeedEndpoint
        {
            get
            {
                return "/user/feed";
            }
        }

        public static string SetStatusEndpoint
        {
            get
            {
                return "/home/updatestatus";
            }
        }

        public static string SortsEndpoint
        {
            get
            {
                return "/games/default-sorts";
            }
        }

        public static string GameListEndpoint
        {
            get
            {
                return "/games/list-json";
            }
        }

        public static string AssetThumbnailEndpoint
        {
            get
            {
                return "/Thumbs/Asset.ashx";
            }
        }

        public static string PlaceDetailEndpoint
        {
            get
            {
                return "/places/api-get-details";
            }
        }

        public static string PlaceVoteEndpoint
        {
            get
            {
                return "/voting/vote";
            }
        }

        public static string FavoriteToggleEndpoint
        {
            get
            {
                return "/favorite/toggle";
            }
        }

        public static string ThumbsDownImage
        {
            get
            {
                return "/Assets/ThumbsDown.png";
            }
        }

        public static string ThumbsDownFilledImage
        {
            get
            {
                return "/Assets/ThumbsDownFilled.png";
            }
        }

        public static string ThumbsUpImage
        {
            get
            {
                return "/Assets/ThumbsUp.png";
            }
        }

        public static string ThumbsUpFilledImage
        {
            get
            {
                return "/Assets/ThumbsUpFilled.png";
            }
        }

        public static string ThumbnailsEndpoint
        {
            get
            {
                return "/thumbnail/place-thumbnails";
            }
        }

        public static string WebsiteFriendsEndpoint
        {
            get
            {
                return "/users/friends/list-json";
            }
        }

        public static string AcceptFriendRequestEndpoint
        {
            get
            {
                return "/api/friends/acceptfriendrequest";
            }
        }

        public static string DeclineFriendRequestEndpoint
        {
            get
            {
                return "/api/friends/declinefriendrequest";
            }
        }

        public static string RecentlyPlayed
        {
            get
            {
                return "Recently Played";
            }
        }

        public static string FavoriteGames
        {
            get
            {
                return "Favorited";
            }
        }

        public static string UserSearchEndpoint
        {
            get
            {
                return "/search/users/search";
            }
        }

        public static string UserFriendshipEndpoint
        {
            get
            {
                return "/search/users/relation-and-presence";
            }
        }

        public static string FriendUserEndpoint
        {
            get
            {
                return "/search/users/add-friend";
            }
        }

    }
}
