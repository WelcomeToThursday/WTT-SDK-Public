using System;
using UnityEngine;

[Serializable]
public class CustomNavigationPoint : global::IPositionPoint, global::IAICorePointLink
{
	public CustomNavigationPoint(GroupPoint groupPoint)
	{
		this._groupPoint = groupPoint;
	}

	public const float MAX_DEFENCE_LEVEL_SIDE = 8f;

	public const int MAX_HIDE_VAL = 100;

	public bool CanIShootToEnemy;

	public bool lastCanShoot;

	private float _startBaseWeight = 1f;

	private float _coveringWeight;

	private float _decreasedWeightCoef = 1f;

	private float _nextCheckCanShootTime;

	private GroupPoint _groupPoint;
}
