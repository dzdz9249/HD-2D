using Game.Logic.Battle.Components;
using Game.Logic.Character;

namespace Game.Logic.Battle.HFSM.Data
{
    public class BattleEntity
    {
        private static int _nextInstanceId = 1;

        public int InstanceId { get; }
        public CharacterRuntimeData RuntimeData { get; }
        public BattleSide Side { get; }
        public BattleRow Row { get; }
        public int SlotIndex { get; }
        public BattleUnit View { get; set; }

        public bool IsAlive => RuntimeData.CurrentHp > 0;

        public BattleEntity(CharacterRuntimeData runtimeData, BattleSide side, BattleRow row, int slotIndex)
        {
            InstanceId = _nextInstanceId++;
            RuntimeData = runtimeData;
            Side = side;
            Row = row;
            SlotIndex = slotIndex;
        }

        public static void ResetInstanceIdCounter()
        {
            _nextInstanceId = 1;
        }
    }
}
