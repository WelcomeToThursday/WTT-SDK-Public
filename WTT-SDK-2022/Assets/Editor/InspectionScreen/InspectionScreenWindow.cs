using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sdk.Inspection
{
    public sealed class InspectionScreenWindow : EditorWindow
    {
        // Unity 2022 exposes isolated scene-file loading internally; normal additive
        // loading would affect the user's open scene setup.
        private static readonly MethodInfo OpenPreviewSceneMethod = typeof(EditorSceneManager).GetMethod(
            "OpenPreviewScene", BindingFlags.Static | BindingFlags.NonPublic,
            null, new[] { typeof(string) }, null);

        private string environmentId = InspectionSceneRegistry.DefaultId;
        private string loadedEnvironmentId;
        internal string EnvironmentId => environmentId;
        private InspectionSceneRegistry.Definition Environment => InspectionSceneRegistry.Instance.Get(environmentId);
        private const float MinimumDistance = 0.45f;
        private const float MaximumDistance = 2.7f;

        [SerializeField] private GameObject item;
        private Scene scene;
        private Camera previewCamera;
        private Light[] previewLights = Array.Empty<Light>();
        private bool[] previewLightStates = Array.Empty<bool>();
        private Transform orbit;
        private InspectionEnvironmentOrbit environmentOrbit;
        private Vector2 environmentAngles;
        private int dragButton = -1;
        private int dragControl;
        private bool hasFramedView;
        private bool IsInspectionScene => environmentId == InspectionSceneRegistry.DefaultId;
        private RenderTexture target;
        private Bounds bounds;
        private Vector2 angles;
        private float distance;
        private float aspect;
        private string error;
        private bool fitOnRender;
        private bool renderPending;
        private bool itemChanged;

        [MenuItem("Custom Windows/Tarkov Inspection Screen")]
        public static void ShowWindow()
        {
            var window = GetWindow<InspectionScreenWindow>();
            window.titleContent = new GUIContent("Tarkov Inspection Screen");
            window.minSize = new Vector2(420, 300);
            window.SetEnvironment(InspectionSceneRegistry.DefaultId);
        }

        [MenuItem("GameObject/Preview in Inspection Screen", false, 35)]
        private static void PreviewSelection()
        {
            ShowWindow();
            GetWindow<InspectionScreenWindow>().SetItem(Selection.activeGameObject);
        }

        [MenuItem("GameObject/Preview in Inspection Screen", true)]
        private static bool HasSelection() => Selection.activeGameObject != null;

        private void OnEnable()
        {
            environmentId = InspectionSceneRegistry.DefaultId;
            Undo.undoRedoPerformed += Reload;
            Undo.postprocessModifications += OnItemModified;
            EditorApplication.playModeStateChanged += OnPlayModeChange;
            Reload();
        }

        private void OnDisable()
        {
            Undo.undoRedoPerformed -= Reload;
            Undo.postprocessModifications -= OnItemModified;
            EditorApplication.playModeStateChanged -= OnPlayModeChange;
            EndDrag();
            SetPreviewLightsEnabled(false);
            environmentOrbit?.Dispose();
            environmentOrbit = null;
            ReleaseTarget();
            if (scene.IsValid())
                EditorSceneManager.ClosePreviewScene(scene);
        }

        private void OnPlayModeChange(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.EnteredEditMode || change == PlayModeStateChange.EnteredPlayMode)
                Reload();
        }

        private UndoPropertyModification[] OnItemModified(UndoPropertyModification[] modifications)
        {
            if (item == null)
                return modifications;

            foreach (var modification in modifications)
            {
                if (modification.currentValue.target is PreviewPivot pivot && pivot.gameObject == item)
                {
                    itemChanged = true;
                    Repaint();
                    break;
                }
            }
            return modifications;
        }

        public void SetItem(GameObject source)
        {
            if (item != source)
                environmentId = InspectionSceneRegistry.DefaultId;
            item = source;
            Reload();
            Repaint();
        }

        internal void SetEnvironment(string id)
        {
            string next = InspectionSceneRegistry.Instance.Get(id).id;
            if (environmentId == next)
                return;
            environmentId = next;
            Reload();
        }

        internal void DrawEnvironmentSelector()
        {
            var registry = InspectionSceneRegistry.Instance;
            var labels = Array.ConvertAll(registry.scenes, entry => new GUIContent(entry.displayName));
            float labelWidth = EditorGUIUtility.labelWidth;
            try
            {
                EditorGUIUtility.labelWidth = 45;
                EditorGUI.BeginChangeCheck();
                int next = EditorGUILayout.Popup(new GUIContent("Scene"), registry.IndexOf(environmentId), labels);
                if (EditorGUI.EndChangeCheck())
                    SetEnvironment(registry.scenes[next].id);
            }
            finally
            {
                EditorGUIUtility.labelWidth = labelWidth;
            }
        }

        private void OnGUI()
        {
            if (itemChanged && Event.current.type == EventType.Layout)
                Reload();
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                EditorGUILayout.LabelField("Item", GUILayout.Width(35));
                var next = (GameObject)EditorGUILayout.ObjectField(item, typeof(GameObject), true);
                if (next != item)
                    SetItem(next);
                using (new EditorGUI.DisabledScope(Selection.activeGameObject == null))
                {
                    if (GUILayout.Button("Use Selection", EditorStyles.toolbarButton))
                        SetItem(Selection.activeGameObject);
                }
                using (new EditorGUI.DisabledScope(item == null))
                {
                    if (GUILayout.Button("Refresh", EditorStyles.toolbarButton))
                        Reload();
                    if (GUILayout.Button("Reset View", EditorStyles.toolbarButton))
                        ResetView();
                }
            }

            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
                DrawEnvironmentSelector();

            if (!string.IsNullOrEmpty(error))
                EditorGUILayout.HelpBox(error, MessageType.Warning);

            Rect area = GUILayoutUtility.GetRect(1f, 1f, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            DrawEmbeddedPreview(area);

            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
                GUILayout.Label("Drag to orbit  ·  Scroll to zoom  ·  Double-click to reset", EditorStyles.miniLabel);
        }

        internal void DrawEmbeddedPreview(Rect area)
        {
            if (itemChanged && Event.current.type == EventType.Layout)
                Reload();
            HandleViewport(area);
            if (Event.current.type == EventType.Repaint && area.width >= 2 && area.height >= 2)
            {
                if (Render(area))
                    EditorGUI.DrawPreviewTexture(area, target, null, ScaleMode.StretchToFill);
                else
                    EditorGUI.DrawRect(area, new Color(0.052f, 0.065f, 0.08f));

                if (item == null)
                    GUI.Label(area, "Choose an item prefab or scene object", EditorStyles.centeredGreyMiniLabel);
            }

        }

        internal void ResetEmbeddedView()
        {
            ResetView();
        }

        private void Reload()
        {
            itemChanged = false;
            error = null;
            try
            {
                EnsureScene();
                if (orbit != null)
                    DestroyImmediate(orbit.gameObject);
                orbit = null;
                if (item != null)
                    PrepareItem();
                ResetView();
            }
            catch (Exception exception)
            {
                error = exception.Message;
                Debug.LogException(exception);
            }
            Repaint();
        }

        private void EnsureScene()
        {
            var definition = Environment;
            if (scene.IsValid() && previewCamera != null && loadedEnvironmentId == definition.id)
                return;
            string path = AssetDatabase.GetAssetPath(definition.scene);
            if (string.IsNullOrEmpty(path))
                throw new InvalidOperationException("The registered inspection scene could not be found: " + definition.displayName);

            EndDrag();
            SetPreviewLightsEnabled(false);
            environmentOrbit?.Dispose();
            environmentOrbit = null;
            ReleaseTarget();
            previewCamera = null;
            orbit = null;
            if (scene.IsValid())
                EditorSceneManager.ClosePreviewScene(scene);
            if (OpenPreviewSceneMethod == null)
                throw new NotSupportedException("This Unity version cannot load an isolated inspection scene.");
            scene = (Scene)OpenPreviewSceneMethod.Invoke(null, new object[] { path });
            var lights = new System.Collections.Generic.List<Light>();
            foreach (var root in scene.GetRootGameObjects())
            {
                lights.AddRange(root.GetComponentsInChildren<Light>(true));
                // Reflection probes register spatial influences globally. Never keep
                // a preview probe active; the preview lighting scope supplies its IBL.
                foreach (var probe in root.GetComponentsInChildren<UnityEngine.ReflectionProbe>(true))
                    probe.enabled = false;
            }
            previewLights = lights.ToArray();
            previewLightStates = Array.ConvertAll(previewLights, light => light.enabled);
            SetPreviewLightsEnabled(false);
            foreach (var root in scene.GetRootGameObjects())
            {
                previewCamera = root.GetComponentInChildren<Camera>(true);
                if (previewCamera != null)
                    break;
            }
            if (previewCamera == null)
                throw new InvalidOperationException("The registered inspection scene has no camera: " + definition.displayName);
            previewCamera.enabled = false;
            previewCamera.scene = scene;
            if (!IsInspectionScene)
                environmentOrbit = new InspectionEnvironmentOrbit(scene, previewCamera, definition);
            loadedEnvironmentId = definition.id;
        }

        private void SetPreviewLightsEnabled(bool rendering)
        {
            for (int i = 0; i < previewLights.Length; i++)
                if (previewLights[i] != null)
                    previewLights[i].enabled = rendering && previewLightStates[i];
        }

        private void PrepareItem()
        {
            var holder = new GameObject("Item orbit");
            SceneManager.MoveGameObjectToScene(holder, scene);
            orbit = holder.transform;
            holder.SetActive(false);

            var pivot = new GameObject("Item pivot").transform;
            pivot.SetParent(orbit, false);
            var clone = Instantiate(item, pivot, false);
            clone.name = item.name;

            foreach (var behaviour in clone.GetComponentsInChildren<Behaviour>(true))
                behaviour.enabled = false;
            foreach (var transform in clone.GetComponentsInChildren<Transform>(true))
                transform.gameObject.layer = 19; // Weapon Preview
            foreach (var renderer in clone.GetComponentsInChildren<Renderer>(true))
            {
                renderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
                renderer.reflectionProbeUsage = Environment.reflection != null
                    ? UnityEngine.Rendering.ReflectionProbeUsage.Simple : UnityEngine.Rendering.ReflectionProbeUsage.Off;
            }

            clone.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            clone.transform.localScale = Vector3.one;
            var settings = item.GetComponent<PreviewPivot>();

            if (settings != null)
            {
                clone.transform.localPosition = IsFinite(settings.pivotPosition) ? -settings.pivotPosition : Vector3.zero;
                pivot.localRotation = ValidRotation(settings.Icon?.rotation ?? Quaternion.identity);
                Vector3 scale = settings.scale;
                if (IsFinite(scale) && scale.x != 0f && scale.y != 0f && scale.z != 0f)
                    pivot.localScale = scale;
            }

            clone.SetActive(true);
            holder.SetActive(true);
            bounds = ItemPreview.GetBounds(clone);
            if (settings == null)
            {
                clone.transform.localPosition -= bounds.center;
                bounds = ItemPreview.GetBounds(clone);
            }

            if (bounds.size == Vector3.zero)
                error = "The selected item has no active renderable mesh.";
        }

        private static bool IsFinite(Vector3 value) =>
            float.IsFinite(value.x) && float.IsFinite(value.y) && float.IsFinite(value.z);

        private static Quaternion ValidRotation(Quaternion rotation)
        {
            float lengthSquared = Quaternion.Dot(rotation, rotation);
            return float.IsFinite(lengthSquared) && lengthSquared > 0.000001f ? rotation.normalized : Quaternion.identity;
        }

        private void ResetView()
        {
            EndDrag();
            angles = Vector2.zero;
            environmentAngles = Vector2.zero;
            environmentOrbit?.SetRotation(Quaternion.identity);
            hasFramedView = false;
            if (orbit != null)
                orbit.localRotation = Quaternion.identity;
            fitOnRender = true;
            renderPending = true;
            Repaint();
        }

        private void EndDrag()
        {
            if (dragButton >= 0 && GUIUtility.hotControl == dragControl)
                GUIUtility.hotControl = 0;
            dragButton = -1;
        }

        private void RotateItem(Vector2 delta)
        {
            if (orbit == null)
                return;
            angles.y = Mathf.Repeat(angles.y - delta.x * 0.3f + 180f, 360f) - 180f;
            float direction = Mathf.Cos(angles.y * Mathf.Deg2Rad) < 0f ? -1f : 1f;
            angles.x -= delta.y * 0.3f * direction;
            orbit.localRotation = Quaternion.Euler(angles.x, angles.y, 0f);
            renderPending = true;
            Repaint();
        }

        private void RotateEnvironment(Vector2 delta)
        {
            if (IsInspectionScene || environmentOrbit == null)
                return;
            environmentAngles.y = Mathf.Repeat(environmentAngles.y - delta.x * 0.3f + 180f, 360f) - 180f;
            environmentOrbit.SetRotation(Quaternion.Euler(0f, environmentAngles.y, 0f));
            renderPending = true;
            Repaint();
        }

        private void Zoom(float delta)
        {
            double next = distance * Math.Exp(delta * 0.055);
            if (IsInspectionScene)
                distance = Mathf.Clamp((float)next, MinimumDistance, MaximumDistance);
            else if (!double.IsNaN(next) && !double.IsInfinity(next) && next < float.MaxValue / 4)
                distance = Mathf.Max(0.0001f, (float)next); // Numerical safety only; no inspect-distance limits.
            fitOnRender = false;
            hasFramedView = true;
            renderPending = true;
            Repaint();
        }

        private void HandleViewport(Rect area)
        {
            int control = GUIUtility.GetControlID(FocusType.Passive, area);
            Event input = Event.current;
            switch (input.GetTypeForControl(control))
            {
                case EventType.MouseDown when area.Contains(input.mousePosition) &&
                    ((input.button == 0 && orbit != null) || (input.button == 1 && !IsInspectionScene)):
                    if (input.clickCount == 2)
                        ResetView();
                    else
                    {
                        GUIUtility.hotControl = control;
                        dragControl = control;
                        dragButton = input.button;
                    }
                    input.Use();
                    break;
                case EventType.MouseDrag when GUIUtility.hotControl == control && dragButton >= 0:
                    if (dragButton == 0)
                        RotateItem(input.delta);
                    else
                        RotateEnvironment(input.delta);
                    input.Use();
                    break;
                case EventType.MouseUp when GUIUtility.hotControl == control && input.button == dragButton:
                    EndDrag();
                    input.Use();
                    break;
                case EventType.ContextClick when !IsInspectionScene && area.Contains(input.mousePosition):
                    input.Use();
                    break;
                case EventType.ScrollWheel when orbit != null && area.Contains(input.mousePosition):
                    Zoom(input.delta.y);
                    input.Use();
                    break;
            }
        }

        private bool Render(Rect area)
        {
            if (previewCamera == null)
                return false;

            float resolutionScale = EditorGUIUtility.pixelsPerPoint * 2f;
            resolutionScale = Mathf.Min(resolutionScale, 2048f / Mathf.Max(area.width, area.height));
            int width = Mathf.Max(1, Mathf.RoundToInt(area.width * resolutionScale));
            int height = Mathf.Max(1, Mathf.RoundToInt(area.height * resolutionScale));
            if (target == null || target.width != width || target.height != height)
            {
                ReleaseTarget();
                target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32)
                {
                    name = "Inspection Screen",
                    hideFlags = HideFlags.HideAndDontSave,
                    filterMode = FilterMode.Bilinear
                };
                previewCamera.targetTexture = target;
                aspect = (float)width / height;
                previewCamera.aspect = aspect;
                if (IsInspectionScene || !hasFramedView)
                    fitOnRender = true;
                renderPending = true;
            }

            if (fitOnRender)
            {
                distance = FitDistance();
                fitOnRender = false;
                hasFramedView = true;
            }
            if (!renderPending)
                return true;

            previewCamera.transform.localPosition = new Vector3(0f, 0f, -distance);
            if (!IsInspectionScene)
            {
                previewCamera.nearClipPlane = Mathf.Max(0.00001f, Mathf.Min(0.01f, distance * 0.05f));
                previewCamera.farClipPlane = Mathf.Max(1000f, distance + bounds.extents.magnitude * 4f);
            }
            const string keyword = "WeaponPreview";
            bool keywordWasEnabled = Shader.IsKeywordEnabled(keyword);
            var previous = RenderTexture.active;
            var definition = Environment;
            // Use Unity's preview lighting override before changing any RenderSettings.
            // Saving/restoring active-scene values still invalidates its reflection cache.
            if (EditorApplication.isUpdating || !Unsupported.SetOverrideLightingSettings(scene))
                return false;
            try
            {
                SetPreviewLightsEnabled(true);
                if (definition.weaponPreview)
                    Shader.EnableKeyword(keyword);
                else
                    Shader.DisableKeyword(keyword);
                RenderSettings.ambientMode = definition.reflection != null
                    ? UnityEngine.Rendering.AmbientMode.Skybox : UnityEngine.Rendering.AmbientMode.Flat;
                RenderSettings.ambientLight = Color.black;
                RenderSettings.ambientSkyColor = Color.black;
                RenderSettings.ambientIntensity = definition.ambientIntensity;
                RenderSettings.ambientProbe = environmentOrbit != null ? environmentOrbit.Probe : definition.Probe;
                RenderSettings.skybox = environmentOrbit != null ? environmentOrbit.Skybox : definition.skybox;
                RenderSettings.defaultReflectionMode = UnityEngine.Rendering.DefaultReflectionMode.Custom;
                RenderSettings.customReflectionTexture = environmentOrbit != null
                    ? environmentOrbit.UpdateReflection() : definition.reflection;
                RenderSettings.reflectionIntensity = definition.reflectionIntensity;
                RenderSettings.fog = definition.fog;
                RenderSettings.fogMode = definition.fogMode;
                RenderSettings.fogColor = definition.fogColor;
                RenderSettings.fogDensity = definition.fogDensity;
                previewCamera.Render();
                renderPending = false;
                return true;
            }
            catch (Exception exception)
            {
                error = exception.Message;
                Debug.LogException(exception);
                renderPending = false;
                return false;
            }
            finally
            {
                SetPreviewLightsEnabled(false);
                if (keywordWasEnabled)
                    Shader.EnableKeyword(keyword);
                else
                    Shader.DisableKeyword(keyword);
                Unsupported.RestoreOverrideLightingSettings();
                RenderTexture.active = previous;
            }
        }

        private float FitDistance()
        {
            if (orbit == null || bounds.size == Vector3.zero)
                return 1f;
            float vertical = Mathf.Tan(previewCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float horizontal = vertical * aspect;
            float halfWidth = Mathf.Max(Mathf.Abs(bounds.min.x), Mathf.Abs(bounds.max.x));
            float halfHeight = Mathf.Max(Mathf.Abs(bounds.min.y), Mathf.Abs(bounds.max.y));
            float fit = Mathf.Max(halfWidth / horizontal, halfHeight / vertical, previewCamera.nearClipPlane)
                - bounds.min.z;
            return IsInspectionScene ? Mathf.Clamp(fit, MinimumDistance, MaximumDistance) : Mathf.Max(0.0001f, fit);
        }

        private void ReleaseTarget()
        {
            if (target == null)
                return;
            if (previewCamera != null)
                previewCamera.targetTexture = null;
            target.Release();
            DestroyImmediate(target);
            target = null;
        }
    }
}
