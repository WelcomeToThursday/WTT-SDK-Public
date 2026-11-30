using System.Collections;
using UnityEngine;

public class SmoothLookAt : MonoBehaviour
{
	[SerializeField]
	private float _lerpToTargetRotationSpeed;

	[SerializeField]
	private float _angleDifForStartRotation;

	[SerializeField]
	private float _angleDifForStopRotation = 1f;

	[SerializeField]
	private bool _returnStartRotationOnEnd = true;

	[SerializeField]
	private float _returnToStartRotationTime = 1f;

	private Transform _transformForRotation;

	private Transform _transformToLookAt;

	private Vector3 _realLookTargetDir;

	private Vector3 _lerpedLookTargetDir;

	private Coroutine _lookAtRotationCoroutine;

	private Coroutine _returnRotationCoroutine;

	private Quaternion _localRotationOnStart;

	private void OnDestroy()
	{
		HardStopAllRotations();
	}

	private void HardStopAllRotations()
	{
		ToggleWorking(enable: false);
		if (_returnRotationCoroutine != null)
		{
			StopCoroutine(_returnRotationCoroutine);
			_returnRotationCoroutine = null;
		}
	}

	public void SetTransformForRotation(Transform forRotation)
	{
		_transformForRotation = forRotation;
	}

	public void SetTransformToLookAt(Transform toLookAt)
	{
		_transformToLookAt = toLookAt;
	}

	public void ToggleWorking(bool enable)
	{
		if (enable)
		{
			if (_transformToLookAt != null && _transformForRotation != null && _lookAtRotationCoroutine == null)
			{
				_localRotationOnStart = _transformForRotation.localRotation;
				_realLookTargetDir = _transformForRotation.position + _transformForRotation.forward - _transformForRotation.position;
				_lerpedLookTargetDir = _realLookTargetDir;
				_lookAtRotationCoroutine = StartCoroutine(LookAtRotation());
			}
		}
		else if (_lookAtRotationCoroutine != null)
		{
			StopCoroutine(_lookAtRotationCoroutine);
			_lookAtRotationCoroutine = null;
			if (_returnStartRotationOnEnd && _transformForRotation != null)
			{
				_returnRotationCoroutine = StartCoroutine(ReturnToStartRotation());
			}
		}
	}

	private IEnumerator ReturnToStartRotation()
	{
		Quaternion localRotation = _transformForRotation.localRotation;
		float num = 0f;
		while (num <= 1f)
		{
			_transformForRotation.localRotation = Quaternion.Lerp(localRotation, _localRotationOnStart, num);
			num += Time.deltaTime / _returnToStartRotationTime;
			yield return null;
		}
		_returnRotationCoroutine = null;
	}

	public float GetTimeToLookAt()
	{
		Vector3 to = _transformToLookAt.position - _transformForRotation.position;
		return Vector3.Angle(_lerpedLookTargetDir, to) / _lerpToTargetRotationSpeed;
	}

	private IEnumerator LookAtRotation()
	{
		bool flag = false;
		while (!(_transformToLookAt == null) && !(_transformForRotation == null))
		{
			_realLookTargetDir = _transformToLookAt.position - _transformForRotation.position;
			Quaternion b = Quaternion.LookRotation(_realLookTargetDir);
			float num = Quaternion.Angle(_transformForRotation.rotation, b);
			if (!flag && num > _angleDifForStartRotation)
			{
				_lerpedLookTargetDir = Vector3.Lerp(_lerpedLookTargetDir, _realLookTargetDir, Time.deltaTime * _lerpToTargetRotationSpeed);
				_transformForRotation.rotation = Quaternion.LookRotation(_lerpedLookTargetDir);
				flag = true;
			}
			else if (flag)
			{
				_lerpedLookTargetDir = Vector3.Lerp(_lerpedLookTargetDir, _realLookTargetDir, Time.deltaTime * _lerpToTargetRotationSpeed);
				_transformForRotation.rotation = Quaternion.LookRotation(_lerpedLookTargetDir);
				if (num <= _angleDifForStopRotation)
				{
					flag = false;
				}
			}
			yield return null;
		}
		HardStopAllRotations();
	}
}
