namespace EFT
{
	public class RocketSettings : global::ThrowableSettings, global::EFT.IRocketSettings
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _ammoObject;
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.MeshRenderer> _meshRenderers = new global::System.Collections.Generic.List<global::UnityEngine.MeshRenderer>();
		[global::UnityEngine.SerializeField]
		private float _weight;
		[global::UnityEngine.SerializeField]
		private float _startVelocity;
		[global::UnityEngine.SerializeField]
		private float _rigidbodyDrag;
		[global::UnityEngine.SerializeField]
		private float _collisionDrag;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Collider _selfCollider;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Rigidbody _rigidbody;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material _explosionParticleMaterial;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Gradient _thermalGradient;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material _explosionDebugMaterial;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _debugObject;
		[global::UnityEngine.HeaderAttribute("Sound")]
		[global::UnityEngine.SpaceAttribute]
		[global::UnityEngine.SerializeField]
		private global::EFT.SoundBank _explosionSoundBank;
	}
}
