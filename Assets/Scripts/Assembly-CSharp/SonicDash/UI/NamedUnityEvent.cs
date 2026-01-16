using System;
using UnityEngine.Events;

namespace SonicDash.UI
{
	[Serializable]
	public class NamedUnityEvent
	{
		public string m_eventName;

		public UnityEvent m_event;
	}
}
