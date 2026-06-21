using Game.Logic.Character.MScriptableObject;
using UnityEngine;

namespace Game.Logic.Party
{
    public class ExploreFollower : MonoBehaviour
    {

        private CharacterController _characterCtr;
        private Animator _animator;
        private float verticalVelocity;
        private float _minMoveValue = 0.001f;

        private void Awake()
        {
            _characterCtr = GetComponentInChildren<CharacterController>();
            _animator = GetComponentInChildren<Animator>();
        }

        public void Setup(CharacterDefSO characterDef)
        {
            _animator.runtimeAnimatorController = characterDef.ExploreAnimator;
        }

        public void MoveTo(Vector3 targetPosition, float speed)
        {
            Vector3 direction = targetPosition - transform.position;
            direction.y = 0;
            
            Vector3 horizontal = Vector3.ClampMagnitude(direction,Mathf.Max(0,speed) * Time.deltaTime);
            
            if (_characterCtr.isGrounded && verticalVelocity < 0)
            {
                //如果贴地 且 垂直速度小于0（沿着斜坡向下）
                verticalVelocity = Constant.GroundSnapForce;
            }
            else 
            {
                //在天上
                //加速度不能突破上限
                if (verticalVelocity < Constant.MaxVelocity )
                {
                    verticalVelocity = Constant.MaxVelocity;
                }
                else
                {
                    verticalVelocity += Constant.Gravity * Time.deltaTime;
                }
            }
            
            Vector3 movement = horizontal;
            movement.y = verticalVelocity * Time.deltaTime;
            _characterCtr.Move(movement);
            UpdateAnimator(horizontal);
        }

        private void UpdateAnimator(Vector3 horizontalMove)
        {
            bool isMove = horizontalMove.sqrMagnitude > _minMoveValue * _minMoveValue;
            _animator.SetBool(Constant.IsMovingParam, isMove);
            if (isMove)
            {
                _animator.SetFloat(Constant.MoveXParam,horizontalMove.x);
                _animator.SetFloat(Constant.MoveYParam,horizontalMove.z);
            }
        }
        
        //快照一个位置
        public void SnapTo(Vector3 pos)
        {
            bool enabled = _characterCtr.enabled;
            _characterCtr.enabled = false;
            transform.position = pos;
            _characterCtr.enabled = enabled;

            verticalVelocity = 0f;
        }
    }
}