using UnityEngine;
using UnityEngine.Rendering;

namespace Gameplay.Characters.Player.Camera.Effects
{
    public enum PlayerCameraEffects
    {
        None,
        Blur,
        Shake
        // ETC
    }

    [RequireComponent(typeof(Volume))]
    public class CameraEffectZone : MonoBehaviour
    {
        public PlayerCameraEffects effectType = PlayerCameraEffects.None;
        private Volume _volume;

        private void Awake()
        {
            _volume = GetComponent<Volume>();
            _volume.enabled = false;
        }

        public void EnableEffect(bool enable)
        {
            _volume.enabled = enable;
        }

        public Volume GetVolume() => _volume;

    }

}