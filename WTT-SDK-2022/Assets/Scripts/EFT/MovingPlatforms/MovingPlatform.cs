using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.MovingPlatforms
{
	// Token: 0x02001BE3 RID: 7139
	public abstract class MovingPlatform : global::UnityEngine.MonoBehaviour, global::IPhysicsTrigger
	{
		public interface IPlatformTransportee
		{
		}

		public string Description
		{
			get
			{
				return default;
			}
		}

		public void OnTriggerEnter(global::UnityEngine.Collider col)
		{
		}

		public void OnTriggerExit(global::UnityEngine.Collider col)
		{
		}

	}
}
