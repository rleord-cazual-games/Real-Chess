namespace CTNetTypes
{
	public class GetPlayerStateResponse : HLNetSerializableObject
	{
		private int m_status;

		private int m_stateVersion;

		private PlayerStateDataPairArray m_currentPlayerState;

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

		public int StateVersion
		{
			get
			{
				return m_stateVersion;
			}
			set
			{
				m_stateVersion = value;
			}
		}

		public PlayerStateDataPairArray CurrentPlayerState
		{
			get
			{
				return m_currentPlayerState;
			}
			set
			{
				m_currentPlayerState = value;
			}
		}

		public GetPlayerStateResponse()
		{
			m_status = 0;
			m_stateVersion = 0;
			m_currentPlayerState = null;
		}

		public bool serialize(HLNetObjectMapInterface objectMap)
		{
			if (!objectMap.serialize("status", m_status, false))
			{
				return false;
			}
			if (!objectMap.serialize("stateVersion", m_stateVersion, false))
			{
				return false;
			}
			if (!objectMap.serialize("currentPlayerState", m_currentPlayerState, false))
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
			if (!objectMap.deserialize("stateVersion", out m_stateVersion, false))
			{
				return false;
			}
			if (!objectMap.deserialize("currentPlayerState", out m_currentPlayerState, false))
			{
				return false;
			}
			return true;
		}

		public static GetPlayerStateResponse fromObject(HLNetObjectMapInterface objectMap)
		{
			GetPlayerStateResponse getPlayerStateResponse = new GetPlayerStateResponse();
			if (!getPlayerStateResponse.deserialize(objectMap))
			{
				return null;
			}
			return getPlayerStateResponse;
		}
	}
}
