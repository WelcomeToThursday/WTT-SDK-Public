using System;
using UnityEditor;
using UnityEngine;

// Editor-only: preview objects and materials are temporary and never saved to assets.
public sealed class HotObjectEditorWindow : EditorWindow
{
    [SerializeField] private HotObject target;
    [SerializeField] private float heatPercent;
    [SerializeField] private bool heatEnabled = true;
    [SerializeField] private float visibleFactor = 1f;
    [SerializeField] private float thermalFactor = 1f;
    private SerializedObject settings;
    private PreviewRenderUtility preview;
    private GameObject model;
    private Renderer modelRenderer;
    private Renderer sourceRenderer;
    private Material[] originals;
    private Material[] temporaryMaterials;
    private Mesh bakedMesh;
    private Mesh sourceMesh;
    private Vector2 scroll;
    private bool previewDirty = true;
    private Texture cachedPreview;
    private string previewError;
    private Vector2Int cachedSize;
    private const int MaximumPreviewPixels = 512;
    private static readonly Vector2 WindowSize = new Vector2(960, 753);
    private const float SettingsPanelWidth = 430f;
    private const float PreviewSide = 520f;
    private static readonly Quaternion InitialViewRotation = Quaternion.LookRotation(-new Vector3(1, 0.4f, -1).normalized, Vector3.up);
    [SerializeField] private Quaternion viewRotation = InitialViewRotation;
    [SerializeField] private float zoom = 1f;
    private Vector2 previousDragPosition;
    private int dragControl;

    private void ResetView()
    {
        viewRotation = InitialViewRotation;
        zoom = 1f;
        previewDirty = true;
        previewError = null;
        Repaint();
    }
    private void ReleaseMouse()
    {
        if (dragControl != 0 && GUIUtility.hotControl == dragControl) GUIUtility.hotControl = 0;
        dragControl = 0;
    }
    private void OnLostFocus() { ReleaseMouse(); }

    private void RotateView(Vector2 from, Vector2 to, Rect rect)
    {
        // Relative rolling-trackball rotation has no virtual sphere edge or pole limit.
        // Camera-local axes follow the current orientation, preserving accumulated roll.
        Vector2 movement = to - from;
        if (movement.sqrMagnitude < 0.000001f) return;
        float sensitivity = 180f / Mathf.Max(Mathf.Min(rect.width, rect.height), 1f);
        Vector3 axis = new Vector3(movement.y, movement.x, 0).normalized;
        Quaternion delta = Quaternion.AngleAxis(movement.magnitude * sensitivity, axis);
        viewRotation = (viewRotation * delta).normalized;
        previewDirty = true;
        Repaint();
    }
    private void ZoomView(float wheelDelta)
    {
        zoom = Mathf.Clamp(zoom * Mathf.Exp(Mathf.Clamp(wheelDelta, -20f, 20f) * 0.08f), 0.2f, 5f);
        previewDirty = true;
        Repaint();
    }
    private void HandlePreviewInput(Rect rect)
    {
        int control = GUIUtility.GetControlID("HotObjectTrackball".GetHashCode(), FocusType.Passive, rect);
        Event e = Event.current;
        switch (e.GetTypeForControl(control))
        {
            case EventType.MouseDown:
                if (e.button != 0 || !rect.Contains(e.mousePosition)) break;
                GUIUtility.hotControl = control;
                GUIUtility.keyboardControl = 0;
                dragControl = control;
                previousDragPosition = e.mousePosition;
                e.Use();
                break;
            case EventType.MouseDrag:
                if (GUIUtility.hotControl != control || e.button != 0) break;
                RotateView(previousDragPosition, e.mousePosition, rect);
                previousDragPosition = e.mousePosition;
                e.Use();
                break;
            case EventType.MouseUp:
                if (GUIUtility.hotControl != control || e.button != 0) break;
                ReleaseMouse();
                e.Use();
                break;
            case EventType.ScrollWheel:
                if (!rect.Contains(e.mousePosition)) break;
                ZoomView(e.delta.y);
                e.Use();
                break;
        }
    }

    [MenuItem("Custom Windows/Hot Object")]
    public static void Open() { GetWindow<HotObjectEditorWindow>("Hot Object"); }

