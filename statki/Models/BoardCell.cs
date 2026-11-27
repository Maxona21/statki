using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace statki.Models
{
    public class BoardCell : INotifyPropertyChanged
    {
        private bool _hasShip;
        private CellState _state;

        public int Row { get; set; }
        public int Column { get; set; }

        public bool HasShip
        {
            get => _hasShip;
            set
            {
                if (_hasShip != value)
                {
                    _hasShip = value;
                    OnPropertyChanged();
                }
            }
        }

        public CellState State
        {
            get => _state;
            set
            {
                if (_state != value)
                {
                    _state = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DisplayColor
        {
            get
            {
                return State switch
                {
                    CellState.Hidden => "#E0E0E0",
                    CellState.Hit => "#FF0000",
                    CellState.Miss => "#0000FF",
                    _ => "#E0E0E0"
                };
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            if (name == nameof(State))
            {
                OnPropertyChanged(nameof(DisplayColor));
            }
        }
    }

    public enum CellState
    {
        Hidden,
        Hit,
        Miss
    }
}
