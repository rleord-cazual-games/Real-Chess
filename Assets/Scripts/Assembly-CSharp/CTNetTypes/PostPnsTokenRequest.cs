namespace CTNetTypes
{
	public class PostPnsTokenRequest : HLNetSerializableObject
	{
		public enum OS
		{
			iOS = 1,
			Android = 2,
			Kindle = 4
		}

		private string m_buildType;

		private string m_deviceId;

		private string m_deviceToken;

		private string m_appId;

		private int m_os;

		private string m_osVersion;

		private string m_language;

		public string BuildType
		{
			get
			{
				return m_buildType;
			}
			set
			{
				m_buildType = value;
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

		public string DeviceToken
		{
			get
			{
				return m_deviceToken;
			}
			set
			{
				m_deviceToken = value;
			}
		}

		public string AppId
		{
			get
			{
				return m_appId;
			}
			set
			{
				m_appId = value;
			}
		}

		public int Os
		{
			get
			{
				return m_os;
			}
			set
			{
				m_os = value;
			}
		}

		public string OsVersion
		{
			get
			{
				return m_osVersion;
			}
			set
			{
				m_osVersion = value;
			}
		}

		public string Language
		{
			get
			{
				return m_language;
			}
			set
			{
				m_language = value;
			}
		}

		public PostPnsTokenRequest()
		{
			m_buildType = null;
			m_deviceId = null;
			m_deviceToken = null;
			m_appId = null;
			m_os = 0;
			m_osVersion = null;
			m_language = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("buildType", m_buildType, true))
			{
				return false;
			}
			if (!objectMap.serialize("deviceId", m_deviceId, false))
			{
				return false;
			}
			if (!objectMap.serialize("deviceToken", m_deviceToken, false))
			{
				return false;
			}
			if (!objectMap.serialize("appId", m_appId, false))
			{
				return false;
			}
			if (!objectMap.serialize("os", m_os, false))
			{
				return false;
			}
			if (!objectMap.serialize("osVersion", m_osVersion, false))
			{
				return false;
			}
			if (!objectMap.serialize("language", m_language, false))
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
			if (!objectMap.deserialize("buildType", out m_buildType, true))
			{
				return false;
			}
			if (!objectMap.deserialize("deviceId", out m_deviceId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("deviceToken", out m_deviceToken, false))
			{
				return false;
			}
			if (!objectMap.deserialize("appId", out m_appId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("os", out m_os, false))
			{
				return false;
			}
			if (!objectMap.deserialize("osVersion", out m_osVersion, false))
			{
				return false;
			}
			if (!objectMap.deserialize("language", out m_language, false))
			{
				return false;
			}
			return true;
		}

		public static PostPnsTokenRequest fromObject(HLNetObjectMapInterface objectMap)
		{
			PostPnsTokenRequest postPnsTokenRequest = new PostPnsTokenRequest();
			if (!postPnsTokenRequest.deserialize(objectMap))
			{
				return null;
			}
			return postPnsTokenRequest;
		}
	}
}
