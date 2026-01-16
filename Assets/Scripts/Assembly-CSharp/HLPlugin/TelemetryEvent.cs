using System.Collections.Generic;

namespace HLPlugin
{
	public class TelemetryEvent
	{
		public struct ParameterPair
		{
			public string Key;

			public string Value;
		}

		private List<ParameterPair> m_parameters;

		public List<ParameterPair> Parameters
		{
			get
			{
				return m_parameters;
			}
		}

		public string EventType { get; private set; }

		public TelemetryEvent(string eventType)
		{
			EventType = eventType;
			m_parameters = new List<ParameterPair>();
		}

		public void AddParameter(string key, string value)
		{
			if (value != null)
			{
				ParameterPair item = new ParameterPair
				{
					Key = key,
					Value = value
				};
				m_parameters.Add(item);
			}
		}
	}
}
