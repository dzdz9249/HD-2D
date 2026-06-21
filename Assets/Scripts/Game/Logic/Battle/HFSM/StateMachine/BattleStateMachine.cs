using Game.Logic.Battle.HFSM.Data;
using Game.MFramework.HFSM;

namespace Game.Logic.Battle.HFSM.StateMachine
{
    public class BattleStateMachine : StateMachine<BattleState, BattleContext>
    {
        public BattleStateMachine(BattleContext context) : base(context)
        {
        }
        
    }
}