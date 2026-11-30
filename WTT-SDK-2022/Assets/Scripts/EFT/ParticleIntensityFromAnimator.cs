using UnityEngine;

namespace EFT
{
	public class ParticleIntensityFromAnimator : MonoBehaviour
	{
		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private ParticleSystem _targetParticle;

		[SerializeField]
		private string _animatorParam;

		[SerializeField]
		private Vector2 _minMaxParamValues;

		[SerializeField]
		private Vector2 _minMaxEmissionValue;

		private float _currentParamValue;

		private Vector2 _convertedminMaxParamValues;

		private Vector2 _convertedminMaxEmissionValue;

		private float _paramDiff;

		private float _emissionDif;

		private void Awake()
		{
			_paramDiff = _minMaxParamValues.x;
			_emissionDif = _minMaxEmissionValue.x;
			_convertedminMaxParamValues = new Vector2(0f, _minMaxParamValues.y - _minMaxParamValues.x);
			_convertedminMaxEmissionValue = new Vector2(0f, _minMaxEmissionValue.y - _minMaxEmissionValue.x);
		}

		private void Update()
		{
			if (_animator.enabled)
			{
				_currentParamValue = _animator.GetFloat(_animatorParam);
				if (_currentParamValue <= _minMaxParamValues.x)
				{
					_targetParticle.Stop(withChildren: true);
				}
				else if (!_targetParticle.isPlaying)
				{
					_targetParticle.Play(withChildren: true);
				}
			}
		}
	}
}
