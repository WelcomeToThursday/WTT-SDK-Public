using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace MultiFlare
{
	[ExecuteInEditMode]
	[HelpURL("https://eodproject.atlassian.net/wiki/spaces/FRONT/pages/1254981646/Unity.#Flare")]
	public class FlareLight : MonoBehaviour
	{
		public static string ScalePropertyName
		{
			get
			{
				return "_totalScale";
			}
		}

		public static string AlphaPropertyName
		{
			get
			{
				return "_totalAlpha";
			}
		}

		public static string FlaresPropertyName
		{
			get
			{
				return "_flares";
			}
		}

		public IReadOnlyList<Flare> Flares
		{
			get
			{
				return this._flares;
			}
		}

		public float Alpha
		{
			get
			{
				return this._totalAlpha;
			}
		}

		public float Scale
		{
			get
			{
				return this._totalScale;
			}
		}

		public bool Enabled
		{
			get
			{
				return base.isActiveAndEnabled;
			}
		}

		private void OnDestroy()
		{

			this._destroyed = true;
		}

		public void SetAlpha(float value)
		{
			this._totalAlpha = value;
		}

		public void SetScale(float value)
		{
			this._totalScale = value;
		}

		private void OnEnable()
		{

		}

		private void OnDisable()
		{

		}

		private void OnDrawGizmos()
		{
			Gizmos.DrawIcon(base.transform.position, "LensFlare Gizmo");
		}

		public FlareLight()
		{
		}

		private bool _destroyed;

		[global::UnityEngine.TooltipAttribute("The common size factor for all flares in this FlareLight")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_scale")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Scale")]
		[global::UnityEngine.MinAttribute(0.01f)]
		[SerializeField]
		private float _totalScale = 1f;

		[global::UnityEngine.TooltipAttribute("The combined transparency factor of all flares for this FlareLight")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_alpha")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Alpha")]
		[global::UnityEngine.RangeAttribute(0.01f, 1f)]
		[SerializeField]
		private float _totalAlpha = 1f;

		[global::UnityEngine.TooltipAttribute("Если дистанция до камеры превышает это значение все флары внутри этого источника будут откулены")]
		[global::UnityEngine.MinAttribute(0.01f)]
		[global::UnityEngine.SerializeField]
		private float _cullDistance = 500f;

		[SerializeField]
		[FormerlySerializedAs("Flares")]
		private global::MultiFlare.Flare[] _flares;
	}
}
