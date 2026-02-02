using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gameplay.Characters.Player
{
    public class PlayerHandler : MonoBehaviour
    {
        private InputSystem_Actions _inputSystem;
        
        public Vector2 MovementInput { get; private set; }

        public static event Action OnJumpPressed;
        public static event Action OnSlidePressed;
        
        private bool _isSlideHolding;
        private bool _isFireHolding;
        private bool _isZoomHolding;
        
        private bool _isZoomToggled;

        private float _clickPressedTime;
        private const float ClickHoldTreshold = 0.3f;
        
        void Awake()
        {
            _inputSystem = new InputSystem_Actions();
        }

        private void OnEnable()
        {
            _inputSystem.Player.Enable();
            _inputSystem.Player.Move.performed += OnMove;
            _inputSystem.Player.Move.canceled += OnMove;
            _inputSystem.Player.Jump.performed += OnJump;
            _inputSystem.Player.Jump.canceled += OnJump;
            _inputSystem.Player.Crouch.performed += OnSlidePerformed;
        }

        private void OnDisable()
        {
            _inputSystem.Player.Disable();
            _inputSystem.Player.Move.performed -= OnMove;
            _inputSystem.Player.Move.canceled -= OnMove;
            _inputSystem.Player.Jump.performed -= OnJump;
            _inputSystem.Player.Jump.canceled -= OnJump;
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            MovementInput = context.ReadValue<Vector2>();
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnJumpPressed?.Invoke();
        }

        private void OnSlidePerformed(InputAction.CallbackContext context)
        {
            // TODO: 캐릭터가 일정 속도 이상일때만 슬라이딩
            _isSlideHolding = true;
            OnSlidePressed?.Invoke();
        }
        
        private void OnSlideCanceled(InputAction.CallbackContext context)
        {
            _isSlideHolding = false;
        }

        private void OnZoomPerformed(InputAction.CallbackContext context)
        {
            
        }
        
        private void OnZoomCanceled(InputAction.CallbackContext context)
        {
            
        }
        
    }
}