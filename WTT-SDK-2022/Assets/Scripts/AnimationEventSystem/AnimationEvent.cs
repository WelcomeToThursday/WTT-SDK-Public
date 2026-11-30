using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace AnimationEventSystem
{
	// Token: 0x02000E35 RID: 3637
	[Serializable]
	public class AnimationEvent
	{
		// Token: 0x04005802 RID: 22530
		public const float MAX_EVENT_TIME = 1f;

		// Token: 0x04005803 RID: 22531
		public AnimationEventParameter Parameter;

		// Token: 0x04005804 RID: 22532
		[SerializeField]
		private string _functionName;

		// Token: 0x04005805 RID: 22533
		[SerializeField]
		private int _functionNameHash;

		// Token: 0x04005806 RID: 22534
		public bool Enabled = true;

		// Token: 0x04005807 RID: 22535
		[SerializeField]
		private float _time;

		// Token: 0x04005808 RID: 22536
		public List<EventCondition> EventConditions;
#if UNITY_EDITOR				
		public void UpdateHash()
		{
			_functionNameHash = string.IsNullOrEmpty(_functionName) || _functionName == "None" ? 0 : NameHash(_functionName);
			switch (_functionName)
			{
				case "ThirdAction":
					Parameter.ParamType = (EAnimationEventParamType)1;
					break;
				case "UseProp":
					Parameter.ParamType = (EAnimationEventParamType)4;
					break;
				case "Sound":
					Parameter.ParamType = (EAnimationEventParamType)3;
					break;
			}
		}

		// The game hashes function names with the .NET Framework string hash. string.GetHashCode differs between runtimes
		private static int NameHash(string name)
		{
			unchecked
			{
				int first = 5381, second = 5381;
				for (var i = 0; i < name.Length; i += 2)
				{
					first = ((first << 5) + first) ^ name[i];
					if (i + 1 < name.Length)
					{
						second = ((second << 5) + second) ^ name[i + 1];
					}
				}

				return first + second * 1566083941;
			}
		}
#endif
	}
}
