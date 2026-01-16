using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using CTNetTypes;
using Hardlight;
using Hardlight.Localisation;
using SonicDash.Analytics;
using SonicDash.Events;
using SonicDash.UI;

namespace SonicDash.Inventory
{
	public class InboxManager : MonoSingleton<InboxManager>
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		[PlayerStateStruct]
		public struct InboxItem
		{
			public int TitleId { get; private set; }

			public int DescriptionId { get; private set; }

			public string DescriptionString { get; private set; }

			public string ProductId { get; private set; }

			public int RewardInteger { get; private set; }

			public long MessageID { get; private set; }

			public int MenuPage { get; private set; }

			public int MessageType { get; private set; }

			public int NewRank { get; private set; }

			public void SetTitleId(LanguageStringIdentifier id)
			{
				TitleId = (int)id;
			}

			public void SetDescriptionId(LanguageStringIdentifier id)
			{
				DescriptionId = (int)id;
			}

			public void SetDescriptionString(string description)
			{
				DescriptionString = description;
			}

			public void SetProductId(string productId)
			{
				ProductId = productId;
			}

			public void SetRewardInteger(int rewardInteger)
			{
				RewardInteger = rewardInteger;
			}

			public void SetMessageID(long messageID)
			{
				MessageID = messageID;
			}

			public void SetMenuPage(int menuPage)
			{
				MenuPage = menuPage;
			}

			public void SetMessageType(int messageType)
			{
				MessageType = messageType;
			}

			public void SetupPromotionMessage(string description, int newRank)
			{
				NewRank = newRank;
				DescriptionString = description;
			}

			public LanguageStringIdentifier GetTitleId()
			{
				return (LanguageStringIdentifier)TitleId;
			}

			public LanguageStringIdentifier GetDescriptionId()
			{
				return (LanguageStringIdentifier)DescriptionId;
			}

			public string GetDescriptionString()
			{
				if (MessageID <= 0)
				{
					if (DescriptionId != 0)
					{
						return HLLanguage.Strings.GetString((LanguageStringIdentifier)DescriptionId);
					}
					return DescriptionString;
				}
				return MonoSingleton<InboxManager>.Instance.LookUpRemoteItemDescription(MessageID);
			}

			public string GetTitleString()
			{
				if (MessageID <= 0)
				{
					return HLLanguage.Strings.GetString((LanguageStringIdentifier)TitleId);
				}
				return MonoSingleton<InboxManager>.Instance.LookUpRemoteItemCaption(MessageID);
			}
		}

		private List<InboxItem> m_remoteInboxItemCache;

		private Dictionary<long, string> m_remoteMessageStringCache;

		private Dictionary<long, string> m_remoteMessageCaptionStringCache;

		private const int MaxPositionIds = 16;

		private readonly LanguageStringIdentifier[] s_positionIds = new LanguageStringIdentifier[16]
		{
			LanguageStringIdentifier.EVENT_RANK_POSITION_1,
			LanguageStringIdentifier.EVENT_RANK_POSITION_2,
			LanguageStringIdentifier.EVENT_RANK_POSITION_3,
			LanguageStringIdentifier.EVENT_RANK_POSITION_4,
			LanguageStringIdentifier.EVENT_RANK_POSITION_5,
			LanguageStringIdentifier.EVENT_RANK_POSITION_6,
			LanguageStringIdentifier.EVENT_RANK_POSITION_7,
			LanguageStringIdentifier.EVENT_RANK_POSITION_8,
			LanguageStringIdentifier.EVENT_RANK_POSITION_9,
			LanguageStringIdentifier.EVENT_RANK_POSITION_10,
			LanguageStringIdentifier.EVENT_RANK_POSITION_11,
			LanguageStringIdentifier.EVENT_RANK_POSITION_12,
			LanguageStringIdentifier.EVENT_RANK_POSITION_13,
			LanguageStringIdentifier.EVENT_RANK_POSITION_14,
			LanguageStringIdentifier.EVENT_RANK_POSITION_15,
			LanguageStringIdentifier.EVENT_RANK_POSITION_16
		};

		public int NumItems
		{
			get
			{
				return PlayerState.Instance.LocalInboxItems.Count + m_remoteInboxItemCache.Count;
			}
		}

		public bool IsUpdated { get; set; }

		public void AddItem(LanguageStringIdentifier titleId, LanguageStringIdentifier descriptionId, MenuPageIdentifier menuPage)
		{
			using (PlayerStateWriter writer = new PlayerStateWriter("Add Inbox Item"))
			{
				AddItem(titleId, descriptionId, menuPage, writer);
			}
		}

		public void AddItem(LanguageStringIdentifier titleId, LanguageStringIdentifier descriptionId, MenuPageIdentifier menuPage, PlayerStateWriter writer)
		{
			AddItemInternal(titleId, descriptionId, string.Empty, string.Empty, 0, menuPage, writer);
		}

