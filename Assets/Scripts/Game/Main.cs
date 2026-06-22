using Game.Logic.Camera;
using Game.Logic.Character;
using Game.Logic.Inventory.Data;
using Game.Logic.MScene;
using Game.Logic.Party;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

namespace Game
{
    public class Main : MonoBehaviour
    {
        public AssetReference defaultScene;
        public GameObject playerPrefab;
 
        
        private void Start()
        {
            //加载场景
            SceneLoadManager.Instance.LoadScene(new SceneLoadRequest(defaultScene,TransitionType.None,GameModeEnum.Explore,null,CreatePlayer));
        }

        private void CreatePlayer()
        {
            GameObject playerSpawn = GameObject.FindWithTag("PlayerSpawn");
            //创建玩家
            GameObject player = Instantiate(playerPrefab, playerSpawn.transform);
            CharacterIdentity playerIdentity = player.GetComponent<CharacterIdentity>();
            CharacterRuntimeData playerRuntimeData = new CharacterRuntimeData(playerIdentity.CharacterDefSO);
            PlayerInventory.PlayerInventoryData = playerRuntimeData.InventoryData;
            PartyManager.Instance.Init(playerRuntimeData,player.transform);
            
            //相机跟随
            CameraManager.Instance.SetFollowCamera(player.transform);
        }
    }
}