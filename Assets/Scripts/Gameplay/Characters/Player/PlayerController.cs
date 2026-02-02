using UnityEngine;
using Gameplay.System;

namespace Gameplay.Characters.Player
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(PlayerHandler))]
    [RequireComponent(typeof(GroundChecker))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float movementForce = 0f;
        [SerializeField] private float maxSpeed = 0f;

        [Header("Jump")]
        [SerializeField] private float jumpForce = 0f;
        public bool IsJumping { get; private set; } = false;

        // [Header("Sliding")]
        // [SerializeField] private float minSlidingVelocity = 0f;
        // [SerializeField] private float slidingStopVelocity = 0f;
        // public bool IsSliding {get; private set;} = false;
        
        [Header("Air Friction")]
        [SerializeField, Range(0f, 1f)] private float airControlMultiplier = 0f;
        
        [Header("Slope")]
        [HideInInspector] public bool isOnSlope = false;
        
        [Header("References")]
        private Rigidbody _rb;
        private PlayerHandler _playerHandler;
        private GroundChecker _groundChecker;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _playerHandler = GetComponent<PlayerHandler>();
            _groundChecker = GetComponent<GroundChecker>();
        }

        private void OnEnable()
        {
            PlayerHandler.OnJumpPressed += HandleJump;
            PlayerHandler.OnSlidePressed += HandleSlide;
        }

        private void OnDisable()
        {
            PlayerHandler.OnJumpPressed -= HandleJump;
            PlayerHandler.OnSlidePressed -= HandleSlide;
        }

        private void FixedUpdate()
        {
            if(_playerHandler == null) return;
            HandleMovement();
        }

        private void HandleMovement()
        {
            Vector3 horizontalVelocity = _rb.linearVelocity;
        }
        
        private void HandleJump()
        {
            if (_groundChecker.IsOnGrounded)
            {
                _rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }
        }
        
        
        // TODO: Sliding System 제작
        private void HandleSlide()
        {

        }
        
    }
}