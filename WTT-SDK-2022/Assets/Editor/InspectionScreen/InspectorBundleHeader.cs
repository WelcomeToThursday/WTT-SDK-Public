using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Sdk.EditorTools
{
    [InitializeOnLoad]
    internal static class InspectorBundleHeader
    {
        static InspectorBundleHeader()
        {
            Editor.finishedDefaultHeaderGUI -= Draw;
            Editor.finishedDefaultHeaderGUI += Draw;
        }

        internal static bool SuppressHeader { get; set; }

        private static void Draw(Editor editor)
        {
            if (!SuppressHeader)
                DrawControls(editor.targets);
        }

        internal static void DrawControls(UnityEngine.Object[] targets)
        {
            var importers = targets
                .Where(target => target != null && EditorUtility.IsPersistent(target))
                .Select(AssetDatabase.GetAssetPath)
                .Where(path => path.StartsWith("Assets/", StringComparison.Ordinal))
                .Distinct()
                .Select(AssetImporter.GetAtPath)
                .Where(importer => importer != null)
                .ToArray();

            if (importers.Length == 0)
                return;

            // MaterialEditor and ShaderGUI can leave different GUI widths behind.
            // Give these shared controls their own layout and restore the caller's state.
            float previousLabelWidth = EditorGUIUtility.labelWidth;
            float previousFieldWidth = EditorGUIUtility.fieldWidth;
            bool previousWideMode = EditorGUIUtility.wideMode;
            int previousIndent = EditorGUI.indentLevel;
            try
            {
                EditorGUIUtility.labelWidth = 90f;
                EditorGUIUtility.fieldWidth = 50f;
                EditorGUIUtility.wideMode = true;
                EditorGUI.indentLevel = 0;
                EditorGUILayout.Space(3);
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox, GUILayout.ExpandWidth(true)))
                {
                    DrawField("AssetBundle", importers, false);
                    DrawField("Variant", importers, true);
                }
            }
            finally
            {
                EditorGUIUtility.labelWidth = previousLabelWidth;
                EditorGUIUtility.fieldWidth = previousFieldWidth;
                EditorGUIUtility.wideMode = previousWideMode;
                EditorGUI.indentLevel = previousIndent;
            }
        }

        private static void DrawField(string label, AssetImporter[] importers, bool variant)
        {
            string current = variant ? importers[0].assetBundleVariant : importers[0].assetBundleName;
            bool mixed = importers.Any(importer =>
                (variant ? importer.assetBundleVariant : importer.assetBundleName) != current);
            bool previousMixed = EditorGUI.showMixedValue;
            try
            {
                EditorGUI.showMixedValue = mixed;
                {
                    Rect row = EditorGUILayout.GetControlRect(true, EditorGUIUtility.singleLineHeight, GUILayout.ExpandWidth(true));
                    Rect content = EditorGUI.PrefixLabel(row, new GUIContent(label));
                    Rect dropdown = new Rect(content.x, content.y, 24f, content.height);
                    Rect textField = new Rect(dropdown.xMax + 3f, content.y,
                        Mathf.Max(0f, content.width - 27f), content.height);

                    EditorGUI.BeginChangeCheck();
                    string next = EditorGUI.DelayedTextField(textField, current);
                    if (EditorGUI.EndChangeCheck())
                        Apply(importers, next, variant);

                    if (GUI.Button(dropdown, new GUIContent("▾", "Choose an existing value or clear this assignment"),
                        EditorStyles.miniButton))
                    {
                        var menu = new GenericMenu();
                        menu.AddItem(new GUIContent("None"), !mixed && string.IsNullOrEmpty(current),
                            () => Apply(importers, "", variant));
                        string[] values = AssetDatabase.GetAllAssetBundleNames()
                            .SelectMany(AssetDatabase.GetAssetPathsFromAssetBundle)
                            .Distinct()
                            .Select(AssetImporter.GetAtPath)
                            .Where(importer => importer != null)
                            .Select(importer => variant ? importer.assetBundleVariant : importer.assetBundleName)
                            .Distinct()
                            .ToArray();
                        foreach (string value in values.Where(value => !string.IsNullOrEmpty(value)).OrderBy(value => value))
                        {
                            string selected = value;
                            menu.AddItem(new GUIContent(selected), !mixed && current == selected,
                                () => Apply(importers, selected, variant));
                        }
                        menu.DropDown(new Rect(dropdown.xMax, dropdown.y, 0f, dropdown.height));
                    }
                }
            }
            finally
            {
                EditorGUI.showMixedValue = previousMixed;
            }
        }

        internal static void Apply(AssetImporter[] importers, string value, bool variant)
        {
            value = value.Trim();
            if (variant && value.Length > 0 && importers.Any(importer => string.IsNullOrEmpty(importer.assetBundleName)))
            {
                EditorUtility.DisplayDialog("AssetBundle variant", "Assign an AssetBundle name before setting a variant.", "OK");
                return;
            }

            var changed = importers.Where(importer => importer != null &&
                (variant ? importer.assetBundleVariant : importer.assetBundleName) != value).ToArray();
            if (changed.Length == 0)
                return;

            Undo.RecordObjects(changed, variant ? "Set AssetBundle Variant" : "Set AssetBundle Name");
            foreach (var importer in changed)
            {
                string name = variant ? importer.assetBundleName : value;
                string bundleVariant = variant ? value : importer.assetBundleVariant;
                if (string.IsNullOrEmpty(name))
                    bundleVariant = "";
                importer.SetAssetBundleNameAndVariant(name, bundleVariant);
                AssetDatabase.WriteImportSettingsIfDirty(importer.assetPath);
            }
            EditorApplication.RepaintProjectWindow();
        }
    }
}