    private void OnEnable()
    {
        // Unity hot reload can retain private state after native preview resources are gone.
        previewDirty = true;
        cachedSize = Vector2Int.zero;
        previewError = null;
        minSize = WindowSize;
        maxSize = WindowSize;
        var windowRect = position;
        windowRect.size = WindowSize;
        position = windowRect;
        Selection.selectionChanged += SelectionChanged;
        Undo.undoRedoPerformed += Refresh;
        AssemblyReloadEvents.beforeAssemblyReload += ReleasePreview;
        EditorApplication.playModeStateChanged += PlayModeChanged;
        if (!target) SelectionChanged();
    }
    private void OnDisable()
    {
        ReleaseMouse();
        Selection.selectionChanged -= SelectionChanged;
        Undo.undoRedoPerformed -= Refresh;
        AssemblyReloadEvents.beforeAssemblyReload -= ReleasePreview;
        EditorApplication.playModeStateChanged -= PlayModeChanged;
        try { ReleasePreview(); }
        finally
        {
            settings?.Dispose();
            settings = null;
        }
    }
    private void OnFocus()
    {
        previewDirty = true;
        Repaint();
    }
    private void SelectionChanged()
    {
        var selected = Selection.activeGameObject;
        var component = selected ? selected.GetComponent<HotObject>() : null;
        if (component) SetTarget(component);
    }
    private void SetTarget(HotObject value)
    {
        if (target == value && settings != null) return;
        ReleaseMouse();
        ReleasePreview();
        target = value;
        ResetView();
        settings?.Dispose();
        settings = value ? new SerializedObject(value) : null;
        Repaint();
    }
    private void Refresh() { ReleasePreview(); Repaint(); }
    private void PlayModeChanged(PlayModeStateChange state)
    {
        ReleaseMouse();
        Refresh();
    }

    private void OnGUI()
    {
        EditorGUI.BeginChangeCheck();
        var next = (HotObject)EditorGUILayout.ObjectField("Hot Object", target, typeof(HotObject), true);
        if (EditorGUI.EndChangeCheck()) SetTarget(next);
        if (!target)
        {
            if (preview != null) ReleasePreview();
            EditorGUILayout.HelpBox("Select a GameObject with HotObject, or assign its component above.", MessageType.Info);
            return;
        }
        if (settings == null || settings.targetObject != target)
        {
            settings?.Dispose();
            settings = new SerializedObject(target);
        }
        EditorGUI.BeginChangeCheck();
        using (new EditorGUILayout.HorizontalScope())
        {
            using (new EditorGUILayout.VerticalScope(GUILayout.Width(SettingsPanelWidth)))
            {
                scroll = EditorGUILayout.BeginScrollView(scroll);
                EditorGUILayout.LabelField("Saved component settings", EditorStyles.boldLabel);
                EditorGUILayout.HelpBox("Edits use normal Unity Undo and prefab overrides. Save the scene or prefab normally. The preview slider does not change the saved starting temperature.", MessageType.Info);
                settings.Update();
                var property = settings.GetIterator();
                bool children = true;
                while (property.NextVisible(children))
                {
                    children = false;
                    if (property.propertyPath == "m_Script") continue;
                    EditorGUILayout.PropertyField(property, true);
                }
                settings.ApplyModifiedProperties();
                EditorGUILayout.EndScrollView();
            }
            using (new EditorGUILayout.VerticalScope(GUILayout.Width(PreviewSide)))
            {
                EditorGUILayout.LabelField("Heat preview", EditorStyles.boldLabel);
                heatEnabled = EditorGUILayout.Toggle("Enable heat (USEHEAT)", heatEnabled);
                heatPercent = EditorGUILayout.Slider("Weapon heat (%)", heatPercent, 0, 100);
                float overheat = Mathf.Lerp(HotObject.MinimumWeaponOverheat, HotObject.MaximumWeaponOverheat, heatPercent / 100f);
                float temperature = HotObject.ConvertHeat2Celsio(overheat);
                EditorGUILayout.LabelField("Overheat", overheat.ToString("0.##") + " / 200");
                EditorGUILayout.LabelField("Shader temperature", temperature.ToString("0.###"));
                EditorGUILayout.HelpBox("0% = no heat glow. 100% = the game's maximum weapon heat.", MessageType.None);
                visibleFactor = Mathf.Max(0, EditorGUILayout.FloatField("Heat visible factor", visibleFactor));
                thermalFactor = Mathf.Max(0, EditorGUILayout.FloatField("Heat thermal factor", thermalFactor));
                if (GUILayout.Button("Reset view")) ResetView();
                EditorGUILayout.LabelField("Drag to rotate freely | Scroll to zoom", EditorStyles.miniLabel);
                Rect rect = GUILayoutUtility.GetRect(PreviewSide, PreviewSide,
                    GUILayout.Width(PreviewSide), GUILayout.Height(PreviewSide));
                HandlePreviewInput(rect);
                if (Event.current.type == EventType.Repaint) DrawPreview(rect);
                if (!string.IsNullOrEmpty(previewError)) EditorGUILayout.HelpBox(previewError, MessageType.Error);
                settings.Update();
                var ids = settings.FindProperty("materialsId");
                if (!target.IsApplyAllMaterials && ids.arraySize == 0)
                    EditorGUILayout.HelpBox("No material slots are selected. Enable \"Is Apply All Materials\" or add indices to Materials Id.", MessageType.Warning);
            }
        }
        if (EditorGUI.EndChangeCheck())
        {
            previewDirty = true;
            previewError = null;
            Repaint();
        }
    }

