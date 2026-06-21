using System;
using System.Collections.Generic;
using Game.Logic.Character;
using Game.Logic.Character.MScriptableObject;
using Game.Logic.Inventory;
using Game.Logic.Inventory.Data;
using Game.Logic.Inventory.MScriptableObject;
using Game.Logic.Party;
using Game.Logic.UI.MButton;
using Game.MFramework.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Logic.UI.Panel
{
    public class PropertyPanel : UIBase
    {
        //人物头像标签
        [SerializeField]private Transform _characterIconParent;
        [SerializeField]private GameObject _characterIconBtnPrefab;
        //人物属性面板
        [SerializeField]private TMP_Text _characterName;
        [SerializeField]private TMP_Text _characterLevel;

        [SerializeField] private Image _weaponIcon;
        [SerializeField] private TMP_Text _weaponName;
        
        private UnityAction _onCloseAction;
        private List<CharacterIconButton> _characterIconBtns = new List<CharacterIconButton>();
        public SerializableDictionary<EquipmentSlotType, GameObject> EquipDic;

        public SerializableDictionary<PropertyType, TMP_Text> PropertyDic;
        
        private CharacterRuntimeData _selectedMember;
        
        private List<EquipButton> equipButtons = new List<EquipButton>();
        
        private int currentSelectedIndex = 0;
        public void Setup(UnityAction onClose)
        {
            _onCloseAction =  onClose;
            InitCharacterIconBtn();
        }

        private void InitCharacterIconBtn()
        {
            List<CharacterRuntimeData> members = PartyManager.Instance.Members;
            int index = 0;
            foreach (CharacterRuntimeData member in members)
            {
                GameObject characterIconBtnObj = Instantiate(_characterIconBtnPrefab,_characterIconParent);
                CharacterIconButton characterIconButton = characterIconBtnObj.GetComponent<CharacterIconButton>();
                characterIconButton.Setup(member.CharacterDef.Icon, () =>
                {
                    _selectedMember = member;
                    RecoverCharacterIconBg();
                    InitCharacterEquip(member);
                    InitCharacterProperty(member);
                });
                if (index == 0)
                {
                    SetDefaultSelectionBtn(characterIconButton.CharacterIconBtn);
                    characterIconButton.SimulateClick();
                }
                _characterIconBtns.Add(characterIconButton);
                index++;
            }
        }

        private void RecoverCharacterIconBg()
        {
            foreach (var item in _characterIconBtns)
            {
                item.RecoverBg();
            }
        }

        private void InitCharacterEquip(CharacterRuntimeData runtimeData)
        {
            equipButtons.Clear();
            _characterName.text = runtimeData.Name;
            _characterLevel.text = runtimeData.Level.ToString();
            ProfessionDefSO professionDefSo = runtimeData.CharacterDef as ProfessionDefSO;
            WeaponType weaponType = GameSetting.Instance.GetEquipTypeByProfession(professionDefSo.Profession);
            WeaponTypeData weaponTypeData = GameSetting.Instance.GetWeaponTypeData(weaponType);
            _weaponIcon.sprite = weaponTypeData.Icon;
            _weaponName.text = weaponTypeData.Name;
            
            int index = 0;
            foreach (var pair in EquipDic)
            {
                EquipmentSlotType slotType = pair.Key;
                GameObject obj = pair.Value;
                (EquipmentType equipType, WeaponType currentSlotWeaponType) = Mapping.GetEquipmentMapping(slotType);
                //如果当前是武器槽位且 当前武器槽位不是职业允许的槽位跳过
                if (equipType == EquipmentType.Weapon && currentSlotWeaponType != weaponType)
                {
                    continue;
                }
                EquipButton equipButton = obj.GetComponent<EquipButton>();
                equipButtons.Add(equipButton);
                Sprite sprite = null;
                string equipName = "无";
                EquipItemSO currentEquip;
                if (runtimeData.EquipDic.TryGetValue(slotType,out currentEquip))
                {
                    sprite = currentEquip.ItemIcon;
                    equipName = currentEquip.ItemName;
                }

                var index1 = index;
                equipButton.Setup(sprite,equipName, () =>
                {
                    currentSelectedIndex = index1;
                    OnEquipSlotClick(slotType);
                });
                if (index == currentSelectedIndex)
                {
                    SetDefaultSelectionBtn(equipButton.EquipBtn);
                }

                index++;
            }

        }

        private void InitCharacterProperty(CharacterRuntimeData runtimeData)
        {
            PropertyBlock propertyBlock = runtimeData.GetTotalPropertyBlock();
            PropertyDic[PropertyType.Hp].text = propertyBlock.MaxHP.ToString();
            PropertyDic[PropertyType.Sp].text = propertyBlock.MaxSP.ToString();
            PropertyDic[PropertyType.PAtk].text = propertyBlock.PAtk.ToString();
            PropertyDic[PropertyType.PDef].text = propertyBlock.PDef.ToString();
            PropertyDic[PropertyType.MAtk].text = propertyBlock.MAtk.ToString();
            PropertyDic[PropertyType.MDef].text = propertyBlock.MDef.ToString();
            PropertyDic[PropertyType.Spd].text = propertyBlock.Speed.ToString();
            PropertyDic[PropertyType.Accuracy].text = propertyBlock.Accuracy.ToString();
            PropertyDic[PropertyType.Evasion].text = propertyBlock.Evasion.ToString();
        }



        public void OnEquipSlotClick(EquipmentSlotType slotType)
        {
            EnableButtonInteractor(false);
            BagPanel bagPanel = UIManager.Instance.ShowUI<BagPanel>();
            bagPanel.SetupEquipType(_selectedMember,slotType, () =>
            {
                InitCharacterEquip(_selectedMember);
                InitCharacterProperty(_selectedMember);
               
            }, () =>
            {
                EnableButtonInteractor(true);
                SetDefaultSelectionBtn(equipButtons[currentSelectedIndex].EquipBtn);
            });
        }

        public override void EnableButtonInteractor(bool enable)
        {
            base.EnableButtonInteractor(enable);
            foreach (var equipButton in equipButtons)
            {
                equipButton.EquipBtn.interactable = enable;
            }
        }

        public override void OnClose()
        {
            base.OnClose();
            _onCloseAction?.Invoke();
        }
    }
}