		public void AddItem(LanguageStringIdentifier titleId, LanguageStringIdentifier descriptionId, string productId, int quantity)
		{
			using (PlayerStateWriter writer = new PlayerStateWriter("Add Inbox Item"))
			{
				AddItem(titleId, descriptionId, productId, quantity, writer);
			}
		}

		public void AddItem(LanguageStringIdentifier titleId, LanguageStringIdentifier descriptionId, string productId, int quantity, PlayerStateWriter writer)
		{
			AddItemInternal(titleId, descriptionId, string.Empty, productId, quantity, MenuPageIdentifier.None, writer);
		}

		public InboxItem AddItem(LanguageStringIdentifier titleId, string descriptionString, string productId, int quantity, PlayerStateWriter writer)
		{
			return AddItemInternal(titleId, LanguageStringIdentifier.None, descriptionString, productId, quantity, MenuPageIdentifier.None, writer);
		}

		private InboxItem AddItemInternal(LanguageStringIdentifier titleId, LanguageStringIdentifier descriptionId, string descriptionString, string productId, int quantity, MenuPageIdentifier menuPage, PlayerStateWriter writer)
		{
			InboxItem inboxItem = default(InboxItem);
			inboxItem.SetTitleId(titleId);
			inboxItem.SetDescriptionId(descriptionId);
			inboxItem.SetDescriptionString(descriptionString);
			inboxItem.SetProductId(productId);
			inboxItem.SetRewardInteger(quantity);
			inboxItem.SetMenuPage((int)menuPage);
			inboxItem.SetMessageID(-PlayerState.Instance.NextInboxId);
			VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(productId);
			if (product != null && product.Category == VendorProduct.ProductCategory.PrizeBox)
			{
				for (int i = 0; i < quantity; i++)
				{
					writer.PlayerState.AddToInbox(inboxItem);
					writer.PlayerState.IncrementNextInboxId();
				}
				Telemetry.A2_BenefitGranted(product, quantity, null, ProvideContentSource.Reward, "Inbox");
				return inboxItem;
			}
			writer.PlayerState.AddToInbox(inboxItem);
			writer.PlayerState.IncrementNextInboxId();
			return inboxItem;
		}

		public int FindItemLinkedToMenuPage(MenuPageIdentifier menuPage)
		{
			for (int i = 0; i < PlayerState.Instance.LocalInboxItems.Count; i++)
			{
				if (PlayerState.Instance.LocalInboxItems[i].MenuPage == (int)menuPage)
				{
					return i;
				}
			}
			return -1;
		}

		public InboxItem GetItem(int item)
		{
			if (item < PlayerState.Instance.LocalInboxItems.Count)
			{
				return PlayerState.Instance.LocalInboxItems[item];
			}
			int index = item - PlayerState.Instance.LocalInboxItems.Count;
			return m_remoteInboxItemCache[index];
		}

