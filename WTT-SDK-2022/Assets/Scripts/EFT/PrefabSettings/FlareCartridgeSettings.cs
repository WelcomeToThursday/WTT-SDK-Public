namespace EFT.PrefabSettings
{
	public sealed class FlareCartridgeSettings : global::ThrowableSettings
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _projectileAmmo;
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.MeshRenderer> _meshRenderers = new global::System.Collections.Generic.List<global::UnityEngine.MeshRenderer>();
		[global::UnityEngine.SerializeField]
		private float _succesfullHeight = 35f;
		[global::UnityEngine.SerializeField]
		private global::EFT.PrefabSettings.FlareColorType _flareColorType;
		[global::UnityEngine.SerializeField]
		private string _airDropTemplateId;
		[global::UnityEngine.SerializeField]
		private float _initialSpeed;
		[global::UnityEngine.SerializeField]
		private float _flareTimeAfterStart;
		[global::UnityEngine.SerializeField]
		private float _flareLifetime;
		[global::UnityEngine.SerializeField]
		private float _weight;
		[global::UnityEngine.SerializeField]
		private float _rigidbodyDrag;
		[global::UnityEngine.SerializeField]
		private float _collisionDrag;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _flareEffectPrefab;
	}
}
