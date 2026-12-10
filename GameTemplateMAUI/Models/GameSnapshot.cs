using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwoKnightsGame;

namespace GameTemplateMAUI.Models
{
    public class GameSnapshot
    {
        public int WinningSpotX { get; set; }
        public int WinningSpotY { get; set; }

        public int KnightAX { get; set; }
        public int KnightAY { get; set; }

        public int KnightBX { get; set; }
        public int KnightBY { get; set; }

        public GameSnapshot(GameState state)
        {
            WinningSpotX = state.Board.winningSpot[0];
            WinningSpotY = state.Board.winningSpot[1];

            KnightAX = state.Board.KnightA.X;
            KnightAY = state.Board.KnightA.Y;

            KnightBX = state.Board.KnightB.X;
            KnightBY = state.Board.KnightB.Y;
        }
        public GameSnapshot()
        {
            
        }
    }
}
