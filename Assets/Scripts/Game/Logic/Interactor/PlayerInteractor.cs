using Game.Logic.Character;
using Game.Logic.Input;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Logic.Interactor
{
    public class PlayerInteractor : MonoBehaviour
    {
        private CharacterIdentity _characterIdentity;
        private void Awake()
        {
            _characterIdentity = GetComponent<CharacterIdentity>();
        }
        
        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out InteractorBase interactor))
            {
                InteractorManager.Instance.SetCurrentInteractorData(_characterIdentity,interactor);
              
                interactor.OnFocus(_characterIdentity.CharacterDefSO);
            }
        }
        
        private void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out InteractorBase  interactor))
            {
                InteractorManager.Instance.ClearCurrentInteractorData();
                interactor.OnExitFocus(_characterIdentity.CharacterDefSO);
            }
        }
    }
}