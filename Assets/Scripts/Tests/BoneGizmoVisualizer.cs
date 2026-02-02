#if UNITY_EDITOR

using UnityEngine;

namespace Tests
{
    [ExecuteAlways]
    public class BoneGizmoVisualizer : MonoBehaviour
    {
        public float size = 0.02f;
        public Color color = Color.green;

        private void OnDrawGizmos()
        {
            DrawGizmosRecursive(transform);
        }

        private void DrawGizmosRecursive(Transform currentTransform)
        {
            if(!IsBone(currentTransform)) return;
            
            Gizmos.color = color;
            
            Gizmos.DrawSphere(currentTransform.position, size);

            foreach (Transform child in currentTransform)
            {
                if(!IsBone(child)) continue;
                
                Gizmos.DrawSphere(child.position, size);
                
                Gizmos.DrawLine(currentTransform.position, child.position);
                
                DrawGizmosRecursive(child);
            }
            
        }

        private bool IsBone(Transform currentTransform)
        {
            if (currentTransform.tag.StartsWith("HitBox") || currentTransform.CompareTag("CharacterSkeleton") ||
                currentTransform.CompareTag("GroundChecker")) return false;
            
            return true;
        }
        
    }
}
#endif