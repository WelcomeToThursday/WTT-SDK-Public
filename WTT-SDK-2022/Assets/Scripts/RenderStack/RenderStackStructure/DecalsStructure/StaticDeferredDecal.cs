namespace RenderStackStructure.DecalsStructure
{
	public class StaticDeferredDecal : global::RenderStackStructure.Core.RenderStackObject<global::RenderStackStructure.DecalsStructure.StaticDeferredDecal, global::RenderStackStructure.DecalsStructure.IDecals>
	{
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("LowerLeftPixel")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _lowerLeftPixel;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("UpperRightPixel")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _upperRightPixel;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("LastTexSize")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _lastTextureSize;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material _material;
		[global::UnityEngine.RangeAttribute(0f, 9f)]
		[global::UnityEngine.SerializeField]
		private int _decalQueue;
		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _normalClip = 0.8f;
		[global::UnityEngine.SerializeField]
		private float _normalAlphaFadeoff = 10f;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _edgeClip;
		[global::UnityEngine.SerializeField]
		private float _edgeAlphaFadeoff = 1f;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color _tint = global::UnityEngine.Color.white;
	}
}
