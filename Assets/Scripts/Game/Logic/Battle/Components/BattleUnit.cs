using Game.Logic.Battle.HFSM.Data;
using UnityEngine;

namespace Game.Logic.Battle.Components
{
    public class BattleUnit : MonoBehaviour
    {
        [SerializeField] private Animator _animator;
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private Transform hitPoint;
        [SerializeField] private SpriteRenderer _cursorSpriteRenderer;

        public Animator Animator => _animator;

        public BattleEntity Entity { get; private set; }

        public void Bind(BattleEntity entity)
        {
            Entity = entity;
            entity.View = this;
            EnableCursor(false);
            if (entity.CharacterDef.BattleAnimator)
            {
                _animator.runtimeAnimatorController = entity.CharacterDef.BattleAnimator;
            }

            if (entity.CharacterDef.Icon)
            {
                _spriteRenderer.sprite = entity.CharacterDef.Icon;
            }
        }

        private void Start()
        {
            UpdateCursorPosition();
        }

        public void EnableCursor(bool enable)
        {
            if (_cursorSpriteRenderer == null)
            {
                return;
            }

            if (enable)
            {
                UpdateCursorPosition();
            }

            _cursorSpriteRenderer.enabled = enable;
        }
        
        private void UpdateCursorPosition()
        {
            if (_spriteRenderer == null || _cursorSpriteRenderer == null)
            {
                return;
            }

            Vector3 worldCenter = _spriteRenderer.bounds.center;
            Vector3 localCenter = transform.InverseTransformPoint(worldCenter);
            Vector3 localPos = _cursorSpriteRenderer.transform.localPosition;
            localPos.y = localCenter.y;
            _cursorSpriteRenderer.transform.localPosition = localPos;

            if (hitPoint != null)
            {
                hitPoint.localPosition = localPos;
            }
        }
        
    }
}
