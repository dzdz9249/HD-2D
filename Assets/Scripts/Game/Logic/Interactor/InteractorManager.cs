using System.Collections.Generic;
using Game.Logic.Character;
using Game.Logic.Input;
using Game.Logic.MapCommands;
using Game.MFramework.Event;
using Game.MFramework.Singleton;
using UnityEngine;

namespace Game.Logic.Interactor
{
    public class InteractorManager : SingletonMono<InteractorManager>, IEventReceiver<InteractorChangeEvent>
    {
        public IReadOnlyList<ICommandBase> CurrentCommands  { get; private set; }
        public Transform HeadAnchor { get; private set; }
        public InteractorBase CurrentInteractorNpc { get; private set; }
        public CharacterIdentity CharacterIdentity{ get; private set; }
        
        private void OnEnable()
        {
            EventBus.Subscribe<InteractorChangeEvent>(this);
        }
        private void OnDisable()
        {
            EventBus.UnSubscribe<InteractorChangeEvent>(this);
          
        }

        private void Update()
        {
            var inputCtr = InputSystemCtr.Instance;
            if (inputCtr && inputCtr.GetPlayerConfirmPressed())
            {
                if (CurrentInteractorNpc is not null && CurrentInteractorNpc.isActiveAndEnabled)
                {
                    CurrentInteractorNpc.Interact(CharacterIdentity.CharacterDefSO);
                }
                
            }
        }

        public void SetCurrentInteractorData(CharacterIdentity characterIdentity,InteractorBase interactor)
        {
            CharacterIdentity = characterIdentity;
            CurrentInteractorNpc = interactor;
        }

        
        public void ClearCurrentInteractorData()
        {
            CharacterIdentity = null;
            CurrentInteractorNpc = null;
        }

        public void OnEvent(InteractorChangeEvent evt)
        {
            if (!evt.isRange || evt.target == null)
            {
                CurrentInteractorNpc = null;
            }
            else
            {
                CurrentInteractorNpc = evt.target;
                
                CurrentCommands = evt.target.VisibleCommands;
                HeadAnchor = evt.target.HeadAnchor;
            }
        }
    }
    
}