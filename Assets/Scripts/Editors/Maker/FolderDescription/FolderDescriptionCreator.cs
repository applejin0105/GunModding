using System.IO;
using UnityEditor;
using UnityEngine;

namespace Editors.Maker.FolderDescription
{
    public class FolderDescriptionCreator
    {
        [MenuItem("Assets/Add Folder Description")]
        private static void AddFolderDescription()
        {
            string path = AssetDatabase.GetAssetPath(Selection.activeObject);

            if (!AssetDatabase.IsValidFolder(path))
            {
                EditorUtility.DisplayDialog("폴더가 아닙니다.", "폴더를 선택하세요.", "확인");
                return;
            }
            
            FolderDescription desc = ScriptableObject.CreateInstance<FolderDescription>();
            desc.folderPath = path;
            desc.description = "이곳에 폴더 설명을 작성하세요.";
            
            string assetPath = Path.Combine(path, "FolderDescription.asset");
            AssetDatabase.CreateAsset(desc, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            
            Selection.activeObject = desc;
        }
    }
}