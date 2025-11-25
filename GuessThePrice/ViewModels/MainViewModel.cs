using System;
using CommunityToolkit.Mvvm.Input;
using GuessThePrice.Model;
using GuessThePrice.Views;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
namespace GuessThePrice.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private GuessThePriceModel _model;
    private int _minimumprice;
    private int _maximumprice;
    private string _actualprice;
    private int _opponentguess;
    private int _playerguess;
    private string _winnerText; 
    private string _isNextRoundEnabled;

    public int MinPrice
    {
        get
        {
            return _minimumprice;
        }
        set
        {
            _minimumprice = value;
            OnPropertyChanged(nameof(MinPrice));
        }
    }
    public int MaxPrice
    {
        get
        {
            return _maximumprice;
        }
        set
        {
            _maximumprice = value;
            OnPropertyChanged(nameof(MaxPrice));
        }
    }
    public string ActualPrice
    {
        get
        {
            return _actualprice;
        }
        set
        {
            _actualprice = value;
            OnPropertyChanged(nameof(ActualPrice));
        }
    }
    public int OpponentGuess
    {
        get
        {
            return _opponentguess;
        }
        set
        {
            _opponentguess = value;
            OnPropertyChanged(nameof(OpponentGuess));
        }
    }
    public int PlayerGuess
    {
        get
        {
            return _playerguess;
        }
        set
        {
            _playerguess = value;
            OnPropertyChanged(nameof(PlayerGuess));
        }
    }
    public string WinnerText
    {
        get
        {
            return _winnerText;
        }
        set
        {
            _winnerText = value;
            OnPropertyChanged(nameof(WinnerText));
        }
    }
    public string IsNextRoundEnabled
    {
        get { return _isNextRoundEnabled; }
        set
        {
            if (_isNextRoundEnabled != value)
            {
                _isNextRoundEnabled = value;
                OnPropertyChanged(nameof(IsNextRoundEnabled));
            }
        }
    }
    public RelayCommand NextRoundCommand { get; set; }
    public RelayCommand PlayerGuessCommand { get; set; }
    public EventHandler<GuessThePriceEventArgs> GameEnd { get; set; }
    public MainViewModel(GuessThePriceModel model){
        RelayCommand nextRoundCommand = new RelayCommand(_model.NextRound);
        _model.SetUpNextRound += (s, e) =>
        {
            _model = model;
            NextRoundCommand = new RelayCommand(_model.NextRound);
            PlayerGuessCommand = new RelayCommand(() => _model.AfterPlayerGuess(PlayerGuess));
            _model.SetUpNextRound += asd;
            _model.AfterGuess += asd2;
            _model.GameEnd += asd3;
            _model.NextRound();
        };
    }
    public void asd(object s, GuessThePriceEventArgs e)
    {
        _minimumprice = e.Minprice;
        _maximumprice = e.Maxprice;
        _actualprice = e.Actualprice;
        _opponentguess = e.OpponentGuess;
        _winnerText = e.WinnerText;
        IsNextRoundEnabled = "false";
        OnPropertyChanged(nameof(e.Maxprice));
        OnPropertyChanged(nameof(e.Minprice));
        OnPropertyChanged(nameof(e.OpponentGuess));
        OnPropertyChanged(nameof(e.Actualprice));
        OnPropertyChanged(nameof(e.WinnerText));
    }
    public void asd2(object s, GuessThePriceEventArgs e)
    {
        _actualprice = e.Actualprice;
        _winnerText = e.WinnerText;
        OnPropertyChanged(nameof(e.Maxprice));
        OnPropertyChanged(nameof(e.Minprice));
        OnPropertyChanged(nameof(e.OpponentGuess));
        OnPropertyChanged(nameof(e.Actualprice));
        OnPropertyChanged(nameof(e.WinnerText));
        IsNextRoundEnabled = "true";

    }
    public void asd3(object s, EventArgs e)
    {
        if (_model.PlayerPoints > _model.OpponentPoints)
        {
            _winnerText="After 10 rounds you have won with " + _model.PlayerPoints + " points!";
        }
        else if (_model.PlayerPoints < _model.OpponentPoints)
        {
            _winnerText = "After 10 rounds your opponent has won with " + _model.OpponentPoints + " points!"    ;
        }
        else
        {
            _winnerText = "After 10 rounds both player have " + _model.PlayerPoints + " points, so it is a draw!"   ;
        }
    }

}
