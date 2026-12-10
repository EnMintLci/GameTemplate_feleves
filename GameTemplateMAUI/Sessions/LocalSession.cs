using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwoKnightsGame;
using CommunityToolkit.Mvvm.Messaging;
using GameTemplateMAUI.Repo;
using System.Text.Json;
using GameTemplateMAUI.Models;

namespace GameTemplateMAUI.Sessions
{
    public class LocalSession : ISession
    {
        private readonly IGameHistoryRepository _repo;
        private readonly GameEngine _engine;
        private readonly GameEngineFactory _engineFactory;
        List<GameSnapshot> snapshots;

        public GameState State => _engine.State;

        public LocalSession(GameEngine engine, IGameHistoryRepository repo)
        {
            _engine = engine;
            _repo = repo;
            snapshots = new List<GameSnapshot> { new GameSnapshot(_engine.State) };
        }
        public LocalSession(GameEngineFactory factory, IGameHistoryRepository repo)
        {
            _engineFactory = factory;
            _repo = repo;

            _engine = _engineFactory.Create(new int[] {1,1});
        }

        public bool RequestMove(Move move)
        {
            

            bool accepted = _engine.MakeMove(move);

            if (accepted)
            {
                StateChanged?.Invoke(this, _engine.State);

                snapshots.Add(new GameSnapshot(_engine.State));
            }
            if (State.IsTerminalState)
                {
                TerminateGame();
            }
            return accepted;
        }

        public event EventHandler<GameState>? StateChanged;
        public event EventHandler<GameState>? GameEnded;


        private List<BoardCellViewModel> CaptureBoard()
        {
            List<BoardCellViewModel> cells = new();
            return cells;
        }
        private async Task TerminateGame()
        {
            GameEnded?.Invoke(this, State);

            bool whitewon = State.WhiteTurns == 0;
        //    List<GameSnapshot> snapshots = _engine.StateHistory
        //.Select(state => new GameSnapshot(state))
        //.ToList();

            GameRecord record = new GameRecord(
                whitewon,
                _engine.State.MoveHistory,
                snapshots
            );
            await _repo.SaveGameAsync(record);
        }
    }
}
