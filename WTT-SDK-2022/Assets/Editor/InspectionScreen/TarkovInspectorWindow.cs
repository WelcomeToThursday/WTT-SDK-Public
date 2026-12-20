using System;
using System.Linq;
using System.Reflection;
using Sdk.Inspection;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Sdk.EditorTools
{
    public sealed class TarkovInspectorWindow : EditorWindow
    {
        // Unity's normal Inspector uses this internal visibility check for native
        // importer editors too; hideFlags alone do not cover those editors.
        private static readonly MethodInfo IsHiddenInInspector = typeof(EditorUtility).GetMethod(
            "IsHiddenInInspector", BindingFlags.Static | BindingFlags.NonPublic,
            null, new[] { typeof(Editor) }, null);

        private static readonly PropertyInfo FirstInspectedEditor = typeof(Editor).GetProperty(
            "firstInspectedEditor", BindingFlags.Instance | BindingFlags.NonPublic);

        [SerializeField] private bool showPreview = true;
        [SerializeField] private float previewHeight = 240f;
        private bool isLocked;
        private IMGUIContainer previewDivider;
        private IMGUIContainer previewToolbar;
        private IMGUIContainer bundleFooter;
        private float dragStartY;
        private float dragStartHeight;
        private ActiveEditorTracker tracker;
        private Editor[] editors = Array.Empty<Editor>();
        private Object[] inspected = Array.Empty<Object>();
        private InspectionScreenWindow prefabPreview;
        private IMGUIContainer previewArea;
        private VisualElement inspectorBody;
        private ScrollView inspectorScroll;
        private bool rebuildPending;
        private bool refreshPreviewPending;

        [MenuItem("Custom Windows/Tarkov Inspector")]
        public static void Open()
        {
            var window = GetWindow<TarkovInspectorWindow>();
            window.titleContent = new GUIContent("Tarkov Inspector");
            window.minSize = new Vector2(300, 350);
            window.prefabPreview?.SetEnvironment(InspectionSceneRegistry.DefaultId);
        }

        private void OnEnable()
        {
            tracker = new ActiveEditorTracker();
            AssemblyReloadEvents.beforeAssemblyReload += ReleaseEditors;
            Selection.selectionChanged += SelectionChanged;
            Undo.undoRedoPerformed += RequestRebuild;
            Undo.postprocessModifications += OnModified;
            rebuildPending = true;
        }

        public void CreateGUI()
        {
            rootVisualElement.Clear();
            rootVisualElement.Add(new IMGUIContainer(DrawInspectorToolbar));
            inspectorScroll = new ScrollView();
            inspectorScroll.style.minHeight = 60;
            inspectorScroll.style.flexGrow = 1;
            inspectorScroll.style.flexShrink = 1;
            inspectorBody = new VisualElement();
            inspectorScroll.Add(inspectorBody);
            rootVisualElement.Add(inspectorScroll);

            previewDivider = new IMGUIContainer(DrawPreviewDivider);
            previewDivider.style.height = 6;
            previewDivider.style.flexShrink = 0;
            rootVisualElement.Add(previewDivider);
            previewToolbar = new IMGUIContainer(DrawPreviewToolbar);
            previewToolbar.style.flexShrink = 0;
            rootVisualElement.Add(previewToolbar);
            previewArea = new IMGUIContainer(DrawPreview);
            previewArea.style.height = previewHeight;
            previewArea.style.flexShrink = 0;
            rootVisualElement.Add(previewArea);
            bundleFooter = new IMGUIContainer(DrawBundleFooter);
            bundleFooter.style.flexShrink = 0;
            rootVisualElement.Add(bundleFooter);
            rootVisualElement.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            rebuildPending = true;
        }

        private void DrawInspectorToolbar()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                GUILayout.Label("Inspector", EditorStyles.miniLabel);
                GUILayout.FlexibleSpace();
                using (new EditorGUI.DisabledScope(!isLocked && Selection.objects.Length == 0))
                {
                    bool next = GUILayout.Toggle(isLocked,
                        new GUIContent(isLocked ? "Locked" : "Lock", "Keep inspecting this selection while selecting other objects."),
                        EditorStyles.toolbarButton, GUILayout.Width(60));
                    if (next != isLocked)
                        SetLocked(next);
                }
            }
        }

        private void SetLocked(bool value)
        {
            if (value && rebuildPending)
            {
                rebuildPending = false;
                Rebuild();
            }
            isLocked = value;
            tracker.isLocked = value;
            RequestRebuild();
        }

        private void OnGeometryChanged(GeometryChangedEvent evt)
        {
            if (evt.target == rootVisualElement)
                SetPreviewHeight(previewHeight);
        }

        private void SetPreviewHeight(float height)
        {
            // Reserve room for the Inspector, toolbars and the bundle fields.
            float footerHeight = bundleFooter == null ? 0 : bundleFooter.resolvedStyle.height;
            if (float.IsNaN(footerHeight))
                footerHeight = 0;
            float available = rootVisualElement.contentRect.height;
            float maximum = available > 0 ? Mathf.Max(80, available - footerHeight - 130) : 600;
            previewHeight = Mathf.Clamp(height, 80, maximum);
            if (previewArea != null)
                previewArea.style.height = previewHeight;
            Repaint();
        }

        private void DrawPreviewDivider()
        {
            Rect rect = GUILayoutUtility.GetRect(1, 6, GUILayout.ExpandWidth(true));
            EditorGUIUtility.AddCursorRect(rect, MouseCursor.ResizeVertical);
            int control = GUIUtility.GetControlID(FocusType.Passive);
            Event evt = Event.current;
            switch (evt.GetTypeForControl(control))
            {
                case EventType.MouseDown:
                    if (evt.button == 0 && rect.Contains(evt.mousePosition))
                    {
                        GUIUtility.hotControl = control;
                        dragStartY = GUIUtility.GUIToScreenPoint(evt.mousePosition).y;
                        dragStartHeight = previewHeight;
                        evt.Use();
                    }
                    break;
                case EventType.MouseDrag:
                    if (GUIUtility.hotControl == control)
                    {
                        float currentY = GUIUtility.GUIToScreenPoint(evt.mousePosition).y;
                        SetPreviewHeight(dragStartHeight + dragStartY - currentY);
                        evt.Use();
                    }
                    break;
                case EventType.MouseUp:
                    if (GUIUtility.hotControl == control && evt.button == 0)
                    {
                        GUIUtility.hotControl = 0;
                        evt.Use();
                    }
                    break;
                case EventType.Repaint:
                    EditorGUI.DrawRect(rect, new Color(0.15f, 0.15f, 0.15f));
                    EditorGUI.DrawRect(new Rect(rect.center.x - 12, rect.center.y, 24, 1),
                        new Color(0.5f, 0.5f, 0.5f));
                    break;
            }
        }

        private void SelectionChanged()
        {
            if (isLocked)
                return;
            inspectorScroll?.ScrollTo(inspectorBody);
            RequestRebuild();
        }

        private void RequestRebuild()
        {
            rebuildPending = true;
            Repaint();
        }

        private UndoPropertyModification[] OnModified(UndoPropertyModification[] modifications)
        {
            if (inspected.Length == 1 && inspected[0] is GameObject source)
            {
                foreach (var modification in modifications)
                {
                    Object target = modification.currentValue.target;
                    GameObject changed = target as GameObject ?? (target as Component)?.gameObject;
                    if (changed != null && (changed == source || changed.transform.IsChildOf(source.transform)))
                    {
                        refreshPreviewPending = true;
                        break;
                    }
                }
            }
            return modifications;
        }

        private void Update()
        {
            if (inspectorBody == null || tracker == null)
                return;
            if (rebuildPending)
            {
                rebuildPending = false;
                Rebuild();
            }
            if (refreshPreviewPending)
            {
                refreshPreviewPending = false;
                if (prefabPreview != null && inspected.Length == 1)
                    prefabPreview.SetItem(inspected[0] as GameObject);
            }
        }

        private void OnProjectChange() => RequestRebuild();
        private void OnInspectorUpdate() => Repaint();

        private void Rebuild()
        {
            Object previousItem = prefabPreview != null && inspected.Length == 1 ? inspected[0] : null;
            string previousEnvironment = prefabPreview != null ? prefabPreview.EnvironmentId : InspectionSceneRegistry.DefaultId;
            inspectorBody.Clear();
            tracker.ForceRebuild();
            editors = tracker.activeEditors.Where(editor => editor != null && editor.target != null).ToArray();
            inspected = (isLocked ? inspected : Selection.objects).Where(target => target != null).ToArray();

            if (prefabPreview != null)
                DestroyImmediate(prefabPreview);
            prefabPreview = null;

            if (inspected.Length == 1 && inspected[0] is GameObject prefab &&
                EditorUtility.IsPersistent(prefab) && PrefabUtility.IsPartOfPrefabAsset(prefab))
            {
                prefabPreview = CreateInstance<InspectionScreenWindow>();
                prefabPreview.hideFlags = HideFlags.HideAndDontSave;
                prefabPreview.SetItem(prefab);
                if (previousItem == prefab)
                    prefabPreview.SetEnvironment(previousEnvironment);
            }

            int visibleEditors = 0;
            foreach (Editor editor in editors)
            {
                FirstInspectedEditor?.SetValue(editor, false);
                if (!ShouldDrawEditor(editor))
                    continue;
                // MaterialEditor uses this same flag in Unity's Inspector to draw
                // a main asset header without the embedded-material foldout.
                FirstInspectedEditor?.SetValue(editor, visibleEditors == 0);
                visibleEditors++;
                var body = new InspectorElement(editor);
                if (editor.target is Component)
                {
                    bool expanded = true;
                    var header = new IMGUIContainer(() =>
                    {
                        expanded = EditorGUILayout.InspectorTitlebar(expanded, editor.targets);
                        body.style.display = expanded ? DisplayStyle.Flex : DisplayStyle.None;
                    });
                    inspectorBody.Add(header);
                }
                else
                {
                    inspectorBody.Add(new IMGUIContainer(() =>
                    {
                        bool previous = InspectorBundleHeader.SuppressHeader;
                        try
                        {
                            InspectorBundleHeader.SuppressHeader = true;
                            editor.DrawHeader();
                        }
                        finally
                        {
                            InspectorBundleHeader.SuppressHeader = previous;
                        }
                    }));
                }
                inspectorBody.Add(body);
            }
            if (visibleEditors == 0)
                inspectorBody.Add(new Label("Select an object or asset to inspect."));
            UpdatePreviewVisibility();
            Repaint();
        }

        private bool ShouldDrawEditor(Editor editor)
        {
            if (IsHiddenInInspector != null && (bool)IsHiddenInInspector.Invoke(null, new object[] { editor }))
                return false;
            if ((editor.hideFlags & HideFlags.HideInInspector) != 0 ||
                (editor.target.hideFlags & HideFlags.HideInInspector) != 0)
                return false;
            if (editor.target.GetType() == typeof(AssetImporter))
                return false;

            // Texture importer editors already contain the editable settings. The
            // imported Texture editor stays alive for its native preview only.
            var importer = editors.FirstOrDefault() as AssetImporterEditor;
            return editor == importer || importer == null || importer.showImportedObject;
        }

        private Editor NativePreview()
        {
            return editors.FirstOrDefault(editor => editor != null && editor.target != null && editor.HasPreviewGUI());
        }

        private void DrawPreviewToolbar()
        {
            if (prefabPreview == null && NativePreview() == null)
                return;
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                bool next = GUILayout.Toggle(showPreview, prefabPreview != null ? "Item Preview" : "Preview",
                    EditorStyles.toolbarButton);
                if (next != showPreview)
                {
                    showPreview = next;
                    UpdatePreviewVisibility();
                }
                GUILayout.FlexibleSpace();
                if (prefabPreview != null)
                {
                    if (GUILayout.Button("Reset", EditorStyles.toolbarButton))
                        prefabPreview.ResetEmbeddedView();
                }
                else if (showPreview)
                {
                    NativePreview()?.OnPreviewSettings();
                }
            }
            if (prefabPreview != null && showPreview)
                DrawSceneSelector();
        }

        private void DrawSceneSelector()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                prefabPreview.DrawEnvironmentSelector();
            }
        }

        private void UpdatePreviewVisibility()
        {
            bool hasPreview = prefabPreview != null || NativePreview() != null;
            DisplayStyle display = showPreview && hasPreview ? DisplayStyle.Flex : DisplayStyle.None;
            if (previewArea != null)
                previewArea.style.display = display;
            if (previewDivider != null)
                previewDivider.style.display = display;
            if (previewToolbar != null)
                previewToolbar.style.display = hasPreview ? DisplayStyle.Flex : DisplayStyle.None;
            SetPreviewHeight(previewHeight);
        }

        private void DrawPreview()
        {
            Rect area = GUILayoutUtility.GetRect(1, previewHeight, GUILayout.ExpandWidth(true));
            if (prefabPreview != null)
                prefabPreview.DrawEmbeddedPreview(area);
            else
                NativePreview()?.OnInteractivePreviewGUI(area, EditorStyles.helpBox);
            if (Event.current.type != EventType.Repaint && Event.current.type != EventType.Layout)
                Repaint();
        }

        private void DrawBundleFooter()
        {
            InspectorBundleHeader.DrawControls(inspected);
        }

        private void OnDisable()
        {
            AssemblyReloadEvents.beforeAssemblyReload -= ReleaseEditors;
            Selection.selectionChanged -= SelectionChanged;
            Undo.undoRedoPerformed -= RequestRebuild;
            Undo.postprocessModifications -= OnModified;
            rootVisualElement.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            ReleaseEditors();
        }

        private void ReleaseEditors()
        {
            // Importer editors receive OnDisable during reload. Destroy them first so
            // the tracker does not disable the same importer a second time afterward.
            inspectorBody?.Clear();
            isLocked = false;
            if (prefabPreview != null)
                DestroyImmediate(prefabPreview);
            prefabPreview = null;
            editors = Array.Empty<Editor>();
            tracker?.Destroy();
            tracker = null;
        }
    }
}
