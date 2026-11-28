using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Mwm.Scene.Editor
{
    [CustomEditor(typeof(AutoSceneLoader))]
    internal sealed class AutoSceneLoaderEditor : UnityEditor.Editor
    {
        private const string DestinationProperty = "destinationScene";
        private const string SceneExtension = ".unity";

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            SerializedProperty destination = serializedObject.FindProperty(DestinationProperty);
            SceneAsset current = FindScene(destination.stringValue);

            EditorGUI.BeginChangeCheck();
            var selected = (SceneAsset)EditorGUILayout.ObjectField(
                "Destination Scene", current, typeof(SceneAsset), false);
            if (EditorGUI.EndChangeCheck())
            {
                destination.stringValue = selected
                    ? RemoveSceneExtension(AssetDatabase.GetAssetPath(selected))
                    : string.Empty;
            }

            if (selected)
            {
                string path = AssetDatabase.GetAssetPath(selected);
                if (!EditorBuildSettings.scenes.Any(scene => scene.enabled && scene.path == path))
                    EditorGUILayout.HelpBox("Enable this scene in the active build profile.", MessageType.Warning);
            }
            else if (!string.IsNullOrEmpty(destination.stringValue))
            {
                EditorGUILayout.HelpBox(
                    $"Stored destination: {destination.stringValue}. Select the scene asset to update it.",
                    MessageType.Warning);
            }

            DrawPropertiesExcluding(serializedObject, "m_Script", DestinationProperty);
            serializedObject.ApplyModifiedProperties();
        }

        private static SceneAsset FindScene(string destination)
        {
            if (string.IsNullOrEmpty(destination))
                return null;

            string path = RemoveSceneExtension(destination);
            var asset = AssetDatabase.LoadAssetAtPath<SceneAsset>(path + SceneExtension);
            if (asset)
                return asset;

            // A destination saved by an earlier version may contain only the scene name.
            string[] matches = EditorBuildSettings.scenes
                .Where(scene => scene.enabled &&
                    string.Equals(Path.GetFileNameWithoutExtension(scene.path), path,
                        StringComparison.OrdinalIgnoreCase))
                .Select(scene => scene.path)
                .Take(2)
                .ToArray();
            return matches.Length == 1 ? AssetDatabase.LoadAssetAtPath<SceneAsset>(matches[0]) : null;
        }

        private static string RemoveSceneExtension(string path)
        {
            return path.EndsWith(SceneExtension, StringComparison.OrdinalIgnoreCase)
                ? path.Substring(0, path.Length - SceneExtension.Length)
                : path;
        }
    }
}
