namespace CTNetTypes
{
	public class LoginResponse : HLNetSerializableObject
	{
		private int m_status;

		private bool m_isNewAccount;

		private int m_playerStateVersion;

		private long m_playerStateMarker;

		private long m_latestMessageId;

		private int m_latestMessageCount;

		private bool m_accountIsExactMatch;

		private int m_accountOptionsCount;

		private string m_assetsVersions;

		private int m_playerRank;

		private int m_serverVersionCreated;

		private long m_playerId;

		private long m_cohortId;

		private long m_friendListsHash;

		private long m_dob;

		private string m_cohortData;

		private string m_eventsHash;

		private string m_liveStringsHash;

		private string m_urlBundle;

		private string m_urlAB;

		private string m_authenticationToken;

		private long m_serverTime;

		private bool m_useClientCompression;

		private string m_friendCode;

		private string m_playerName;

		private AdUnitSetup m_mopub;

		private PlayerStateDataPair[] m_customParams;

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

		public bool IsNewAccount
		{
			get
			{
				return m_isNewAccount;
			}
			set
			{
				m_isNewAccount = value;
			}
		}

		public int PlayerStateVersion
		{
			get
			{
				return m_playerStateVersion;
			}
			set
			{
				m_playerStateVersion = value;
			}
		}

		public long PlayerStateMarker
		{
			get
			{
				return m_playerStateMarker;
			}
			set
			{
				m_playerStateMarker = value;
			}
		}

		public long LatestMessageId
		{
			get
			{
				return m_latestMessageId;
			}
			set
			{
				m_latestMessageId = value;
			}
		}

		public int LatestMessageCount
		{
			get
			{
				return m_latestMessageCount;
			}
			set
			{
				m_latestMessageCount = value;
			}
		}

		public bool AccountIsExactMatch
		{
			get
			{
				return m_accountIsExactMatch;
			}
			set
			{
				m_accountIsExactMatch = value;
			}
		}

		public int AccountOptionsCount
		{
			get
			{
				return m_accountOptionsCount;
			}
			set
			{
				m_accountOptionsCount = value;
			}
		}

		public string AssetsVersions
		{
			get
			{
				return m_assetsVersions;
			}
			set
			{
				m_assetsVersions = value;
			}
		}

		public int PlayerRank
		{
			get
			{
				return m_playerRank;
			}
			set
			{
				m_playerRank = value;
			}
		}

		public int ServerVersionCreated
		{
			get
			{
				return m_serverVersionCreated;
			}
			set
			{
				m_serverVersionCreated = value;
			}
		}

		public long PlayerId
		{
			get
			{
				return m_playerId;
			}
			set
			{
				m_playerId = value;
			}
		}

		public long CohortId
		{
			get
			{
				return m_cohortId;
			}
			set
			{
				m_cohortId = value;
			}
		}

		public long FriendListsHash
		{
			get
			{
				return m_friendListsHash;
			}
			set
			{
				m_friendListsHash = value;
			}
		}

		public long Dob
		{
			get
			{
				return m_dob;
			}
			set
			{
				m_dob = value;
			}
		}

		public string CohortData
		{
			get
			{
				return m_cohortData;
			}
			set
			{
				m_cohortData = value;
			}
		}

		public string EventsHash
		{
			get
			{
				return m_eventsHash;
			}
			set
			{
				m_eventsHash = value;
			}
		}

		public string LiveStringsHash
		{
			get
			{
				return m_liveStringsHash;
			}
			set
			{
				m_liveStringsHash = value;
			}
		}

		public string UrlBundle
		{
			get
			{
				return m_urlBundle;
			}
			set
			{
				m_urlBundle = value;
			}
		}

		public string UrlAB
		{
			get
			{
				return m_urlAB;
			}
			set
			{
				m_urlAB = value;
			}
		}

		public string AuthenticationToken
		{
			get
			{
				return m_authenticationToken;
			}
			set
			{
				m_authenticationToken = value;
			}
		}

		public long ServerTime
		{
			get
			{
				return m_serverTime;
			}
			set
			{
				m_serverTime = value;
			}
		}

		public bool UseClientCompression
		{
			get
			{
				return m_useClientCompression;
			}
			set
			{
				m_useClientCompression = value;
			}
		}

		public string FriendCode
		{
			get
			{
				return m_friendCode;
			}
			set
			{
				m_friendCode = value;
			}
		}

		public string PlayerName
		{
			get
			{
				return m_playerName;
			}
			set
			{
				m_playerName = value;
			}
		}

		public AdUnitSetup Mopub
		{
			get
			{
				return m_mopub;
			}
			set
			{
				m_mopub = value;
			}
		}

		public PlayerStateDataPair[] CustomParams
		{
			get
			{
				return m_customParams;
			}
			set
			{
				m_customParams = value;
			}
		}

