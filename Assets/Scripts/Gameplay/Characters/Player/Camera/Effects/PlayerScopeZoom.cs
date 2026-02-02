using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gameplay.Characters.Player.Camera.Effects
{
    public class PlayerScopeZoom : MonoBehaviour
    {
        private InputSystem_Actions _inputSystem;

        public static event Action<PlayerCameraEffects> OnZoomPressing;
        public static event Action<PlayerCameraEffects> OnZoomReleased;
        
        private bool _isZooming;
    
        void Awake()
        {
            _inputSystem = new InputSystem_Actions();
        }

        private void LateUpdate()
        {
            if (_isZooming)
            {
                OnZoom();
            }
        }
    
        private void OnEnable()
        {
            _inputSystem.Enable();
            _inputSystem.Player.Zoom.performed += OnZoomPerformed;
            _inputSystem.Player.Zoom.canceled += OnZoomCanceled;
        }

        private void OnDisable()
        {
            _inputSystem.Disable();
            _inputSystem.Player.Zoom.performed -= OnZoomPerformed;
            _inputSystem.Player.Zoom.canceled -= OnZoomCanceled;
        }

        private void OnZoomPerformed(InputAction.CallbackContext context)
        {
            _isZooming = true;
            OnZoomPressing?.Invoke(PlayerCameraEffects.Blur);
            gameObject.SetActive(true);
        }

        private void OnZoomCanceled(InputAction.CallbackContext context)
        {
            _isZooming = false;
            OnZoomReleased?.Invoke(PlayerCameraEffects.Blur);
            gameObject.SetActive(false);
        }

        private void OnZoom()
        {
            Debug.Log("Zoom");
        }

        private void OnZoomEffect()
        {
            gameObject.SetActive(true);
        }
    }
}