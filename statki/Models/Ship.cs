using System;
using System.Collections.Generic;

namespace statki.Models
{
    public class Ship
    {
        public int Length { get; set; }
        public List<(int Row, int Column)> Cells { get; set; }

        public Ship(int length)
        {
            Length = length;
            Cells = new List<(int, int)>();
        }

        public bool IsSunk(BoardCell[,] board)
        {
            foreach (var (row, col) in Cells)
            {
                if (board[row, col].State != CellState.Hit)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
