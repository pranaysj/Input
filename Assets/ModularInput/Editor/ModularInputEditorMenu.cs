using UnityEditor;
using UnityEngine;

namespace ModularInput.Editor
{
    /// <summary>
    /// Editor convenience utilities to scaffold config assets or scene managers with one click.
    /// </summary>
    public static class ModularInputEditorMenu
    {
        [MenuItem("Tools/Modular Input/Create Touch Input Config")]
        public static void CreateTouchInputConfig()
        {
            var asset = ScriptableObject.CreateInstance<TouchInputConfig>();
            ProjectWindowUtil.CreateAsset(asset, "TouchInputConfig.asset");
        }

        [MenuItem("Tools/Modular Input/Create Touch Input Channel Set")]
        public static void CreateTouchChannelSet()
        {
            var asset = ScriptableObject.CreateInstance<TouchInputChannelSetSO>();
            ProjectWindowUtil.CreateAsset(asset, "TouchInputChannelSet.asset");
        }

        [MenuItem("Tools/Modular Input/Add Mobile Touch Input Manager to Scene")]
        public static void AddManagerToScene()
        {
            var existing = Object.FindAnyObjectByType<MobileTouchInputManager>();
            if (existing != null)
            {
                Selection.activeGameObject = existing.gameObject;
                return;
            }

            var go = new GameObject("MobileTouchInputManager");
            Undo.RegisterCreatedObjectUndo(go, "Create MobileTouchInputManager");
            go.AddComponent<MobileTouchInputManager>();
            Selection.activeGameObject = go;
        }
    }
}

