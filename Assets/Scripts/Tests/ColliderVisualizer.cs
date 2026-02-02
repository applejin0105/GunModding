#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;

namespace Tests
{
    [ExecuteAlways]
    public class ColliderVisualizer : MonoBehaviour
    {
        [Header("계층별 색상")]
        public Color firstLevelColor = Color.red;
        public Color secondLevelColor = Color.cyan;
        public Color deeperLevelColor = Color.yellow;

        private void OnDrawGizmos()
        {
            if (transform == null) return;

            foreach (Transform child in transform)
            {
                if(child == null) continue;
                DrawCollidersRecursive(child, 0);
            }
        }

        private void DrawCollidersRecursive(Transform currentTransform, int depth)
        {
            if(currentTransform == null) return;
            
            Collider[] colliders = currentTransform.GetComponents<Collider>();
            if(colliders == null) return;

            foreach (var col in colliders)
            {
                if(col == null) continue;

                Gizmos.color = GetColorByDepth(depth);

                if (col is BoxCollider box)
                {
                    if (box == null) continue;
                    Gizmos.matrix = box.transform.localToWorldMatrix;
                    Gizmos.DrawWireCube(box.center, box.size);
                }
                else if (col is SphereCollider sphere)
                {
                    if (sphere == null) continue;
                    Gizmos.matrix = sphere.transform.localToWorldMatrix;
                    Gizmos.DrawWireSphere(sphere.center, sphere.radius);
                }
                else if (col is CapsuleCollider capsule)
                {
                    if (capsule == null) continue;
                    Gizmos.matrix = capsule.transform.localToWorldMatrix;
                    DrawCapsuleWireframe(capsule);
                }
                else if (col is MeshCollider mesh)
                {
                    if (mesh == null || mesh.sharedMesh == null) continue;
                    Gizmos.matrix = mesh.transform.localToWorldMatrix;
                    Gizmos.DrawWireMesh(mesh.sharedMesh);
                }
            }
            
            foreach (Transform child in currentTransform)
            {
                if (child == null) continue;
                DrawCollidersRecursive(child, depth + 1);
            }
            
        }

        private Color GetColorByDepth(int depth)
        {
            float baseHue = 0.0f;
            float saturation = 0.0f;
            float value = 0.0f;

            float hueStep = 0.07f;
            float hue = (baseHue + depth * hueStep) % 1.0f;
            
            return Color.HSVToRGB(hue, saturation, value);
        }

        private void DrawCapsuleWireframe(CapsuleCollider capsuleCollider)
        {
            Vector3 axis = Vector3.up;
            switch (capsuleCollider.direction)
            {
                case 0: axis = Vector3.right; break;
                case 1: axis = Vector3.up; break;
                case 2: axis = Vector3.forward; break;
            }
            
            float radius = capsuleCollider.radius;
            float height = Mathf.Max(capsuleCollider.height, radius * 2);
            Vector3 center = capsuleCollider.center;
            
            Vector3 ortho1 = Vector3.zero, ortho2 = Vector3.zero;
            if (axis == Vector3.up) {ortho1 = Vector3.forward; ortho2 = Vector3.right; }
            else if (axis == Vector3.right) {ortho1 = Vector3.up; ortho2 = Vector3.forward; }
            else if (axis == Vector3.forward) {ortho1 = Vector3.up; ortho2 = Vector3.right; }
            
            Vector3 top = center + axis * (height / 2 - radius);
            Vector3 bottom = center - axis * (height / 2 - radius);
            Gizmos.DrawWireSphere(top, radius);
            Gizmos.DrawWireSphere(bottom, radius);
            
            DrawCapsuleConnectingLines(top, bottom, ortho1, ortho2, radius);
        }
        
        private void DrawCapsuleConnectingLines(Vector3 top, Vector3 bottom, Vector3 ortho1, Vector3 ortho2,
            float radius)
        {
            Gizmos.DrawLine(top + ortho1 * radius, bottom + ortho1 * radius);
            Gizmos.DrawLine(top - ortho1 * radius, bottom - ortho1 * radius);
            Gizmos.DrawLine(top + ortho2 * radius, bottom + ortho2 * radius);
            Gizmos.DrawLine(top - ortho2 * radius, bottom - ortho2 * radius);
        }
    }
}
#endif