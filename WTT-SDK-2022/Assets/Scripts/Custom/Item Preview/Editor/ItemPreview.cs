using System.Linq;
using UnityEngine;

public class ItemPreview
{
    public readonly GameObject gameObject;
    public readonly Camera previewCamera;
    public readonly Transform previewPivot;
    private readonly Transform rotator;
    private readonly GameObject itemPreviewLights;
    private readonly GameObject iconGeneratorLights;
    private float _yaw;
    private float _pitch;

    /// <summary>
    ///     Find the preview rig's parts by their names in iconPreviewPrefab
    /// </summary>
    /// <param name="root">Instance of iconPreviewPrefab</param>
    public ItemPreview(GameObject root)
    {
        gameObject = root;
        previewCamera = root.transform.Find("Camera").GetComponent<Camera>();
        rotator = root.transform.Find("Rotator");
        previewPivot = rotator.Find("Positioned Object/Preview Pivot");
        itemPreviewLights = root.transform.Find("Preview Lights").gameObject;
        iconGeneratorLights = root.transform.Find("Render Lights").gameObject;
    }
    
    public static Bounds GetBounds(GameObject item)
    {
        var bounds = item.GetComponentsInChildren<Renderer>(false)
            .Where(r => !r.name.Contains("linza") && r.name != "MuzzleJetCombinedMesh").Select(r => r.bounds)
            .Where(b => b.extents != Vector3.zero);
        var boundsArray = bounds as Bounds[] ?? bounds.ToArray();
        return !boundsArray.Any() ? default : boundsArray.Aggregate(Encapsulate);
    }
    
    private static Bounds Encapsulate(Bounds current, Bounds next)
    {
        current.Encapsulate(next);
        return current;
    }

    public void ChangeLights()
    {
        itemPreviewLights.SetActive(!itemPreviewLights.activeSelf);
        iconGeneratorLights.SetActive(!iconGeneratorLights.activeSelf);
    }
    
    public void ResetRotator(float defaultZ)
    {
        if (previewCamera == null)
        {
            return;
        }
        rotator.localRotation = Quaternion.identity;
        Transform transform = this.previewCamera.transform;
        Vector3 position = transform.position;
        position = new Vector3(position.x, position.y, 0f);
        transform.position = position;
        Vector3 localPosition = transform.localPosition;
        localPosition.z = defaultZ;
        transform.localPosition = localPosition;
        _yaw = 0f;
        _pitch = 0f;
    }

    public void Rotate(float angle, float tilt = 0f, float minTilt = -30f, float maxTilt = 30f)
    {
        if (rotator == null)
        {
            return;
        }
        _yaw -= angle * 0.3f;
        if (_yaw >= 360f)
        {
            _yaw -= 360f;
        }
        else if (_yaw < -360f)
        {
            _yaw += 360f;
        }
        int num = Mathf.Cos(0.0174532924f * this._yaw) >= 0f ? 1 : -1;
        _pitch += tilt * 0.3f * num;
        if (Mathf.Abs(minTilt) > Mathf.Epsilon && Mathf.Abs(maxTilt) > Mathf.Epsilon)
        {
            _pitch = Mathf.Clamp(_pitch, minTilt, maxTilt);
        }
        rotator.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);
    }

    public void Zoom(float zoom)
    {
        Transform transform = previewCamera.transform;
        transform.Translate(new Vector3(0f, 0f, zoom));
        if (zoom > 0f)
        {
            transform.Translate(new Vector3(0f, 0f, -0.01f));
        }
        Vector3 localPosition = transform.localPosition;
        localPosition.z = Mathf.Clamp(localPosition.z, -2.7f, -0.45f);
        transform.localPosition = localPosition;
    }

}
