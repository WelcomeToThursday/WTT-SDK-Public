using System;
using System.Collections.Generic;
using UnityEngine;

namespace AnimationEventSystem
{
	[Serializable]
	public class EventsCollection
	{
		public EventsCollection(IEnumerable<AnimationEvent> animationEvents)
		{
			_animationEvents = new List<AnimationEvent>(animationEvents);
		}

		[SerializeField]
		private List<AnimationEvent> _animationEvents;
	}
}
