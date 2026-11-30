using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameObjectsToggleByDistance : MonoBehaviour
{
	[Tooltip("Default state of game objects enable or disable")]
	[SerializeField]
	private bool defaultObjectsState = true;

	[SerializeField]
	private List<GameObject> objectsForToggle = new List<GameObject>();

	[SerializeField]
	private Transform pointForCalculation;

	[SerializeField]
	private float distanceForToggle = 0.01f;

	[SerializeField]
	private bool autoStart;
}
