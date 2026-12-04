using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WP81Frontend.Helpers
{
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

    public class Games
    {

    }
}
