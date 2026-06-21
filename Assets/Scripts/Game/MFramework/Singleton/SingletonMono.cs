using UnityEngine;

namespace Game.MFramework.Singleton
{
    public class SingletonMono<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T _instance;

        /// <summary>
        /// 全局访问点
        /// </summary>
        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    Debug.LogError($"单例 {typeof(T)} 未初始化！可能是场景中没有挂载，或调用太早。");
                }
                return _instance;
            }
        }

        /// <summary>
        /// 子类必须调用 base.Awake()
        /// </summary>
        protected virtual void Awake()
        {
            // 编辑模式下不做单例处理
            if (!Application.isPlaying) return;

            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this as T;

            // 跨场景不销毁
            DontDestroyOnLoad(gameObject);
        }
        
    }
}