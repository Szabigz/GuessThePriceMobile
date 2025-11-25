using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessThePrice.Views
{
    internal class GuessThePriceEventArgs
    {
        public int Minprice { get; set; }
        public int Maxprice { get; set; }
        public string Actualprice { get; set; }
        public int OpponentGuess { get; set; }
        public int PlayerGuess { get; set; }
        public string WinnerText { get; set; }

        public GuessThePriceEventArgs(int minprice, int maxprice, string actualprice, int opponentguess, int playerguess, string winner)
        {
            Minprice = minprice;
            Maxprice = maxprice;
            Actualprice = actualprice;
            OpponentGuess = opponentguess;
            PlayerGuess = playerguess;
            WinnerText = winner;

        }
    }
}
