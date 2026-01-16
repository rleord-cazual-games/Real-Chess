using System;
using System.Collections.Generic;
using CTNetTypes;

public class ServerDispatchMessages : MonoSingleton<ServerDispatchMessages>
{
	public class MessageEntry
	{
		private MessageItem m_messageItem;

		private SLSocialUser m_fromUser;

		public long MessageID
		{
			get
			{
				return m_messageItem.MessageId;
			}
		}

		public long FromID
		{
			get
			{
				return m_messageItem.FromId;
			}
		}

		public int MessageType
		{
			get
			{
				return m_messageItem.MessageType & 0xF;
			}
		}

		public int EventId
		{
			get
			{
				return m_messageItem.MessageType / 16;
			}
		}

		public string Caption
		{
			get
			{
				return m_messageItem.MessageCaption;
			}
		}

		public string Body
		{
			get
			{
				return m_messageItem.MessageBody;
			}
		}

		public int Flags
		{
			get
			{
				return m_messageItem.MessageFlags;
			}
		}

		public string GiftProductId
		{
			get
			{
				return m_messageItem.GiftProductId;
			}
		}

		public int GiftQuantity
		{
			get
			{
				return m_messageItem.GiftQuantity;
			}
		}

		public SLSocialUser FromUser
		{
			get
			{
				return m_fromUser;
			}
		}

		public MessageEntry(MessageItem item)
		{
			m_messageItem = item;
		}

		public void ResolveUser()
		{
			ActiveFriend activeFriend = ServerDispatch.FriendsDispatch.FindUser(m_messageItem.FromId);
			if (activeFriend != null)
			{
				string text = activeFriend.FacebookId;
				if (text == null)
				{
					text = activeFriend.GamecenterId;
				}
				m_fromUser = ServerDispatch.FriendsDispatch.FindSocialUser(text);
			}
			else if (m_messageItem.FromId == ServerDispatch.LocalPlayerID)
			{
				m_fromUser = SLPluginSocial.Me;
			}
		}
	}

	private class OutgoingMessage
	{
		public enum OutgoingType
		{
			Send = 0,
			Delete = 1
		}

		public OutgoingType m_type;

		public long m_fromPlayerId;

		public long m_toPlayerId;

		public long m_messageMarker;

		public int m_messageType;

		public int m_messageFlags;

		public string m_messageData;

		public string m_giftProductId;

		public int m_giftQuantity;

		public bool m_sentAttemptThisSession;

		public OutgoingMessage()
		{
			m_type = OutgoingType.Send;
			m_fromPlayerId = 0L;
			m_toPlayerId = 0L;
			m_messageType = 0;
			m_messageFlags = 0;
			m_giftProductId = string.Empty;
			m_messageData = string.Empty;
			m_giftQuantity = 0;
			m_messageMarker = 0L;
			m_sentAttemptThisSession = false;
		}
	}

	private List<MessageEntry> m_messages;

	private List<OutgoingMessage> m_outbox;

	private OutgoingMessage m_currentOutgoing;

	private long m_lastMessageId;

	private long m_lastFetchedMessageId;

	private const string SaveProperty_OutboxCount = "ServerDispatch_OutboxCount";

	private const string SaveProperty_Outbox_Type = "ServerDispatch_Outbox{0}_Type";

	private const string SaveProperty_Outbox_FromPlayerId = "ServerDispatch_Outbox{0}_FromPlayerId";

	private const string SaveProperty_Outbox_ToPlayerId = "ServerDispatch_Outbox{0}_ToPlayerId";

	private const string SaveProperty_Outbox_MessageType = "ServerDispatch_Outbox{0}_MessageType";

	private const string SaveProperty_Outbox_MessageFlags = "ServerDispatch_Outbox{0}_MessageFlags";

	private const string SaveProperty_Outbox_MessageData = "ServerDispatch_Outbox{0}_MessageData";

	private const string SaveProperty_Outbox_GiftProductId = "ServerDispatch_Outbox{0}_GiftProductId";

	private const string SaveProperty_Outbox_GiftQuantity = "ServerDispatch_Outbox{0}_GiftQuantity";

	private const string SaveProperty_Outbox_Marker = "ServerDispatch_Outbox{0}_MsgMarker";

	public static List<MessageEntry> Messages
	{
		get
		{
			return MonoSingleton<ServerDispatchMessages>.Instance.m_messages;
		}
	}

	public static long LastFetchedMessageId
	{
		get
		{
			return MonoSingleton<ServerDispatchMessages>.Instance.m_lastFetchedMessageId;
		}
	}

	public ServerDispatchMessages()
	{
		m_outbox = new List<OutgoingMessage>();
	}

