using Game.MFramework.HFSM;

namespace Game.Logic.Battle.HFSM.State
{
    public class BattleStateBase<TStateId, TContext>: State<TStateId, TContext> where TContext : IStateContext
    {
        public BattleStateBase(TStateId id) : base(id)
        {
        }
    }
}