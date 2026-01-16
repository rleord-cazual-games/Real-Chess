namespace CTNetTypes
{
	public class LoginRequest : HLNetSerializableObject
	{
		private long m_hshake;

		private string m_deviceId;

		private string m_deviceIdBackup;

		private string m_facebookId;

		private string m_gamecenterId;

		private string m_oldDeviceId;

		private string m_oldFacebookId;

		private string m_oldGamecenterId;

		private string m_recoveryToken;

		private long m_oldPlayerId;

		private string m_deviceOS;

		private string m_platform;

		private string m_locale;

		private int m_version;

		private int m_sessionsSince;

		private string m_clientVersion;

		private string m_clientBuild;

		private string m_clientCode;

		public long Hshake
		{
			get
			{
				return m_hshake;
			}
			set
			{
				m_hshake = value;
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

		public string DeviceIdBackup
		{
			get
			{
				return m_deviceIdBackup;
			}
			set
			{
				m_deviceIdBackup = value;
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

		public string OldDeviceId
		{
			get
			{
				return m_oldDeviceId;
			}
			set
			{
				m_oldDeviceId = value;
			}
		}

		public string OldFacebookId
		{
			get
			{
				return m_oldFacebookId;
			}
			set
			{
				m_oldFacebookId = value;
			}
		}

		public string OldGamecenterId
		{
			get
			{
				return m_oldGamecenterId;
			}
			set
			{
				m_oldGamecenterId = value;
			}
		}

		public string RecoveryToken
		{
			get
			{
				return m_recoveryToken;
			}
			set
			{
				m_recoveryToken = value;
			}
		}

		public long OldPlayerId
		{
			get
			{
				return m_oldPlayerId;
			}
			set
			{
				m_oldPlayerId = value;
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

		public string Platform
		{
			get
			{
				return m_platform;
			}
			set
			{
				m_platform = value;
			}
		}

		public string Locale
		{
			get
			{
				return m_locale;
			}
			set
			{
				m_locale = value;
			}
		}

		public int Version
		{
			get
			{
				return m_version;
			}
			set
			{
				m_version = value;
			}
		}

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

		public string ClientVersion
		{
			get
			{
				return m_clientVersion;
			}
			set
			{
				m_clientVersion = value;
			}
		}

		public string ClientBuild
		{
			get
			{
				return m_clientBuild;
			}
			set
			{
				m_clientBuild = value;
			}
		}

		public string ClientCode
		{
			get
			{
				return m_clientCode;
			}
			set
			{
				m_clientCode = value;
			}
		}

		public LoginRequest()
		{
			m_hshake = 0L;
			m_deviceId = null;
			m_deviceIdBackup = null;
			m_facebookId = null;
			m_gamecenterId = null;
			m_oldDeviceId = null;
			m_oldFacebookId = null;
			m_oldGamecenterId = null;
			m_recoveryToken = null;
			m_oldPlayerId = 0L;
			m_deviceOS = null;
			m_platform = null;
			m_locale = null;
			m_version = 0;
			m_sessionsSince = 0;
			m_clientVersion = null;
			m_clientBuild = null;
			m_clientCode = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("hshake", m_hshake, false))
			{
				return false;
			}
			if (!objectMap.serialize("deviceId", m_deviceId, false))
			{
				return false;
			}
			if (!objectMap.serialize("deviceIdBackup", m_deviceIdBackup, false))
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
			if (!objectMap.serialize("oldDeviceId", m_oldDeviceId, true))
			{
				return false;
			}
			if (!objectMap.serialize("oldFacebookId", m_oldFacebookId, true))
			{
				return false;
			}
			if (!objectMap.serialize("oldGamecenterId", m_oldGamecenterId, true))
			{
				return false;
			}
			if (!objectMap.serialize("recoveryToken", m_recoveryToken, true))
			{
				return false;
			}
			if (!objectMap.serialize("oldPlayerId", m_oldPlayerId, true))
			{
				return false;
			}
			if (!objectMap.serialize("deviceOS", m_deviceOS, false))
			{
				return false;
			}
			if (!objectMap.serialize("platform", m_platform, false))
			{
				return false;
			}
			if (!objectMap.serialize("locale", m_locale, false))
			{
				return false;
			}
			if (!objectMap.serialize("version", m_version, false))
			{
				return false;
			}
			if (!objectMap.serialize("sessionsSince", m_sessionsSince, false))
			{
				return false;
			}
			if (!objectMap.serialize("clientVersion", m_clientVersion, false))
			{
				return false;
			}
			if (!objectMap.serialize("clientBuild", m_clientBuild, false))
			{
				return false;
			}
			if (!objectMap.serialize("clientCode", m_clientCode, false))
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
			if (!objectMap.deserialize("hshake", out m_hshake, false))
			{
				return false;
			}
			if (!objectMap.deserialize("deviceId", out m_deviceId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("deviceIdBackup", out m_deviceIdBackup, false))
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
			if (!objectMap.deserialize("oldDeviceId", out m_oldDeviceId, true))
			{
				return false;
			}
			if (!objectMap.deserialize("oldFacebookId", out m_oldFacebookId, true))
			{
				return false;
			}
			if (!objectMap.deserialize("oldGamecenterId", out m_oldGamecenterId, true))
			{
				return false;
			}
			if (!objectMap.deserialize("recoveryToken", out m_recoveryToken, true))
			{
				return false;
			}
			if (!objectMap.deserialize("oldPlayerId", out m_oldPlayerId, true))
			{
				return false;
			}
			if (!objectMap.deserialize("deviceOS", out m_deviceOS, false))
			{
				return false;
			}
			if (!objectMap.deserialize("platform", out m_platform, false))
			{
				return false;
			}
			if (!objectMap.deserialize("locale", out m_locale, false))
			{
				return false;
			}
			if (!objectMap.deserialize("version", out m_version, false))
			{
				return false;
			}
			if (!objectMap.deserialize("sessionsSince", out m_sessionsSince, false))
			{
				return false;
			}
			if (!objectMap.deserialize("clientVersion", out m_clientVersion, false))
			{
				return false;
			}
			if (!objectMap.deserialize("clientBuild", out m_clientBuild, false))
			{
				return false;
			}
			if (!objectMap.deserialize("clientCode", out m_clientCode, false))
			{
				return false;
			}
			return true;
		}

		public static LoginRequest fromObject(HLNetObjectMapInterface objectMap)
		{
			LoginRequest loginRequest = new LoginRequest();
			if (!loginRequest.deserialize(objectMap))
			{
				return null;
			}
			return loginRequest;
		}
	}
}
