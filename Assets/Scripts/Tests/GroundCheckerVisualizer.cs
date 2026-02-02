using UnityEngine;
using Gameplay.System;

namespace Tests
{
    [RequireComponent(typeof(GroundChecker))]
    public class GroundCheckerVisualizer : MonoBehaviour
    {
        private GroundChecker _checker;

        private void OnValidate()
        {
            if (_checker == null)
            {
                _checker = GetComponent<GroundChecker>();
            }
        }
        
        private void OnDrawGizmos()
        {
            if (_checker.groundCheckerR == null || _checker.groundCheckerL == null) return;

            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(_checker.groundCheckerR.position, _checker.groundCheckRadius);
            Gizmos.DrawWireSphere(_checker.groundCheckerL.position, _checker.groundCheckRadius);
            Gizmos.DrawLine(_checker.groundCheckerR.position + Vector3.up * 0.1f,
                _checker.groundCheckerR.position + Vector3.up * 0.1f + Vector3.down * _checker.rayDistance);
            Gizmos.DrawLine(_checker.groundCheckerL.position + Vector3.up * 0.1f,
                _checker.groundCheckerL.position + Vector3.up * 0.1f + Vector3.down * _checker.rayDistance);
        }
    }
}