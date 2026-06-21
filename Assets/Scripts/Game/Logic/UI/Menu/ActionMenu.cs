using System.Collections.Generic;
using Game.Logic.GameMode;
using Game.Logic.Interactor;
using Game.Logic.MapCommands;
using Game.MFramework.Event;
using Game.MFramework.Tools;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Pool;
using UnityEngine.UI;

namespace Game.Logic.UI.Menu
{
    public class ActionMenu : UIBase
    {
        [SerializeField]private GameObject _actionMenuBtnItemPrefab;
        private ObjectPool<GameObject> _actionMenuBtnPool;
        private readonly List<GameObject> _activeMenuBtnList = new(8);

        protected override void Awake()
        {
            base.Awake();
            InitPool();
        }
        
        #region 对象池

        private void InitPool()
        {
            _actionMenuBtnPool = new ObjectPool<GameObject>(
                createFunc : ()=> Instantiate(_actionMenuBtnItemPrefab, transform),
                actionOnGet : (obj) =>
                {
                    obj.SetActive(true);
                    obj.transform.SetAsLastSibling();
                },
                actionOnRelease : (obj) => obj.SetActive(false),
                actionOnDestroy: Destroy,
                defaultCapacity: 8,
                maxSize: 20
            );
        }

        #endregion
        

        public void RefreshActionMenu(InteractorBase target,IReadOnlyList<ICommandBase> commands)
        {
            GlobalMethod.SyncPool(_activeMenuBtnList, _actionMenuBtnPool,commands.Count);
            int buttonCount = _activeMenuBtnList.Count;
            if (buttonCount == 0) return;
            
            GameModeManager.Instance.RequestChangeGameMode(GameModeEnum.InteractionMenu);
            Button firstBtn = null;

            for (var index = 0; index < buttonCount; index++)
            {
                var button = _activeMenuBtnList[index];
                var cmd = commands[index];

                if (index == 0 && firstBtn == null)
                {
                    firstBtn = button.GetComponent<Button>();
                }

                ActionButtonMenuItem actionButtonMenuItem = button.GetComponent<ActionButtonMenuItem>();
                //lambda 捕获的是变量，不是变量的值；for 循环的 index 是同一个变量，循环结束后它的值就固定成了结束值。所以每次缓存新的值i
                var i = index;
                actionButtonMenuItem.SetButton(cmd.CommandData, () =>
                {
                    CloseSelf();
                    target.ExecuteCommandFromUI(i);
                });
            }
            
            if (firstBtn is not null)
            {
                firstBtn.Select();
                EventSystem.current.SetSelectedGameObject(firstBtn.gameObject);
            }
        }

    }
}