		public LoginResponse()
		{
			m_status = 0;
			m_isNewAccount = false;
			m_playerStateVersion = 0;
			m_playerStateMarker = 0L;
			m_latestMessageId = 0L;
			m_latestMessageCount = 0;
			m_accountIsExactMatch = false;
			m_accountOptionsCount = 0;
			m_assetsVersions = null;
			m_playerRank = 0;
			m_serverVersionCreated = 0;
			m_playerId = 0L;
			m_cohortId = 0L;
			m_friendListsHash = 0L;
			m_dob = 0L;
			m_cohortData = null;
			m_eventsHash = null;
			m_liveStringsHash = null;
			m_urlBundle = null;
			m_urlAB = null;
			m_authenticationToken = null;
			m_serverTime = 0L;
			m_useClientCompression = false;
			m_friendCode = null;
			m_playerName = null;
			m_mopub = null;
			m_customParams = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("status", m_status, false))
			{
				return false;
			}
			if (!objectMap.serialize("isNewAccount", m_isNewAccount, false))
			{
				return false;
			}
			if (!objectMap.serialize("playerStateVersion", m_playerStateVersion, false))
			{
				return false;
			}
			if (!objectMap.serialize("playerStateMarker", m_playerStateMarker, false))
			{
				return false;
			}
			if (!objectMap.serialize("latestMessageId", m_latestMessageId, false))
			{
				return false;
			}
			if (!objectMap.serialize("latestMessageCount", m_latestMessageCount, false))
			{
				return false;
			}
			if (!objectMap.serialize("accountIsExactMatch", m_accountIsExactMatch, false))
			{
				return false;
			}
			if (!objectMap.serialize("accountOptionsCount", m_accountOptionsCount, false))
			{
				return false;
			}
			if (!objectMap.serialize("assetsVersions", m_assetsVersions, false))
			{
				return false;
			}
			if (!objectMap.serialize("playerRank", m_playerRank, false))
			{
				return false;
			}
			if (!objectMap.serialize("serverVersionCreated", m_serverVersionCreated, false))
			{
				return false;
			}
			if (!objectMap.serialize("playerId", m_playerId, false))
			{
				return false;
			}
			if (!objectMap.serialize("cohortId", m_cohortId, false))
			{
				return false;
			}
			if (!objectMap.serialize("friendListsHash", m_friendListsHash, false))
			{
				return false;
			}
			if (!objectMap.serialize("dob", m_dob, false))
			{
				return false;
			}
			if (!objectMap.serialize("cohortData", m_cohortData, false))
			{
				return false;
			}
			if (!objectMap.serialize("eventsHash", m_eventsHash, false))
			{
				return false;
			}
			if (!objectMap.serialize("liveStringsHash", m_liveStringsHash, false))
			{
				return false;
			}
			if (!objectMap.serialize("urlBundle", m_urlBundle, false))
			{
				return false;
			}
			if (!objectMap.serialize("urlAB", m_urlAB, false))
			{
				return false;
			}
			if (!objectMap.serialize("authenticationToken", m_authenticationToken, false))
			{
				return false;
			}
			if (!objectMap.serialize("serverTime", m_serverTime, false))
			{
				return false;
			}
			if (!objectMap.serialize("useClientCompression", m_useClientCompression, false))
			{
				return false;
			}
			if (!objectMap.serialize("friendCode", m_friendCode, false))
			{
				return false;
			}
			if (!objectMap.serialize("playerName", m_playerName, false))
			{
				return false;
			}
			if (!objectMap.serialize("mopub", m_mopub, true))
			{
				return false;
			}
			if (!objectMap.serialize("customParams", m_customParams, false))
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
			if (!objectMap.deserialize("isNewAccount", out m_isNewAccount, false))
			{
				return false;
			}
			if (!objectMap.deserialize("playerStateVersion", out m_playerStateVersion, false))
			{
				return false;
			}
			if (!objectMap.deserialize("playerStateMarker", out m_playerStateMarker, false))
			{
				return false;
			}
			if (!objectMap.deserialize("latestMessageId", out m_latestMessageId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("latestMessageCount", out m_latestMessageCount, false))
			{
				return false;
			}
			if (!objectMap.deserialize("accountIsExactMatch", out m_accountIsExactMatch, false))
			{
				return false;
			}
			if (!objectMap.deserialize("accountOptionsCount", out m_accountOptionsCount, false))
			{
				return false;
			}
			if (!objectMap.deserialize("assetsVersions", out m_assetsVersions, false))
			{
				return false;
			}
			if (!objectMap.deserialize("playerRank", out m_playerRank, false))
			{
				return false;
			}
			if (!objectMap.deserialize("serverVersionCreated", out m_serverVersionCreated, false))
			{
				return false;
			}
			if (!objectMap.deserialize("playerId", out m_playerId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("cohortId", out m_cohortId, false))
			{
				return false;
			}
			if (!objectMap.deserialize("friendListsHash", out m_friendListsHash, false))
			{
				return false;
			}
			if (!objectMap.deserialize("dob", out m_dob, false))
			{
				return false;
			}
			if (!objectMap.deserialize("cohortData", out m_cohortData, false))
			{
				return false;
			}
			if (!objectMap.deserialize("eventsHash", out m_eventsHash, false))
			{
				return false;
			}
			if (!objectMap.deserialize("liveStringsHash", out m_liveStringsHash, false))
			{
				return false;
			}
			if (!objectMap.deserialize("urlBundle", out m_urlBundle, false))
			{
				return false;
			}
			if (!objectMap.deserialize("urlAB", out m_urlAB, false))
			{
				return false;
			}
			if (!objectMap.deserialize("authenticationToken", out m_authenticationToken, false))
			{
				return false;
			}
			if (!objectMap.deserialize("serverTime", out m_serverTime, false))
			{
				return false;
			}
			if (!objectMap.deserialize("useClientCompression", out m_useClientCompression, false))
			{
				return false;
			}
			if (!objectMap.deserialize("friendCode", out m_friendCode, false))
			{
				return false;
			}
			if (!objectMap.deserialize("playerName", out m_playerName, false))
			{
				return false;
			}
			if (!objectMap.deserialize("mopub", out m_mopub, true))
			{
				return false;
			}
			if (!objectMap.deserialize("customParams", out m_customParams, false))
			{
				return false;
			}
			return true;
		}

		public static LoginResponse fromObject(HLNetObjectMapInterface objectMap)
		{
			LoginResponse loginResponse = new LoginResponse();
			if (!loginResponse.deserialize(objectMap))
			{
				return null;
			}
			return loginResponse;
		}
	}
}
