using Game.Logic.Battle.Components;
using Game.Logic.Battle.HFSM.Data;
using UnityEngine;

namespace Game.Logic.Battle.HFSM.State
{
    public class PrepareState : BattleStateBase<BattleState, BattleContext>
    {
        public PrepareState(BattleState id) : base(id)
        {
        }

        protected override void OnEnterState(BattleContext context)
        {
         
        }

        protected override void OnUpdateState(BattleContext context, float deltaTime)
        {
        }

        protected override void OnExitState(BattleContext context)
        {
        }
    }
}
