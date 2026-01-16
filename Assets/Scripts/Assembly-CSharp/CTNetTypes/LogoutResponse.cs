namespace CTNetTypes
{
	public class LogoutResponse : HLNetSerializableObject
	{
		private int m_status;

		private string m_deviceId;

		private string m_facebookId;

		private string m_gamecenterId;

		public int Status
		{
			get
			{
				return m_status;
			}
			set
			{
				m_status = value;
			}
		}

		public string DeviceId
		{
			get
			{
				return m_deviceId;
			}
			set
			{
				m_deviceId = value;
			}
		}

		public string FacebookId
		{
			get
			{
				return m_facebookId;
			}
			set
			{
				m_facebookId = value;
			}
		}

		public string GamecenterId
		{
			get
			{
				return m_gamecenterId;
			}
			set
			{
				m_gamecenterId = value;
			}
		}

		public LogoutResponse()
		{
			m_status = 0;
			m_deviceId = null;
			m_facebookId = null;
			m_gamecenterId = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("status", m_status, false))
			{
				return false;
			}
			if (!objectMap.serialize("deviceId", m_deviceId, false))
			{
				return false;
			}
			if (!objectMap.serialize("facebookId", m_facebookId, true))
			{
				return false;
			}
			if (!objectMap.serialize("gamecenterId", m_gamecenterId, true))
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
			if (!objectMap.deserialize("status", out m_status, false))
			{
				return false;
			}
			if (!objectMap.deserialize("deviceId", out m_deviceId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("facebookId", out m_facebookId, true))
			{
				return false;
			}
			if (!objectMap.deserialize("gamecenterId", out m_gamecenterId, true))
			{
				return false;
			}
			return true;
		}

		public static LogoutResponse fromObject(HLNetObjectMapInterface objectMap)
		{
			LogoutResponse logoutResponse = new LogoutResponse();
			if (!logoutResponse.deserialize(objectMap))
			{
				return null;
			}
			return logoutResponse;
		}
	}
}
