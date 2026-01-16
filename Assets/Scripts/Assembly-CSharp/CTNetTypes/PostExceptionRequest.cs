namespace CTNetTypes
{
	public class PostExceptionRequest : HLNetSerializableObject
	{
		private string m_message;

		private string m_callStack;

		private long m_timestamp;

		private string m_deviceId;

		private string m_deviceType;

		private string m_deviceOS;

		private string m_buildVersion;

		public string Message
		{
			get
			{
				return m_message;
			}
			set
			{
				m_message = value;
			}
		}

		public string CallStack
		{
			get
			{
				return m_callStack;
			}
			set
			{
				m_callStack = value;
			}
		}

		public long Timestamp
		{
			get
			{
				return m_timestamp;
			}
			set
			{
				m_timestamp = value;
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

		public string DeviceType
		{
			get
			{
				return m_deviceType;
			}
			set
			{
				m_deviceType = value;
			}
		}

		public string DeviceOS
		{
			get
			{
				return m_deviceOS;
			}
			set
			{
				m_deviceOS = value;
			}
		}

		public string BuildVersion
		{
			get
			{
				return m_buildVersion;
			}
			set
			{
				m_buildVersion = value;
			}
		}

		public PostExceptionRequest()
		{
			m_message = null;
			m_callStack = null;
			m_timestamp = 0L;
			m_deviceId = null;
			m_deviceType = null;
			m_deviceOS = null;
			m_buildVersion = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("message", m_message, false))
			{
				return false;
			}
			if (!objectMap.serialize("callStack", m_callStack, false))
			{
				return false;
			}
			if (!objectMap.serialize("timestamp", m_timestamp, false))
			{
				return false;
			}
			if (!objectMap.serialize("deviceId", m_deviceId, false))
			{
				return false;
			}
			if (!objectMap.serialize("deviceType", m_deviceType, false))
			{
				return false;
			}
			if (!objectMap.serialize("deviceOS", m_deviceOS, false))
			{
				return false;
			}
			if (!objectMap.serialize("buildVersion", m_buildVersion, true))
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
			if (!objectMap.deserialize("message", out m_message, false))
			{
				return false;
			}
			if (!objectMap.deserialize("callStack", out m_callStack, false))
			{
				return false;
			}
			if (!objectMap.deserialize("timestamp", out m_timestamp, false))
			{
				return false;
			}
			if (!objectMap.deserialize("deviceId", out m_deviceId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("deviceType", out m_deviceType, false))
			{
				return false;
			}
			if (!objectMap.deserialize("deviceOS", out m_deviceOS, false))
			{
				return false;
			}
			if (!objectMap.deserialize("buildVersion", out m_buildVersion, true))
			{
				return false;
			}
			return true;
		}

		public static PostExceptionRequest fromObject(HLNetObjectMapInterface objectMap)
		{
			PostExceptionRequest postExceptionRequest = new PostExceptionRequest();
			if (!postExceptionRequest.deserialize(objectMap))
			{
				return null;
			}
			return postExceptionRequest;
		}
	}
}
