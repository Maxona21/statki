using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using statki.Models;

namespace statki.ViewModels
{
    public class GameViewModel : INotifyPropertyChanged
    {
        private const int BoardSize = 10;
        private readonly Random _random = new();
        private ObservableCollection<BoardCell> _boardCells;
        private List<Ship> _ships;
        private bool _gameOver;
        private string _gameMessage;
        private int _shipsRemaining;

        public ObservableCollection<BoardCell> BoardCells
        {
            get => _boardCells;
            private set
            {
                if (_boardCells != value)
                {
                    _boardCells = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool GameOver
        {
            get => _gameOver;
            private set
            {
                if (_gameOver != value)
                {
                    _gameOver = value;
                    OnPropertyChanged();
                }
            }
        }

        public string GameMessage
        {
            get => _gameMessage;
            private set
            {
                if (_gameMessage != value)
                {
                    _gameMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public int ShipsRemaining
        {
            get => _shipsRemaining;
            private set
            {
                if (_shipsRemaining != value)
                {
                    _shipsRemaining = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Columns => 10;

        public ICommand FireCommand { get; }
        public ICommand ResetGameCommand { get; }

        public GameViewModel()
        {
            _boardCells = new ObservableCollection<BoardCell>();
            _ships = new List<Ship>();
            FireCommand = new RelayCommand<BoardCell>(Fire, CanFire);
            ResetGameCommand = new RelayCommand(ResetGame);
            InitializeGame();
        }

        private void InitializeGame()
        {
            BoardCells.Clear();
            _ships.Clear();
            GameOver = false;
            GameMessage = "Game started! Sink all ships!";

            // Initialize empty board
            for (int row = 0; row < 10; row++)
            {
                for (int col = 0; col < 10; col++)
                {
                    BoardCells.Add(new BoardCell { Row = row, Column = col, State = CellState.Hidden });
                }
            }

            // Place ships randomly
            PlaceShips();
            ShipsRemaining = _ships.Count;
        }

        private void PlaceShips()
        {
            int[] shipLengths = { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 }; // 10 ships total

            foreach (int length in shipLengths)
            {
                bool placed = false;
                while (!placed)
                {
                    bool isHorizontal = _random.Next(2) == 0;
                    int row = _random.Next(10);
                    int col = _random.Next(10);

                    if (CanPlaceShip(row, col, length, isHorizontal))
                    {
                        var ship = new Ship(length);
                        if (isHorizontal)
                        {
                            for (int i = 0; i < length; i++)
                            {
                                GetCell(row, col + i).HasShip = true;
                                ship.Cells.Add((row, col + i));
                            }
                        }
                        else
                        {
                            for (int i = 0; i < length; i++)
                            {
                                GetCell(row + i, col).HasShip = true;
                                ship.Cells.Add((row + i, col));
                            }
                        }
                        _ships.Add(ship);
                        placed = true;
                    }
                }
            }
        }

        private bool CanPlaceShip(int row, int col, int length, bool isHorizontal)
        {
            if (isHorizontal)
            {
                if (col + length > 10) return false;
                for (int i = 0; i < length; i++)
                {
                    if (GetCell(row, col + i).HasShip) return false;
                }
                // Check adjacent cells
                for (int i = -1; i <= length; i++)
                {
                    for (int j = -1; j <= 1; j++)
                    {
                        int checkRow = row + j;
                        int checkCol = col + i;
                        if (checkRow >= 0 && checkRow < 10 && checkCol >= 0 && checkCol < 10)
                        {
                            if (GetCell(checkRow, checkCol).HasShip) return false;
                        }
                    }
                }
            }
            else
            {
                if (row + length > 10) return false;
                for (int i = 0; i < length; i++)
                {
                    if (GetCell(row + i, col).HasShip) return false;
                }
                // Check adjacent cells
                for (int i = -1; i <= length; i++)
                {
                    for (int j = -1; j <= 1; j++)
                    {
                        int checkRow = row + i;
                        int checkCol = col + j;
                        if (checkRow >= 0 && checkRow < 10 && checkCol >= 0 && checkCol < 10)
                        {
                            if (GetCell(checkRow, checkCol).HasShip) return false;
                        }
                    }
                }
            }
            return true;
        }

        private BoardCell GetCell(int row, int col)
        {
            return BoardCells[row * 10 + col];
        }

        private void Fire(BoardCell? cell)
        {
            if (cell == null || GameOver || cell.State != CellState.Hidden)
                return;

            if (cell.HasShip)
            {
                cell.State = CellState.Hit;
                GameMessage = "Hit!";
                CheckGameOver();
            }
            else
            {
                cell.State = CellState.Miss;
                GameMessage = "Miss!";
            }
        }

        private bool CanFire(BoardCell? cell)
        {
            return !GameOver && cell != null && cell.State == CellState.Hidden;
        }

        private void CheckGameOver()
        {
            int shipsLeft = 0;
            foreach (var ship in _ships)
            {
                if (!ship.IsSunk(GetBoard()))
                {
                    shipsLeft++;
                }
            }

            ShipsRemaining = shipsLeft;

            if (shipsLeft == 0)
            {
                GameOver = true;
                GameMessage = "?? You won! All ships have been sunk!";
            }
        }

        private BoardCell[,] GetBoard()
        {
            var board = new BoardCell[10, 10];
            for (int i = 0; i < BoardCells.Count; i++)
            {
                int row = i / 10;
                int col = i % 10;
                board[row, col] = BoardCells[i];
            }
            return board;
        }

        private void ResetGame()
        {
            InitializeGame();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T?> _execute;
        private readonly Func<T?, bool>? _canExecute;

        public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter)
        {
            return _canExecute?.Invoke((T?)parameter) ?? true;
        }

        public void Execute(object? parameter)
        {
            _execute((T?)parameter);
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

        public void Execute(object? parameter)
        {
            _execute();
        }
    }
}
