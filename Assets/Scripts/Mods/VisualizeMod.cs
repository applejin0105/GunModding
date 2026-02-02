using System.Linq;
using Tests;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

// Tests 파일에 있는 Visualizer 들을 띄운다.
namespace Mods
{
    [RequireComponent(typeof(BoneGizmoVisualizer))]
    [RequireComponent(typeof(ColliderVisualizer))]
    [RequireComponent(typeof(GroundCheckerVisualizer))]
    public class VisualizeMod : MonoBehaviour
    {
        private static string tag = "VisualizeMod";

        [MenuItem("Mods/VisualizeMod")]
        public static void Visualize()
        {
            Transform target = Selection.activeTransform;

            switch (target)
            {
                case null:
                    Debug.LogWarning("아무것도 선택되지 않았습니다.");
                    return;
                case not null:
                    if (target.CompareTag("CharacterSkeleton"))
                    {
                        Debug.LogWarning("CharacterSkeleton이 아닙니다.");
                        return;
                    }
                    break;
            }

            if (target.GetComponent<BoneGizmoVisualizer>() == null)
                target.AddComponent<BoneGizmoVisualizer>();
            if (target.GetComponent<ColliderVisualizer>() == null)
                target.AddComponent<ColliderVisualizer>();
            if (target.GetComponent<GroundCheckerVisualizer>() == null)
                target.AddComponent<GroundCheckerVisualizer>();
        }
    }
}