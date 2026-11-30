using UnityEngine;

namespace EFT.Particles
{
	public class BasicParticleSystemMediator : MonoBehaviour
	{
		[SerializeField]
		private ParticleSystem[] _particleSystems;

		private int _index;

		public void Emit(Vector3 position, Quaternion rotation)
		{
			if (_particleSystems.Length != 0)
			{
				ParticleSystem obj = _particleSystems[_index];
				obj.transform.position = position;
				obj.transform.rotation = rotation;
				obj.Play(withChildren: true);
				_index = (_index + 1) % _particleSystems.Length;
			}
		}
	}
}
