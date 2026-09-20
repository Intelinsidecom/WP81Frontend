using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace WP81Frontend.Helpers
{
    public class HttpService
    {
        string baseUrl;
        CookieContainer jar = new CookieContainer();

        // for when output is full
        public bool logs = true;

        public HttpService(string url)
        {
            baseUrl = url.TrimEnd('/');
        }

        void log(string s)
        {
            if (logs)
                Debug.WriteLine("[http] " + s);
        }

        string full(string path)
        {
            if (path.StartsWith("http"))
                return path;
            return baseUrl + path;
        }

        // getting stuff
        public Task<string> Get(string path)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(full(path));
            req.Method = "get";
            req.CookieContainer = jar;
            log("-> get " + full(path));
            return readIt(req);
        }

        // for posting
        public Task<string> Post(string path, string stuff, string contentType)
        {
            if (stuff == null)
                stuff = "";
            if (contentType == null || contentType == "")
                contentType = "application/x-www-form-urlencoded";

            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(full(path));
            req.Method = "post";
            req.ContentType = contentType;
            req.CookieContainer = jar;
            log("-> post " + full(path) + " (" + stuff.Length + " chars)");

            byte[] data = Encoding.UTF8.GetBytes(stuff);
            TaskCompletionSource<string> done = new TaskCompletionSource<string>();

            req.BeginGetRequestStream(delegate(IAsyncResult ar)
            {
                try
                {
                    Stream s = req.EndGetRequestStream(ar);
                    using (s)
                    {
                        if (data.Length > 0)
                            s.Write(data, 0, data.Length);
                    }
                    readIt(req).ContinueWith(delegate(Task<string> t)
                    {
                        if (t.IsFaulted)
                            done.TrySetException(t.Exception.InnerExceptions);
                        else if (t.IsCanceled)
                            done.TrySetCanceled();
                        else
                            done.TrySetResult(t.Result);
                    });
                }
                catch (Exception ex)
                {
                    log("post died " + ex.Message);
                    done.TrySetException(ex);
                }
            }, null);

            return done.Task;
        }

        // grab a cookie we picked up earlier if we dont have it
        public string ReadCookie(string name)
        {
            try
            {
                CookieCollection all = jar.GetCookies(new Uri(baseUrl));
                foreach (Cookie c in all)
                {
                    if (c.Name == name)
                        return c.Value;
                }
            }
            catch (Exception ex)
            {
                log("cookie died: " + ex.Message);
            }
            return "";
        }

        // quick yes or no if the site answers at all
        public async Task<bool> CheckConnection()
        {
            log("poking " + baseUrl + "...");
            try
            {
                string body = await Get("/");
                log("site lives (" + (body == null ? 0 : body.Length) + " chars)");
                return true;
            }
            catch (Exception ex)
            {
                log("site died: " + ex.Message);
                return false;
            }
        }

        Task<string> readIt(HttpWebRequest req)
        {
            log("waiting for " + req.RequestUri);
            TaskCompletionSource<string> done = new TaskCompletionSource<string>();

            req.BeginGetResponse(delegate(IAsyncResult ar)
            {
                try
                {
                    HttpWebResponse res = (HttpWebResponse)req.EndGetResponse(ar);
                    using (res)
                    {
                        using (Stream s = res.GetResponseStream())
                        {
                            using (StreamReader r = new StreamReader(s, Encoding.UTF8))
                            {
                                string body = r.ReadToEnd();
                                log("<-- " + (int)res.StatusCode + " " + req.RequestUri + " (" + body.Length + " chars)");
                                done.TrySetResult(body);
                            }
                        }
                    }
                }
                catch (WebException ex)
                {
                    // server still talked dump what it said
                    try
                    {
                        HttpWebResponse err = ex.Response as HttpWebResponse;
                        if (err != null)
                        {
                            using (err)
                            {
                                using (Stream s = err.GetResponseStream())
                                {
                                    using (StreamReader r = new StreamReader(s, Encoding.UTF8))
                                    {
                                        log("<- died " + req.RequestUri + ": " + (int)err.StatusCode + " " + r.ReadToEnd());
                                    }
                                }
                            }
                        }
                        else
                        {
                            log("<- dieded " + req.RequestUri + ": " + ex.Message);
                        }
                    }
                    catch
                    {
                        log("<- died " + req.RequestUri + ": " + ex.Message);
                    }
                    done.TrySetException(ex);
                }
                catch (Exception ex)
                {
                    log("<- died " + req.RequestUri + ": " + ex.Message);
                    done.TrySetException(ex);
                }
            }, null);

            return done.Task;
        }
    }
}
