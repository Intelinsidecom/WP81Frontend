using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Web.Http;
using Windows.Storage.Streams;
using Windows.Web.Http.Headers;
using Windows.Web.Http.Filters;

namespace WP81Frontend.Helpers
{
    public class WebService
    {
        public async Task<string> SendGETRequest(WebRequest a, string url, bool login = false)
        {
            var filter = new HttpBaseProtocolFilter();
            filter.CacheControl.ReadBehavior = HttpCacheReadBehavior.MostRecent;
            filter.CacheControl.WriteBehavior = HttpCacheWriteBehavior.NoCache;
            var message = new HttpRequestMessage(HttpMethod.Get, new Uri(url));
            UserSettings U = new UserSettings();
            if (!String.IsNullOrEmpty(U.RetrieveSettingString(UserSettings.CurrentUserCookie)))
            {
                message.Headers.Add("Cookie", ".ROBLOSECURITY=" + U.RetrieveSettingString(UserSettings.CurrentUserCookie));
            }
            foreach (string header in a.Headers)
            {
                message.Headers.Accept.TryParseAdd(header);
            }
            message.Content = new HttpStringContent(
               a.data,
                Windows.Storage.Streams.UnicodeEncoding.Utf8, "application/json");
            var client = new HttpClient(filter);

            var result = await client.GetAsync(new Uri(url));

            if (!result.IsSuccessStatusCode)
            {
                // update to specify actual web error reason
                return Strings.WebErrorMessageIdentifier;
            }
            HttpCookieCollection cookies = filter.CookieManager.GetCookies(new Uri(url));
            if (login)
            {
                foreach (HttpCookie cookie in cookies)
                {
                    if (cookie.Name.Contains("ROBLOSECURITY"))
                    {
                        U.SaveSetting(UserSettings.CurrentUserCookie, cookie.Value);
                    }
                    System.Diagnostics.Debug.WriteLine(
                        cookie.Name + "=" + cookie.Value);
                }
            }

            // Get ids from result
            a.Status = (int)result.StatusCode;
            return (await result.Content.ReadAsStringAsync());
        }

        public async Task<string> SendPOSTRequest(WebRequest a, string url, bool login = false, string ContentType = "application/json")
        {
            var filter = new HttpBaseProtocolFilter();
            filter.CacheControl.ReadBehavior = HttpCacheReadBehavior.MostRecent;
            filter.CacheControl.WriteBehavior = HttpCacheWriteBehavior.NoCache;
            UserSettings U = new UserSettings();
            
            
            var client = new HttpClient(filter);
            if (!String.IsNullOrEmpty(U.RetrieveSettingString(UserSettings.CurrentUserCookie)))
            {
                client.DefaultRequestHeaders.TryAppendWithoutValidation("Cookie", ".ROBLOSECURITY=" + U.RetrieveSettingString(UserSettings.CurrentUserCookie));
            }
            foreach (string header in a.Headers)
            {
                client.DefaultRequestHeaders.TryAppendWithoutValidation(header, "");
            }
            var result = await client.PostAsync(new Uri(url), new HttpStringContent(
               a.data,
                Windows.Storage.Streams.UnicodeEncoding.Utf8, ContentType));

            if (!result.IsSuccessStatusCode)
            {
                // update to specify actual web error reason
                return Strings.WebErrorMessageIdentifier;
            }
            HttpCookieCollection cookies = filter.CookieManager.GetCookies(new Uri(url));
            if (login)
            {
                foreach (HttpCookie cookie in cookies)
                {
                    if (cookie.Name.Contains("ROBLOSECURITY"))
                    {
                        U.SaveSetting(UserSettings.CurrentUserCookie, cookie.Value);
                    }
                    System.Diagnostics.Debug.WriteLine(
                        cookie.Name + "=" + cookie.Value);
                }
            }

            // Get ids from result
            a.Status = (int)result.StatusCode;
            return (await result.Content.ReadAsStringAsync());
        }
    }

    public class WebRequest
    {
        public string data = "";
        public string[] Headers = new string[] {"",""};
        public string cookie = UserSettings.CurrentUserCookie;
        public int Status;

    }
}
