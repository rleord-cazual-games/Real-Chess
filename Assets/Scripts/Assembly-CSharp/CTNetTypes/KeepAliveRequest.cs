namespace CTNetTypes
{
	public class KeepAliveRequest : HLNetSerializableObject
	{
		private int m_sessionsSince;

		private bool m_checkForEventRewards;

		public int SessionsSince
		{
			get
			{
				return m_sessionsSince;
			}
			set
			{
				m_sessionsSince = value;
			}
		}

		public bool CheckForEventRewards
		{
			get
			{
				return m_checkForEventRewards;
			}
			set
			{
				m_checkForEventRewards = value;
			}
		}

		public KeepAliveRequest()
		{
			m_sessionsSince = 0;
			m_checkForEventRewards = false;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("sessionsSince", m_sessionsSince, false))
			{
				return false;
			}
			if (!objectMap.serialize("checkForEventRewards", m_checkForEventRewards, false))
			{
				return false;
			}
			return true;
		}

		public HLNetObjectMap toObject()
		{
			HLNetObjectMap hLNetObjectMap = new HLNetObjectMap();
			if (!serialize(hLNetObjectMap))
			{
				return null;
			}
			return hLNetObjectMap;
		}

		public bool deserialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.deserialize("sessionsSince", out m_sessionsSince, false))
			{
				return false;
			}
			if (!objectMap.deserialize("checkForEventRewards", out m_checkForEventRewards, false))
			{
				return false;
			}
			return true;
		}

		public static KeepAliveRequest fromObject(HLNetObjectMapInterface objectMap)
		{
			KeepAliveRequest keepAliveRequest = new KeepAliveRequest();
			if (!keepAliveRequest.deserialize(objectMap))
			{
				return null;
			}
			return keepAliveRequest;
		}
	}
}
