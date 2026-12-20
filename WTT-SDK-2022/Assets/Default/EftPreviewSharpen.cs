using UnityEngine;

[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Rendering/EFT Preview Sharpen")]
public sealed class EftPreviewSharpen : MonoBehaviour
{
    private static readonly int StrengthId = Shader.PropertyToID("_Strength");
    private static readonly int ClampId = Shader.PropertyToID("_Clamp");

    [SerializeField] private Shader shader;
    [SerializeField, Range(0f, 5f)] private float strength = 0.6f;
    [SerializeField, Range(0f, 1f)] private float clamp = 0.05f;

    private Material material;

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (shader == null || !shader.isSupported || strength <= 0f || clamp <= 0f)
        {
            Graphics.Blit(source, destination);
            return;
        }

        if (material == null || material.shader != shader)
        {
            ReleaseMaterial();
            material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        }

        material.SetFloat(StrengthId, strength);
        material.SetFloat(ClampId, clamp);
        Graphics.Blit(source, destination, material);
    }

    private void OnDisable()
    {
        ReleaseMaterial();
    }

    private void ReleaseMaterial()
    {
        if (material == null)
            return;

        if (Application.isPlaying)
            Destroy(material);
        else
            DestroyImmediate(material);

        material = null;
    }
}
