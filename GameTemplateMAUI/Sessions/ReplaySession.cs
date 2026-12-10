using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwoKnightsGame;

namespace GameTemplateMAUI.Sessions
{
    internal class ReplaySession: ISession
    {
        private readonly GameEngine _engine;

        public GameState State => _engine.State;

        public ReplaySession(GameEngine engine, int wx,int wy)
        { 
            _engine = engine;
            
        }

        public event EventHandler<GameState>? StateChanged;
        public event EventHandler<GameState>? GameEnded;

        public bool RequestMove(Move move)
        {
            throw new NotImplementedException();
        }
    }
}
