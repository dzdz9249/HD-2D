using Game.Logic.MapCommands;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Logic.UI.Menu
{
    public class ActionButtonMenuItem : MonoBehaviour
    {
        [SerializeField]private Image _commandIcon;
        [SerializeField]private TMP_Text _commandMessage;
        [SerializeField]private Button _commandButton;
        private void Awake()
        {
            _commandButton = GetComponent<Button>();
        }

        public void SetButton(CommandData commandData,UnityAction onclick)
        {
            _commandIcon.sprite = commandData.icon;
            _commandMessage.text = commandData.displayName;
            _commandButton.onClick.RemoveAllListeners();
            _commandButton.onClick.AddListener(onclick);
        }
    }
}