	public void OnLogin(LoginResponse loginResponse)
	{
		m_lastMessageId = loginResponse.LatestMessageId;
		if (loginResponse.LatestMessageCount > 0)
		{
			MonoSingleton<ServerDispatchMessages>.Instance.DoFetchMessages();
		}
	}

	public void OnKeepAlive(KeepAliveResponse keepAliveResponse)
	{
		if (m_lastMessageId < keepAliveResponse.LastMessageId)
		{
			m_lastMessageId = keepAliveResponse.LastMessageId;
			MonoSingleton<ServerDispatchMessages>.Instance.DoFetchMessages();
		}
	}

	public static void RefreshMessageInbox()
	{
		if (ServerDispatch.IsServerOnline())
		{
			MonoSingleton<ServerDispatchMessages>.Instance.DoFetchMessages();
		}
	}

	public void DeleteMessage(long messageId)
	{
		OutgoingMessage outgoingMessage = new OutgoingMessage();
		outgoingMessage.m_type = OutgoingMessage.OutgoingType.Delete;
		outgoingMessage.m_fromPlayerId = ServerDispatch.LocalPlayerID;
		outgoingMessage.m_toPlayerId = messageId;
		long num = 1L;
		num <<= 48;
		num |= Utilities.ToUnixTime(DateTime.UtcNow) & 0xFFFFFFFFFFFFL;
		outgoingMessage.m_messageMarker = num;
		m_outbox.Add(outgoingMessage);
		HLPropertyStore.Save();
	}

