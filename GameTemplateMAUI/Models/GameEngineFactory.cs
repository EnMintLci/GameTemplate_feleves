using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwoKnightsGame;

namespace GameTemplateMAUI.Models
{
    public class GameEngineFactory
    {
        public GameEngine Create( int[] winningSpot)
        {
            return new GameEngine(winningSpot);
        }
    }
}
