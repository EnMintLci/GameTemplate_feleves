using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace TwoKnightsGame
{
    public class GameState
    {
        public int WhiteTurns { get; set; } = 1;
        public int TurnNo { get; set; } = 0;
        public bool IsTerminalState { get; set; }
        [Ignore]
        public Board Board { get; set; } = new Board();
        public List<Move[]> MoveHistory { get; set; } = new();
        public GameState(int size)
        {
            Board = new Board(size);
        }
        public GameState()
        {
            
        }
        public GameState(int[] wspot)
        {
            Board = new Board(wspot);
        }
    }
}
