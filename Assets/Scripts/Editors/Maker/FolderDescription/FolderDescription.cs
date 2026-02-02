using UnityEngine;

namespace Editors.Maker.FolderDescription
{
    [System.Serializable]
    public class FolderDescription : ScriptableObject
    {
        public string folderPath;
        [TextArea]
        public string description;
    }
}
