using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Audio;

namespace EFT.Interactive
{
	public class TreeInteractive : MonoBehaviour, global::IPhysicsTriggerWithStay, global::IPhysicsTrigger
	{

		[SerializeField]
		public SoundBank _soundBank;

		public string Description { get; }= "TreeInteractive";

		void IPhysicsTriggerWithStay.OnTriggerStayCustom(global::UnityEngine.Collider col, global::UnityEngine.Collider triggerCollider)
		{
		}

		public void OnTriggerEnter(global::UnityEngine.Collider col)
		{
		}

		public void OnTriggerExit(global::UnityEngine.Collider col)
		{
		}
	}
}
