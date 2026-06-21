using Game.Logic.Character;

namespace Game.Logic.Interactor
{
    public class NpcInteractor : InteractorBase
    {
        private void Awake()
        {
            CharacterIdentity characterIdentity =  GetComponent<CharacterIdentity>();
            if (characterIdentity != null)
            {
                NpcManager.Instance.AddNpc(characterIdentity.CharacterDefSO);
            }
        }

        // protected override void Start()
        // { 
        //     base.Start();
        //     CharacterIdentity characterIdentity =  GetComponent<CharacterIdentity>();
        //     if (characterIdentity != null)
        //     {
        //         NpcManager.Instance.AddNpc(characterIdentity.CharacterDefSO);
        //     }
        // }

        // public void Interact(CharacterDefSO characterDefSO)
        // {
        //     //Debug.Log($"Interact 名字为{characterDefSO.Name}");
        // }
        //
        // public void OnFocus(CharacterDefSO characterDefSO)
        // {
        //     // Debug.Log($"OnFocus 名字为{characterDefSO.Name}");
        //     // AllyDefSO allyDefSo = characterDefSO as AllyDefSO;
        //     // Debug.Log($"OnFocus 职业为{allyDefSo.Profession}");
        // }
        //
        // public void OnExitFocus(CharacterDefSO characterDefSO)
        // {
        //     //Debug.Log($"OnExitFocus 名字为{characterDefSO.Name}");
        // }
    }
}