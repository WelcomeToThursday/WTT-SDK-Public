using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sdk.Inspection
{
    public sealed class InspectionScreenWindow : EditorWindow
    {
        private const string StageGuid = "5a77aa7614e04428ae042fe217730e7a";
        private const float MinimumDistance = 0.45f;
        private const float MaximumDistance = 2.7f;

        [SerializeField] private GameObject item;
        private Scene scene;
        private Camera previewCamera;
        private Transform orbit;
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
            item = source;
            Reload();
            Repaint();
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
            if (scene.IsValid() && previewCamera != null)
                return;

            var template = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(StageGuid));
            if (template == null)
                throw new InvalidOperationException("The Inspection Stage prefab could not be loaded.");

            if (scene.IsValid())
                EditorSceneManager.ClosePreviewScene(scene);
            scene = EditorSceneManager.NewPreviewScene();
            var stage = (GameObject)PrefabUtility.InstantiatePrefab(template, scene);
            previewCamera = stage.GetComponentInChildren<Camera>(true);
            if (previewCamera == null)
                throw new InvalidOperationException("The Inspection Stage prefab has no camera.");
            previewCamera.enabled = false;
            previewCamera.scene = scene;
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
                renderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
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
            angles = Vector2.zero;
            if (orbit != null)
                orbit.localRotation = Quaternion.identity;
            fitOnRender = true;
            renderPending = true;
            Repaint();
        }

        private void HandleViewport(Rect area)
        {
            int control = GUIUtility.GetControlID(FocusType.Passive, area);
            Event input = Event.current;
            switch (input.GetTypeForControl(control))
            {
                case EventType.MouseDown when orbit != null && input.button == 0 && area.Contains(input.mousePosition):
                    if (input.clickCount == 2)
                        ResetView();
                    else
                        GUIUtility.hotControl = control;
                    input.Use();
                    break;
                case EventType.MouseDrag when GUIUtility.hotControl == control:
                    if (orbit != null)
                    {
                        angles.y = Mathf.Repeat(angles.y - input.delta.x * 0.3f + 180f, 360f) - 180f;
                        float direction = Mathf.Cos(angles.y * Mathf.Deg2Rad) >= 0f ? 1f : -1f;
                        angles.x -= input.delta.y * 0.3f * direction;
                        orbit.localRotation = Quaternion.Euler(angles.x, angles.y, 0f);
                        renderPending = true;
                        Repaint();
                    }
                    input.Use();
                    break;
                case EventType.MouseUp when GUIUtility.hotControl == control:
                    GUIUtility.hotControl = 0;
                    input.Use();
                    break;
                case EventType.ScrollWheel when orbit != null && area.Contains(input.mousePosition):
                    distance = Mathf.Clamp(distance * Mathf.Exp(input.delta.y * 0.055f), MinimumDistance, MaximumDistance);
                    renderPending = true;
                    Repaint();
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
                fitOnRender = true;
                renderPending = true;
            }

            if (fitOnRender)
            {
                distance = FitDistance();
                fitOnRender = false;
            }
            if (!renderPending)
                return true;

            previewCamera.transform.localPosition = new Vector3(0f, 0f, -distance);
            const string keyword = "WeaponPreview";
            bool keywordWasEnabled = Shader.IsKeywordEnabled(keyword);
            var previous = RenderTexture.active;
            var ambientMode = RenderSettings.ambientMode;
            var ambientLight = RenderSettings.ambientLight;
            var ambientSky = RenderSettings.ambientSkyColor;
            float ambientIntensity = RenderSettings.ambientIntensity;
            float reflectionIntensity = RenderSettings.reflectionIntensity;
            bool fog = RenderSettings.fog;
            try
            {
                Shader.EnableKeyword(keyword);
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
                RenderSettings.ambientLight = Color.black;
                RenderSettings.ambientSkyColor = Color.black;
                RenderSettings.ambientIntensity = 1f;
                RenderSettings.reflectionIntensity = 0f;
                RenderSettings.fog = false;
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
                if (!keywordWasEnabled)
                    Shader.DisableKeyword(keyword);
                RenderSettings.ambientLight = ambientLight;
                RenderSettings.ambientSkyColor = ambientSky;
                RenderSettings.ambientIntensity = ambientIntensity;
                RenderSettings.ambientMode = ambientMode;
                RenderSettings.reflectionIntensity = reflectionIntensity;
                RenderSettings.fog = fog;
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
            return Mathf.Clamp(fit, MinimumDistance, MaximumDistance);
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
