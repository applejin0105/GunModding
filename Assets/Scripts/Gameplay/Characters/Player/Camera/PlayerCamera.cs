using System.Collections.Generic;
using Gameplay.Characters.Player.Camera.Effects;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gameplay.Characters.Player.Camera
{
    [RequireComponent(typeof(UnityEngine.Camera))]
    [RequireComponent(typeof(PlayerScopeZoom))]
    public class PlayerCamera : MonoBehaviour
    {
        [Header("Camera")]
        [SerializeField] private Transform target;
        [SerializeField] private float smoothness;
        
        [Header("Zoom")]
        [SerializeField] public GameObject zoomCamera;
        [SerializeField] private PlayerScopeZoom scopeZoom;

        [Header("PostProcessing")]
        [SerializeField] private GameObject[] effectObjects;
        [SerializeField] private Volume volume;
        
        void Start()
        {
            if(scopeZoom == null)
                Debug.LogWarning("No PlayerScopeZoom script attached");
            if(zoomCamera == null)
                Debug.LogWarning("No Zoom Camera attached");

            effectObjects = GetComponentsInChildren<GameObject>();
            // volumes.weight = 0~1;
            zoomCamera.SetActive(false);
        }

        private void OnEnable()
        {
            PlayerScopeZoom.OnZoomPressing += OnEffects;
        }
        
        void FixedUpdate()
        {
            // 블러 설정
            // Zoom 설정
            
        }
        
        private void OnEffects(PlayerCameraEffects effectZone)
        {
            switch (effectZone)
            {
                case PlayerCameraEffects.Blur:
                    
                    break;
            }
        }

        private void DisableEffects(PlayerCameraEffects effectZone)
        {
            switch (effectZone)
            {
                case PlayerCameraEffects.Blur:
                    
                    break;
            }
            
        }

        Volume GetVolume(PlayerCameraEffects effectZone)
        {
            switch (effectZone)
            {
                case PlayerCameraEffects.Blur:
                    break;
            }
            return null;
        }
        
    }
}