    private bool MaterialsChanged(Material[] current)
    {
        if (originals == null || current.Length != originals.Length) return true;
        for (int i = 0; i < current.Length; i++) if (current[i] != originals[i]) return true;
        return false;
    }
    private void EnsurePreview()
    {
        var renderer = target.GetComponent<Renderer>();
        var filter = target.GetComponent<MeshFilter>();
        var skin = renderer as SkinnedMeshRenderer;
        Mesh mesh = skin ? skin.sharedMesh : filter ? filter.sharedMesh : null;
        if (modelRenderer && sourceRenderer == renderer && sourceMesh == mesh && !MaterialsChanged(renderer.sharedMaterials)) return;
        ReleasePreview();
        if (!renderer || !mesh || (!(renderer is MeshRenderer) && !skin)) return;
        sourceRenderer = renderer;
        sourceMesh = mesh;
        preview = new PreviewRenderUtility();
        preview.cameraFieldOfView = 30;
        preview.camera.clearFlags = CameraClearFlags.SolidColor;
        preview.camera.backgroundColor = new Color(0.13f, 0.14f, 0.16f);
        preview.camera.allowHDR = true;
        preview.camera.allowMSAA = false;
        preview.camera.useOcclusionCulling = false;
        preview.camera.renderingPath = UnityEngine.RenderingPath.Forward;
        preview.ambientColor = new Color(0.25f, 0.25f, 0.25f);
        preview.lights[0].shadows = LightShadows.None;
        preview.lights[1].shadows = LightShadows.None;
        preview.lights[0].intensity = 1.1f;
        preview.lights[0].transform.rotation = Quaternion.Euler(35, 30, 0);
        preview.lights[1].intensity = 0.5f;
        preview.lights[1].transform.rotation = Quaternion.Euler(340, 210, 0);
        model = new GameObject("Hot Object Preview") { hideFlags = HideFlags.HideAndDontSave };
        model.transform.rotation = target.transform.rotation;
        model.transform.localScale = target.transform.lossyScale;
        if (skin)
        {
            bakedMesh = new Mesh { hideFlags = HideFlags.HideAndDontSave };
            skin.BakeMesh(bakedMesh);
            mesh = bakedMesh;
        }
        model.AddComponent<MeshFilter>().sharedMesh = mesh;
        modelRenderer = model.AddComponent<MeshRenderer>();
        originals = renderer.sharedMaterials;
        temporaryMaterials = new Material[originals.Length];
        for (int i = 0; i < originals.Length; i++)
            if (originals[i]) temporaryMaterials[i] = new Material(originals[i]) { hideFlags = HideFlags.HideAndDontSave };
        modelRenderer.sharedMaterials = temporaryMaterials;
        preview.AddSingleGO(model);
    }
    private void UpdatePreview(float temperature)
    {
        model.transform.rotation = target.transform.rotation;
        model.transform.localScale = target.transform.lossyScale;
        // Skinned meshes are a fixed snapshot, baked only when the preview is built.
        // Reopening the window or switching targets captures a new pose.
        var block = new MaterialPropertyBlock();
        for (int i = 0; i < temporaryMaterials.Length; i++)
        {
            var material = temporaryMaterials[i];
            if (material)
            {
                material.CopyPropertiesFromMaterial(originals[i]);
                if (heatEnabled) material.EnableKeyword("USEHEAT"); else material.DisableKeyword("USEHEAT");
                if (material.HasProperty("USEHEAT")) material.SetFloat("USEHEAT", heatEnabled ? 1 : 0);
                // Rain and thermal vision are excluded from this isolated heat view.
                material.DisableKeyword("Rain");
            }
            block.Clear();
            sourceRenderer.GetPropertyBlock(block, i);
            if (block.isEmpty) sourceRenderer.GetPropertyBlock(block);
            block.SetFloat("_ThermalVisionOn", 0);
            modelRenderer.SetPropertyBlock(block, i);
        }
        target.ApplyHeatSettings(modelRenderer, temperature, visibleFactor, thermalFactor);
    }
    private void DrawPreview(Rect rect)
    {
        if (rect.width < 1 || rect.height < 1) return;
        // Render into a bounded texture, independent of docking size and display DPI.
        float pixelScale = Mathf.Max(EditorGUIUtility.pixelsPerPoint, 1f);
        float scale = Mathf.Min(1f, MaximumPreviewPixels / (Mathf.Max(rect.width, rect.height) * pixelScale));
        var size = new Vector2Int(Mathf.Max(1, Mathf.RoundToInt(rect.width * scale * pixelScale)),
            Mathf.Max(1, Mathf.RoundToInt(rect.height * scale * pixelScale)));
        // Hover and unrelated GUI repaints only draw the cached image.
        if (previewError == null && (previewDirty || size != cachedSize) && !EditorApplication.isCompiling && !EditorApplication.isPlayingOrWillChangePlaymode)
        {
            bool began = false;
            try
            {
                EnsurePreview();
                if (!modelRenderer) throw new InvalidOperationException("Preview requires a MeshRenderer with a mesh, or a SkinnedMeshRenderer.");
                float overheat = Mathf.Lerp(HotObject.MinimumWeaponOverheat, HotObject.MaximumWeaponOverheat, heatPercent / 100f);
                UpdatePreview(HotObject.ConvertHeat2Celsio(overheat));
                Bounds bounds = modelRenderer.bounds;
                float radius = Mathf.Max(bounds.extents.magnitude, 0.001f);
                if (!Finite(radius) || !Finite(bounds.center.x) || !Finite(bounds.center.y) || !Finite(bounds.center.z))
                    throw new InvalidOperationException("The mesh bounds or transform contain invalid values.");
                float aspect = (float)size.x / size.y;
                float distance = radius / Mathf.Sin(Mathf.Atan(Mathf.Tan(15 * Mathf.Deg2Rad) * Mathf.Min(aspect, 1))) * 1.1f;
                var camera = preview.camera;
                camera.aspect = aspect;
                distance *= zoom;
                if (!Finite(distance) || !Finite(distance + radius * 3))
                    throw new InvalidOperationException("The camera distance is outside the supported range.");
                camera.transform.rotation = viewRotation;
                camera.transform.position = bounds.center - camera.transform.forward * distance;
                camera.nearClipPlane = Mathf.Max(0.0001f, distance - radius * 1.5f);
                camera.farClipPlane = distance + radius * 3;
                preview.BeginPreview(new Rect(0, 0, size.x / pixelScale, size.y / pixelScale), GUIStyle.none);
                began = true;
                preview.Render();
            }
            catch (Exception error)
            {
                previewError = "Preview unavailable: " + error.Message;
                Debug.LogException(error);
            }
            finally
            {
                // Always restore Unity's preview render state, including on managed exceptions.
                if (began)
                {
                    try { cachedPreview = preview.EndPreview(); }
                    catch (Exception error)
                    {
                        cachedPreview = null;
                        previewError = "Preview unavailable: " + error.Message;
                        Debug.LogException(error);
                    }
                }
            }
            cachedSize = size;
            previewDirty = false;
        }
        if (cachedPreview) GUI.DrawTexture(rect, cachedPreview, ScaleMode.ScaleToFit, false);
    }
    private static bool Finite(float value) { return !float.IsNaN(value) && !float.IsInfinity(value); }
    private void ReleasePreview()
    {
        // EndPreview returns a borrowed texture owned by PreviewRenderUtility.
        // Cleanup releases that texture together with the camera, lights and scene.
        cachedPreview = null;
        previewDirty = true;
        previewError = null;
        cachedSize = Vector2Int.zero;
        var oldPreview = preview;
        var oldModel = model;
        var oldMaterials = temporaryMaterials;
        var oldMesh = bakedMesh;
        preview = null;
        model = null; modelRenderer = null; sourceRenderer = null; sourceMesh = null;
        temporaryMaterials = null; originals = null; bakedMesh = null;
        try
        {
            oldPreview?.Cleanup();
        }
        finally
        {
            // Cleanup normally destroys the managed model with its preview scene.
            // This also handles a model created before AddSingleGO succeeded.
            if (oldModel) DestroyImmediate(oldModel);
            if (oldMaterials != null)
                foreach (var material in oldMaterials) if (material) DestroyImmediate(material);
            if (oldMesh) DestroyImmediate(oldMesh);
        }
    }
}
