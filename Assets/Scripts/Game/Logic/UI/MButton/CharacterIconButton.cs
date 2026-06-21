using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Logic.UI.MButton
{
    public class CharacterIconButton : MonoBehaviour
    {
        public Image CharacterIcon;
        public Button CharacterIconBtn;
        public Image BgImage;
        public Sprite SelectedSprite;
        public Sprite DefaultSprite;
        
        public void Setup(Sprite characterSprite,UnityAction onClick)
        {
            CharacterIcon.sprite =  characterSprite;
            BgImage.sprite = DefaultSprite;
            CharacterIconBtn.onClick.AddListener(() =>
            {
                onClick.Invoke();
                BgImage.sprite = SelectedSprite;
            });
   
        }

        public void RecoverBg()
        {
            BgImage.sprite = DefaultSprite;
        }

        public void SimulateClick()
        {
            CharacterIconBtn.onClick.Invoke();
        }
    }
}