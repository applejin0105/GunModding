using UnityEditor;

namespace Editors.Maker.FolderDescription
{
    [CustomEditor(typeof(DefaultAsset))]
    public class FolderInspectorWithDescription : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            string path = AssetDatabase.GetAssetPath(target);

            if (AssetDatabase.IsValidFolder(path))
            {
                string[] guids = AssetDatabase.FindAssets("t:FolderDescription", new[] { path });
                if (guids.Length > 0)
                {
                    var asset = AssetDatabase.LoadAssetAtPath<FolderDescription>(AssetDatabase.GUIDToAssetPath(guids[0]));
                    if (asset != null)
                    {
                        EditorGUILayout.LabelField("📂 폴더 설명", EditorStyles.boldLabel);
                        asset.description = EditorGUILayout.TextArea(asset.description);
                        EditorUtility.SetDirty(asset);
                        return;
                    }
                }

                EditorGUILayout.HelpBox("설명이 없습니다. 우클릭 -> Add Folder Description.", MessageType.Info);
            }
            else
            {
                base.OnInspectorGUI();
            }
        }
    }
}