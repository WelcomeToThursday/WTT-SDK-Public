namespace RenderStackStructure.FlaresStructure
{
	[global::UnityEngine.HelpURLAttribute("https://eodproject.atlassian.net/wiki/spaces/FRONT/pages/1254981646/Unity.#Flare")]
	public class FlareLight : global::RenderStackStructure.Core.RenderStackObject
	{
		[global::UnityEngine.TooltipAttribute("The common size factor for all flares in this FlareLight")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_scale")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Scale")]
		[global::UnityEngine.MinAttribute(0.01f)]
		[global::UnityEngine.SerializeField]
		private float _totalScale = 1f;
		[global::UnityEngine.TooltipAttribute("The combined transparency factor of all flares for this FlareLight")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_alpha")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Alpha")]
		[global::UnityEngine.RangeAttribute(0.01f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _totalAlpha = 1f;
		[global::UnityEngine.TooltipAttribute("Если дистанция до камеры превышает это значение все флары внутри этого источника будут откулены")]
		[global::UnityEngine.MinAttribute(0.01f)]
		[global::UnityEngine.SerializeField]
		private float _cullDistance = 500f;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Flares")]
		[global::UnityEngine.SerializeField]
		private global::RenderStackStructure.FlaresStructure.Flare[] _flares;

		private void OnDrawGizmos()
		{
			global::UnityEngine.Gizmos.DrawIcon(transform.position, "LensFlare Gizmo");
		}
	}
}
