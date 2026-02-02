using UnityEngine;
using System.Collections.Generic;
using Gameplay.Characters.Player.Camera;

namespace Core.Systems.Camera
{
    public class CameraManager : MonoBehaviour
    {
        private PlayerCamera _playerCamera;
        
        [SerializeField] private GameObject zoomCamera;
        [SerializeField] private GameObject cutsceneCamera;
        
        private void AddDescendantsWithTag(Transform parent, string tagName, List<GameObject> list)
        {
            foreach (Transform child in parent)
            {
                if (child.tag.Contains(tagName))
                {
                    list.Add(child.gameObject);
                }
                AddDescendantsWithTag(child, tagName, list);
            }
        }

        private void Awake()
        {
            List<GameObject> cams = new List<GameObject>();
            AddDescendantsWithTag(transform, "Camera", cams);

            foreach (var cameras in cams)
            {
                if(cameras.CompareTag("ZoomCamera"))
                    zoomCamera = cameras.gameObject;
                if(cameras.CompareTag("CutsceneCamera"))
                    cutsceneCamera = cameras.gameObject;
            }
            
            _playerCamera.zoomCamera = zoomCamera;
        }

    }
}
