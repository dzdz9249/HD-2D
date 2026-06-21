using Game.Logic.Input;
using UnityEngine;

namespace Game.Logic.Player
{
    public class PlayerCtr :MonoBehaviour
    {
        
        private CharacterController _characterController;
        private Vector2 moVector2;
        private Animator _animator;
        private bool _isMoving = false;
       
        private float verticalVelocity;
     
        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
            _animator = GetComponentInChildren<Animator>();
        }

        private void Update()
        {
            Movement();
            SetAnimation();    
        }

        private void Movement()
        {
            var input = InputSystemCtr.Instance;
            if(input)
            {
                moVector2 = input.GetMovementInput();
               
              
                if (_characterController.isGrounded && verticalVelocity < 0)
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
                
                Vector3 velocity = new Vector3(moVector2.x, 0, moVector2.y) * Constant.PlayerSpeed;
                velocity.y = verticalVelocity;
                _characterController.Move(velocity  * Time.deltaTime);
            }
        }

        private void SetAnimation()
        {
            if(_animator == null ) return;
            _isMoving = moVector2.magnitude > 0.1f;
            _animator.SetBool("isMoving", _isMoving);
            if (_isMoving)
            {
                _animator.SetFloat("moveX", moVector2.x);
                _animator.SetFloat("moveY", moVector2.y);
            }
        }
    }
}