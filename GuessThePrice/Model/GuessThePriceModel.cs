using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GuessThePrice.Views;

namespace GuessThePrice.Model
{
    internal class GuessThePriceModel
    {
        public int minprice;
        public int maxprice;
        public string actualprice;
        private Random _random = new Random();

        private int _opponentguess;
        private int _playerguess;
        private string _winnerText;
        private int _playerPoints;
        private int _opPoints;
        private int _rounds;

        public event EventHandler<GuessThePriceEventArgs> SetUpNextRound;
        public event EventHandler<GuessThePriceEventArgs> AfterGuess;
        public event EventHandler GameEnd;

        public int PlayerPoints
        {
            get { return _playerPoints; }
        }
        public int OpponentPoints
        {
            get { return _opPoints; }
        }
        public GuessThePriceModel()
        {
            _random = new Random();
            _playerPoints = 0;
            _opPoints = 0;
            _rounds = 1;
        }
        public void NextRound()
        {
            minprice = _random.Next(1, 201);
            maxprice = _random.Next(900, 1200);
            actualprice = _random.Next(minprice, maxprice).ToString();
            _opponentguess = _random.Next(minprice,maxprice);
            _playerguess = 0;
            SetUpNextRound?.Invoke(this, new GuessThePriceEventArgs(minprice, maxprice, actualprice, _opponentguess, _playerguess, _winnerText));
        }

        public void AfterPlayerGuess(int tipp)
        {
            tipp = _random.Next(minprice, maxprice);
            if ((tipp < Convert.ToInt32(actualprice)) && (_opponentguess < Convert.ToInt32(actualprice)))
            {
                if ((Convert.ToInt32(actualprice) - tipp) > ((Convert.ToInt32(actualprice) - _opponentguess)))
                {
                    AfterGuess?.Invoke(this, new GuessThePriceEventArgs(minprice, maxprice, actualprice, _opponentguess, _playerguess,"Player Won this round!"));
                    _playerguess++;
                }
                else if ((Convert.ToInt32(actualprice) - tipp) < ((Convert.ToInt32(actualprice) - _opponentguess)))
                {
                    AfterGuess?.Invoke(this, new GuessThePriceEventArgs(minprice, maxprice, actualprice, _opponentguess, _playerguess, "Opponent Won this round!"));
                    _opponentguess++;
                }
                else
                {
                    AfterGuess?.Invoke(this, new GuessThePriceEventArgs(minprice, maxprice, actualprice, _opponentguess, _playerguess, "It's a tie!"));
                }
            }
            else if (tipp < Convert.ToInt32(actualprice) && _opponentguess > Convert.ToInt32(actualprice))
            {
                AfterGuess?.Invoke(this, new GuessThePriceEventArgs(minprice, maxprice, actualprice, _opponentguess, _playerguess, "Player Won this round!"));
                _playerguess++;
            }

            else if (tipp > Convert.ToInt32(actualprice) && _opponentguess < Convert.ToInt32(actualprice))
            {
                AfterGuess?.Invoke(this, new GuessThePriceEventArgs(minprice, maxprice, actualprice, _opponentguess, _playerguess, "Opponent Won this round!"));
                _opponentguess++;
            }
            else if (tipp > Convert.ToInt32(actualprice) && _opponentguess > Convert.ToInt32(actualprice))
            {
                AfterGuess?.Invoke(this, new GuessThePriceEventArgs(minprice, maxprice, actualprice, _opponentguess, _playerguess, "Both players went over!"));
            }
            if (_rounds == 10)
            {
                GameEnd.Invoke(this, new EventArgs());
            }
        }

    }
}
