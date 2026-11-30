using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace MultiFlare
{
	public class ProFlareAtlas : ScriptableObject
	{
		[Serializable]
		public struct Container
		{
			[SerializeField]
			[FormerlySerializedAs("name")]
			private string _name;

			[SerializeField]
			[FormerlySerializedAs("UV")]
			private Rect _rect;

			public string Name
			{
				get
				{
					return _name;
				}
			}

			public Rect UvRect
			{
				get
				{
					return _rect;
				}
			}
		}

		[SerializeField]
		[FormerlySerializedAs("elementsList")]
		private Container[] _containers;

		public IEnumerable<Container> GetAll
		{
			get
			{
				return _containers;
			}
		}

		public Rect GetUvRectByIndex(int index)
		{
			return _containers[index].UvRect;
		}
	}
}