	protected override void Awake()
	{
		base.Awake();
		HLEventDispatch.RegisterInterest("OnPropertyStoreSave", this);
		HLEventDispatch.RegisterInterest("OnPropertyStoreLoad", this);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void Event_OnPropertyStoreSave(HLPropertyList propertyList)
	{
		propertyList.AddProperty("ServerDispatch_OutboxCount", m_outbox.Count);
		for (int i = 0; i < m_outbox.Count; i++)
		{
			OutgoingMessage outgoingMessage = m_outbox[i];
			propertyList.AddProperty(string.Format("ServerDispatch_Outbox{0}_Type", i), (int)outgoingMessage.m_type);
			propertyList.AddProperty(string.Format("ServerDispatch_Outbox{0}_FromPlayerId", i), outgoingMessage.m_fromPlayerId);
			propertyList.AddProperty(string.Format("ServerDispatch_Outbox{0}_ToPlayerId", i), outgoingMessage.m_toPlayerId);
			propertyList.AddProperty(string.Format("ServerDispatch_Outbox{0}_MessageType", i), outgoingMessage.m_messageType);
			propertyList.AddProperty(string.Format("ServerDispatch_Outbox{0}_MessageFlags", i), outgoingMessage.m_messageFlags);
			propertyList.AddProperty(string.Format("ServerDispatch_Outbox{0}_MessageData", i), outgoingMessage.m_messageData);
			propertyList.AddProperty(string.Format("ServerDispatch_Outbox{0}_GiftProductId", i), outgoingMessage.m_giftProductId);
			propertyList.AddProperty(string.Format("ServerDispatch_Outbox{0}_GiftQuantity", i), outgoingMessage.m_giftQuantity);
			propertyList.AddProperty(string.Format("ServerDispatch_Outbox{0}_MsgMarker", i), outgoingMessage.m_messageMarker);
		}
	}

	private void Event_OnPropertyStoreLoad(HLPropertyList propertyList)
	{
		int num = 0;
		if (propertyList.PropertyValid("ServerDispatch_OutboxCount"))
		{
			num = propertyList.AsInt("ServerDispatch_OutboxCount");
		}
		m_outbox.Clear();
		for (int i = 0; i < num; i++)
		{
			OutgoingMessage outgoingMessage = new OutgoingMessage();
			string propertyName = string.Format("ServerDispatch_Outbox{0}_Type", i);
			if (propertyList.PropertyValid(propertyName))
			{
				outgoingMessage.m_type = (OutgoingMessage.OutgoingType)propertyList.AsInt(propertyName);
			}
			propertyName = string.Format("ServerDispatch_Outbox{0}_FromPlayerId", i);
			if (propertyList.PropertyValid(propertyName))
			{
				outgoingMessage.m_fromPlayerId = propertyList.AsLong(propertyName);
			}
			propertyName = string.Format("ServerDispatch_Outbox{0}_ToPlayerId", i);
			if (propertyList.PropertyValid(propertyName))
			{
				outgoingMessage.m_toPlayerId = propertyList.AsLong(propertyName);
			}
			propertyName = string.Format("ServerDispatch_Outbox{0}_MessageType", i);
			if (propertyList.PropertyValid(propertyName))
			{
				outgoingMessage.m_messageType = propertyList.AsInt(propertyName);
			}
			propertyName = string.Format("ServerDispatch_Outbox{0}_MessageFlags", i);
			if (propertyList.PropertyValid(propertyName))
			{
				outgoingMessage.m_messageFlags = propertyList.AsInt(propertyName);
			}
			propertyName = string.Format("ServerDispatch_Outbox{0}_MessageData", i);
			if (propertyList.PropertyValid(propertyName))
			{
				outgoingMessage.m_messageData = propertyList.AsString(propertyName);
			}
			propertyName = string.Format("ServerDispatch_Outbox{0}_GiftProductId", i);
			if (propertyList.PropertyValid(propertyName))
			{
				outgoingMessage.m_giftProductId = propertyList.AsString(propertyName);
			}
			propertyName = string.Format("ServerDispatch_Outbox{0}_GiftQuantity", i);
			if (propertyList.PropertyValid(propertyName))
			{
				outgoingMessage.m_giftQuantity = propertyList.AsInt(propertyName);
			}
			propertyName = string.Format("ServerDispatch_Outbox{0}_MsgMarker", i);
			if (propertyList.PropertyValid(propertyName))
			{
				outgoingMessage.m_messageMarker = propertyList.AsLong(propertyName);
			}
			m_outbox.Add(outgoingMessage);
		}
	}

	private void DoFetchMessages()
	{
		StartCoroutine(CTNetGetMessages.send(GetMessagesCallback));
	}

	public void OnMessageArrayReceived(MessageItem[] messages)
	{
		m_messages = new List<MessageEntry>();
		long num = 0L;
		foreach (MessageItem item in messages)
		{
			MessageEntry messageEntry = new MessageEntry(item);
			m_messages.Add(messageEntry);
			if (messageEntry.MessageID > num)
			{
				num = messageEntry.MessageID;
			}
		}
		if (num != m_lastFetchedMessageId && m_lastFetchedMessageId != 0)
		{
			HLEventDispatch.GenerateEvent("OnInboxMessagesHasNewMessage");
		}
		m_lastFetchedMessageId = num;
		HLEventDispatch.GenerateEvent("OnInboxMessagesFetched");
	}

	public void GetMessagesCallback(int status, object value)
	{
		switch (status)
		{
		case 0:
		{
			GetMessagesResponse getMessagesResponse = value as GetMessagesResponse;
			OnMessageArrayReceived(getMessagesResponse.Messages);
			break;
		}
		}
	}

	private void DoPostMessage()
	{
		if (m_currentOutgoing.m_type == OutgoingMessage.OutgoingType.Send)
		{
			PostMessageRequest postMessageRequest = new PostMessageRequest();
			postMessageRequest.Message = new MessageItem();
			if (HLBuildConfiguration.Current == HLBuildConfiguration.Build.Development)
			{
				postMessageRequest.BuildType = "dev";
			}
			if (HLBuildConfiguration.Current == HLBuildConfiguration.Build.QA)
			{
				postMessageRequest.BuildType = "qa";
			}
			string empty = string.Empty;
			if (SLPluginSocial.LocalLoggedIn(SLSocialNetworkType.GameCenter))
			{
				empty = SLPluginSocial.LocalUser(SLSocialNetworkType.GameCenter).name;
			}
			if (SLPluginSocial.LocalLoggedIn(SLSocialNetworkType.Facebook))
			{
				empty = SLPluginSocial.LocalUser(SLSocialNetworkType.Facebook).name;
			}
			postMessageRequest.PlayerFullName = empty;
			postMessageRequest.Message.MessageCaption = string.Empty;
			postMessageRequest.Message.MessageBody = m_currentOutgoing.m_messageData;
			postMessageRequest.Message.MessageType = m_currentOutgoing.m_messageType;
			postMessageRequest.Message.MessageFlags = m_currentOutgoing.m_messageFlags;
			postMessageRequest.Message.GiftProductId = m_currentOutgoing.m_giftProductId;
			postMessageRequest.Message.GiftQuantity = m_currentOutgoing.m_giftQuantity;
			postMessageRequest.Message.MessageMarker = m_currentOutgoing.m_messageMarker;
			postMessageRequest.Message.ToId = m_currentOutgoing.m_toPlayerId;
			postMessageRequest.Message.FromId = m_currentOutgoing.m_fromPlayerId;
			StartCoroutine(CTNetPostMessage.send(postMessageRequest, PostMessagesCallback));
		}
	}

	public void PostMessagesCallback(int status, object value)
	{
		if (status == 0)
		{
			m_outbox.Remove(m_currentOutgoing);
			m_currentOutgoing = null;
		}
	}
}
