namespace CTNetTypes
{
	public class PostPlayerStateResponse : HLNetSerializableObject
	{
		private int m_status;

		private int m_stateVersion;

		private PlayerStateDataPairArray m_currentPlayerState;

		private int[] m_events;

		private bool m_newMessage;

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

		public int[] Events
		{
			get
			{
				return m_events;
			}
			set
			{
				m_events = value;
			}
		}

		public bool NewMessage
		{
			get
			{
				return m_newMessage;
			}
			set
			{
				m_newMessage = value;
			}
		}

		public PostPlayerStateResponse()
		{
			m_status = 0;
			m_stateVersion = 0;
			m_currentPlayerState = null;
			m_events = null;
			m_newMessage = false;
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
			if (!objectMap.serialize("currentPlayerState", m_currentPlayerState, true))
			{
				return false;
			}
			if (!objectMap.serialize("events", m_events, true))
			{
				return false;
			}
			if (!objectMap.serialize("newMessage", m_newMessage, false))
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
			if (!objectMap.deserialize("currentPlayerState", out m_currentPlayerState, true))
			{
				return false;
			}
			if (!objectMap.deserialize("events", out m_events, true))
			{
				return false;
			}
			if (!objectMap.deserialize("newMessage", out m_newMessage, false))
			{
				return false;
			}
			return true;
		}

		public static PostPlayerStateResponse fromObject(HLNetObjectMapInterface objectMap)
		{
			PostPlayerStateResponse postPlayerStateResponse = new PostPlayerStateResponse();
			if (!postPlayerStateResponse.deserialize(objectMap))
			{
				return null;
			}
			return postPlayerStateResponse;
		}
	}
}