		public void ClaimPrize(InboxItem item)
		{
			if (item.MessageID > 0)
			{
				for (int i = 0; i < m_remoteInboxItemCache.Count; i++)
				{
					if (m_remoteInboxItemCache[i].MessageID != item.MessageID)
					{
						continue;
					}
					MonoSingleton<PrizeManager>.Instance.ResetPrizeLog();
					using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("Claim Remote Inbox Item"))
					{
						if (m_remoteInboxItemCache[i].ProductId.Length != 0)
						{
							MonoSingleton<PrizeManager>.Instance.AwardPrize(m_remoteInboxItemCache[i].ProductId, m_remoteInboxItemCache[i].RewardInteger, false, playerStateWriter);
						}
						MessageClaim messageClaim = new MessageClaim();
						messageClaim.MessageId = item.MessageID;
						playerStateWriter.AttachMessageClaim(messageClaim);
						playerStateWriter.PlayerState.RecordClaimedMessage(item.MessageID);
					}
					m_remoteInboxItemCache.RemoveAt(i);
					break;
				}
				HLEventDispatch.GenerateEvent("OnInboxMessageClaimed", true);
				return;
			}
			for (int j = 0; j < PlayerState.Instance.LocalInboxItems.Count; j++)
			{
				if (PlayerState.Instance.LocalInboxItems[j].MessageID != item.MessageID)
				{
					continue;
				}
				MonoSingleton<PrizeManager>.Instance.ResetPrizeLog();
				using (PlayerStateWriter playerStateWriter2 = new PlayerStateWriter("Claim Inbox Item"))
				{
					if (item.ProductId.Length != 0)
					{
						MonoSingleton<PrizeManager>.Instance.AwardPrize(item.ProductId, item.RewardInteger, false, playerStateWriter2);
					}
					playerStateWriter2.PlayerState.RemoveFromInbox(j);
				}
				break;
			}
			HLEventDispatch.GenerateEvent("OnInboxMessageClaimed", false);
		}

		public string LookUpRemoteItemDescription(long messageId)
		{
			string value;
			if (m_remoteMessageStringCache.TryGetValue(messageId, out value))
			{
				return value;
			}
			return HLLanguage.Strings.GetString(LanguageStringIdentifier.INBOX_DEFAULT_MESSAGE);
		}

		public string LookUpRemoteItemCaption(long messageId)
		{
			string value;
			if (m_remoteMessageCaptionStringCache.TryGetValue(messageId, out value))
			{
				return value;
			}
			return HLLanguage.Strings.GetString(LanguageStringIdentifier.INBOX_DEFAULT_MESSAGE);
		}

		public void Refresh()
		{
			RefreshRemoteInboxItems();
		}

		private void Start()
		{
			m_remoteInboxItemCache = new List<InboxItem>();
			m_remoteMessageStringCache = new Dictionary<long, string>();
			m_remoteMessageCaptionStringCache = new Dictionary<long, string>();
			HLEventDispatch.RegisterInterest("OnInboxMessagesFetched", this);
			HLEventDispatch.RegisterInterest("OnInboxMessagesHasNewMessage", this);
		}

		private void Event_OnInboxMessagesFetched()
		{
			Refresh();
		}

		private void Event_OnInboxMessagesHasNewMessage()
		{
			Refresh();
		}

		private string ParseRemoteString(string message, int flags)
		{
			if ((flags & 1) != 0)
			{
				return message;
			}
			string[] array = message.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				int result;
				if (!int.TryParse(array[i], out result))
				{
					try
					{
						LanguageStringIdentifier stringID = (LanguageStringIdentifier)Enum.Parse(typeof(LanguageStringIdentifier), array[i]);
						array[i] = HLLanguage.Strings.GetString(stringID);
					}
					catch
					{
					}
				}
			}
			return string.Format(array[0], array.Skip(1).ToArray());
		}

		private void RefreshRemoteInboxItems()
		{
			m_remoteInboxItemCache.Clear();
			m_remoteMessageStringCache.Clear();
			m_remoteMessageCaptionStringCache.Clear();
			if (ServerDispatchMessages.Messages == null)
			{
				return;
			}
			for (int i = 0; i < ServerDispatchMessages.Messages.Count; i++)
			{
				if (!PlayerState.Instance.ClaimedRemoteInboxItems.Contains(ServerDispatchMessages.Messages[i].MessageID))
				{
					ServerDispatchMessages.MessageEntry messageEntry = ServerDispatchMessages.Messages[i];
					InboxItem item = default(InboxItem);
					m_remoteMessageStringCache.Add(messageEntry.MessageID, ParseRemoteString(messageEntry.Body, messageEntry.Flags));
					m_remoteMessageCaptionStringCache.Add(messageEntry.MessageID, ParseRemoteString(messageEntry.Caption, messageEntry.Flags));
					item.SetMessageID(messageEntry.MessageID);
					item.SetProductId(messageEntry.GiftProductId);
					item.SetRewardInteger(messageEntry.GiftQuantity);
					item.SetMessageType(messageEntry.MessageType);
					if (messageEntry.MessageType == 2)
					{
						Regex regex = new Regex("\\d+");
						string[] array = messageEntry.Body.Split(',');
						Match match = regex.Match(messageEntry.Body);
						int num = (match.Success ? int.Parse(match.Value) : 0);
						match = match.NextMatch();
						int num2 = (match.Success ? int.Parse(match.Value) : 0);
						match = match.NextMatch();
						int num3 = (match.Success ? int.Parse(match.Value) : 0);
						string format = HLLanguage.Strings.GetString(array[0]);
						string arg = ((num <= 16) ? HLLanguage.Strings.GetString(s_positionIds[num - 1]) : num.ToString());
						string eventRankString = MonoSingleton<EventsController>.Instance.GetEventRankString(num3);
						string description = string.Format(format, arg, num2, eventRankString);
						item.SetupPromotionMessage(description, num3);
					}
					m_remoteInboxItemCache.Add(item);
				}
			}
			for (int num4 = PlayerState.Instance.ClaimedRemoteInboxItems.Count - 1; num4 >= 0; num4--)
			{
				bool flag = false;
				for (int j = 0; j < ServerDispatchMessages.Messages.Count; j++)
				{
					if (ServerDispatchMessages.Messages[j].MessageID == PlayerState.Instance.ClaimedRemoteInboxItems[num4])
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("Clean Up Claimed Inbox Items"))
					{
						playerStateWriter.PlayerState.RemoveClaimedMessage(num4);
					}
				}
			}
		}

		public void AddTestRewards()
		{
			AddItem(LanguageStringIdentifier.INBOX_DEFAULT_TITLE, LanguageStringIdentifier.INBOX_DEFAULT_MESSAGE, "CharacterShadowBox", 1);
			AddItem(LanguageStringIdentifier.INBOX_DEFAULT_TITLE, LanguageStringIdentifier.INBOX_DEFAULT_MESSAGE, "SpriteBox", 1);
			AddItem(LanguageStringIdentifier.INBOX_DEFAULT_TITLE, LanguageStringIdentifier.INBOX_DEFAULT_MESSAGE, "SilverBox", 1);
			AddItem(LanguageStringIdentifier.INBOX_DEFAULT_TITLE, LanguageStringIdentifier.INBOX_DEFAULT_MESSAGE, "GoldBox", 1);
		}
	}
}
