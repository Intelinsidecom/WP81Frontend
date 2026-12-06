using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WP81Frontend.Helpers
{
    public class Thumbnails
    {
        public string Uri;
        public bool active;

        public Thumbnails(string U, bool A)
        {
            Uri = U;
            active = A;
        }
    }

    public class Game
    {
        public string Name = "";
        public string Url = "";
        public int gameId = 0;

        public Game(string N, string U, int G)
        {
            Name = N;
            Url = U;
            gameId = G;
        }
    }

    public class Sort
    {
        public int ID;
        public string Name;

        public Sort(int I, string N)
        {
            ID = I;
            Name = N;
        }
    }

    public class GamesClass
    {
        WebService W = new WebService();
        public async Task<List<Sort>> Sorts()
        {
            try
            {
                Helpers.WebRequest _ = new Helpers.WebRequest();
                string w = await W.SendGETRequest(_, Strings.WWWBaseUrl + Strings.SortsEndpoint);
            
                JArray __ = JArray.Parse(w);
                //Debug.WriteLine(__.Children());
                List<Sort> Sort = new List<Sort>();
                foreach (JToken Sort1 in __.Children())
                {
                    Sort.Add(new Sort((int)Sort1["Id"], (string)Sort1["Name"]));
                }

            return Sort;
            }
            catch (Exception Ex)
            {
                Debug.WriteLine(Ex.Message);
                return null;
            }
        }

        public static int CalculateVotePercentage(int Updoots, int Downdoots)
        {
            var PercentageMultiplier = 100 / (Updoots + Downdoots);
            return PercentageMultiplier * Downdoots;

        }

    }
}
