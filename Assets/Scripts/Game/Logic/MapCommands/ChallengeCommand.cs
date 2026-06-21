using Game.Logic.Battle;
using Game.Logic.Party;


namespace Game.Logic.MapCommands
{
    public class ChallengeCommand : ICommandBase
    {
        public CommandData CommandData { get; set; }

        public bool ExecuteCommand(object interactor)
        {
            ChallengeUICommand challengeUICommand = interactor as ChallengeUICommand;
            
            BattleManager.Instance.StartBattle(PartyManager.Instance.Members, challengeUICommand.Enemys,
                challengeUICommand.BattleLayoutFormation, challengeUICommand.BattleScene,
                challengeUICommand.TransitionType, "1");
            return true;
        }
    }
}