#if UNITY_EDITOR

using UnityEngine;
using UnityEditorInternal;
using UnityEditor;

namespace Editors.Maker
{
    public class LayerMaker : MonoBehaviour
    {
        public static void MakeLayer(string layer)
        {
            SerializedObject layerManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layersProp = layerManager.FindProperty("layers");
            
            if(IsLayerExists(layersProp, layer) || string.IsNullOrEmpty(layer)) return;

            for (int i = 8; i < layersProp.arraySize; i++)
            {
                SerializedProperty layerSP = layersProp.GetArrayElementAtIndex(i);
                if (string.IsNullOrEmpty(layerSP.stringValue))
                {
                    layerSP.stringValue = layer;
                    layerManager.ApplyModifiedProperties();
                    return;
                }
            }
            
        }

        private static bool IsLayerExists(SerializedProperty layersProp,string layer)
        {

            for (int i = 0; i < layersProp.arraySize; i++)
            {
                SerializedProperty layerSP = layersProp.GetArrayElementAtIndex(i);
                if (layerSP.stringValue == layer)
                {
                    return true;
                }
            }
            return false;
        }
    }
}

#endif