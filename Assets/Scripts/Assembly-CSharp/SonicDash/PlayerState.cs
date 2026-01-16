using System;
using System.Collections.Generic;
using CTNetTypes;
using SonicDash.AgeRangeLimit;
using SonicDash.Constants;
using SonicDash.Inventory;
using SonicDash.Progress;
using SonicDash.Sprites;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash
{
	public class PlayerState
	{
		public class EditablePlayerState
		{
			private PlayerState m_playerState;

			public PlayerState Instance
			{
				get
				{
					return m_playerState;
				}
			}

			public int RedStarRingsFree
			{
				get
				{
					return m_playerState.RedStarRingsFree;
				}
			}

			public int RedStarRingsPurchased
			{
				get
				{
					return m_playerState.RedStarRingsPurchased;
				}
			}

			public int GoldRings
			{
				get
				{
					return m_playerState.Rings;
				}
			}

			public EditablePlayerState(PlayerState playerState)
			{
				m_playerState = playerState;
			}

			public void SetCharacterState(CharacterDefines.Type character, CharacterState state)
			{
				m_playerState.CharacterStates[character.ToString()] = state;
			}

			public void SetSpriteInventory(List<SpriteInstance> inventory, int[] slots)
			{
				m_playerState.SpriteInventoryState.Clear();
				for (int i = 0; i < inventory.Count; i++)
				{
					SpriteInstance spriteInstance = inventory[i];
					PackedSpriteState item = new PackedSpriteState
					{
						Sprite = spriteInstance.Parent.Definition,
						PackedData = spriteInstance.PackData()
					};
					m_playerState.SpriteInventoryState.Add(item);
				}
				for (int j = 0; j < slots.Length; j++)
				{
					if (slots[j] < m_playerState.SpriteInventoryState.Count)
					{
						m_playerState.SpriteSlots[j] = slots[j];
					}
					else
					{
						m_playerState.SpriteSlots[j] = -1;
					}
				}
			}

			public void SetNotificationEnabled(NotificationManager.NotificationType notificationType, bool b)
			{
				BitFlags32 bitFlags = m_playerState.NotificationsEnabledFlags;
				bitFlags.setIndex((int)notificationType, b);
				m_playerState.NotificationsEnabledFlags = bitFlags.ToInt();
			}

			public void SetInGameNotificationPromptShown(bool val)
			{
				m_playerState.InGameNotificationPromptShown = val;
			}

			public void SetDeviceNotificationPromptShown(bool b)
			{
				m_playerState.DeviceNotificationPromptShown = b;
			}

			public void SetMusicVolume(float f)
			{
				m_playerState.MusicVolume = f;
			}

			public void SetSFXVolume(float f)
			{
				m_playerState.SFXVolume = f;
			}

			public void AddRings(int count)
			{
				m_playerState.Rings += count;
			}

			public void AddFreeRedStarRings(int count)
			{
				m_playerState.RedStarRingsFree += count;
			}

			public void AddPurchasedRedStarRings(int count)
			{
				m_playerState.RedStarRingsPurchased += count;
			}

			public void SpendRedStarRings(int count)
			{
				int num = Math.Min(count, m_playerState.RedStarRingsFree);
				m_playerState.RedStarRingsFree -= num;
				count -= num;
				if (count > 0)
				{
					m_playerState.RedStarRingsPurchased -= count;
				}
			}

			public void AddTickets(int count)
			{
				m_playerState.Tickets += count;
			}

			public void SetTickets(int count)
			{
				m_playerState.Tickets = count;
			}

			public void SetLastTicketRefresh(DateTime refreshTime)
			{
				m_playerState.LastTicketRefresh = refreshTime;
			}

			public void SetWatchedLastTicketRefresh(DateTime watchedTime)
			{
				if (m_playerState.NumTicketAdsUsed == 0)
				{
					m_playerState.LastWatchedTicketAd = watchedTime;
				}
				m_playerState.NumTicketAdsUsed++;
			}

			public void ResetWatchedLastTicketRefresh(DateTime resetTime)
			{
				m_playerState.NumTicketAdsUsed = 0;
				m_playerState.LastWatchedTicketAd = resetTime;
			}

			public void SetLastSpriteDropRefresh(HLTime.HLDateTime refreshTime)
			{
				m_playerState.LastSpriteDropRefresh = refreshTime;
			}

			public void AddXP(int count)
			{
				m_playerState.XP = Mathf.Clamp(m_playerState.XP + count, 0, MonoSingleton<ProgressLadderManager>.Instance.GetMaxXP());
			}

			public void SetXP(int xp)
			{
				m_playerState.XP = Mathf.Min(xp, MonoSingleton<ProgressLadderManager>.Instance.GetMaxXP());
			}

			public void SetProgressLadderAnimatedXPAmount(int count)
			{
				m_playerState.ProgressLadderAnimatedXPAmount = count;
			}

			public void SetProgressLadderFirstXPAmount(int count)
			{
				m_playerState.ProgressLadderFirstXPAmount = count;
			}

			public void SetGlobalMultiplier(float amount)
			{
				m_playerState.GlobalMultiplier = amount;
			}

			public void SetStat(string key, long value)
			{
				if (!m_playerState.Stats.ContainsKey(key))
				{
					m_playerState.Stats.Add(key, value);
				}
				else
				{
					m_playerState.Stats[key] = value;
				}
			}

			public void SetVipSubscriptionDate(DateTime datetime)
			{
				m_playerState.VipSubscriptionDate = datetime;
			}

			public void SetVipDurationHours(int hours)
			{
				m_playerState.VipDurationHours = hours;
			}

			public void IncrementVipPurchases()
			{
				m_playerState.VipPurchases++;
			}

			public void SetCharacterSlots(CharacterDefines.Type[] characterSlots)
			{
				m_playerState.CharacterSlots[0] = (int)characterSlots[0];
				m_playerState.CharacterSlots[1] = (int)characterSlots[1];
				m_playerState.CharacterSlots[2] = (int)characterSlots[2];
			}

			public void SetNumUnlockedSpriteInventorySlots(int numUnlockedSlots)
			{
				m_playerState.NumUnlockedSpriteInventorySlots = numUnlockedSlots;
			}

			public void UnlockSpriteInventorySlots(int numSlots)
			{
				m_playerState.NumUnlockedSpriteInventorySlots += numSlots;
			}

			public void SetSpriteSlotUnlocked(int slot, bool unlocked)
			{
				if (slot < m_playerState.SpriteSlotUnlocks.Length)
				{
					m_playerState.SpriteSlotUnlocks[slot] = (unlocked ? 1 : 0);
				}
			}

			public void SetFTUEMission(int i)
			{
				m_playerState.FTUEMission = i;
			}

			public void SetChainAMission(int i)
			{
				m_playerState.ChainAMission = i;
				m_playerState.ChainAMissionProgress = 0;
				m_playerState.ChainAMissionRuns = 0;
			}

			public void SetChainBMission(int i)
			{
				m_playerState.ChainBMission = i;
				m_playerState.ChainBMissionProgress = 0;
				m_playerState.ChainBMissionRuns = 0;
			}

			public void SetChainAMissionProgress(int progress)
			{
				m_playerState.ChainAMissionProgress = progress;
			}

			public void SetChainBMissionProgress(int progress)
			{
				m_playerState.ChainBMissionProgress = progress;
			}

			public void IncChainAMissionRuns()
			{
				m_playerState.ChainAMissionRuns++;
			}

			public void IncChainBMissionRuns()
			{
				m_playerState.ChainBMissionRuns++;
			}

			public void SetLastClaimDetails(int claimDay, HLTime.HLDateTime dateTime)
			{
				m_playerState.LastClaimedDay = claimDay;
				m_playerState.LastClaimDate = dateTime;
			}

			public void SetBestScore(long i, PlayerSnapshot snapShot)
			{
				m_playerState.BestScore = i;
				m_playerState.BestScoreSnapShotPlayerData1 = snapShot.PlayerData1;
				m_playerState.BestScoreSnapShotPlayerData2 = snapShot.PlayerData2;
			}

			public void SetCharacterUnlocks(int characterUnlocks)
			{
				m_playerState.CharacterUnlocks = characterUnlocks;
			}

			public void AddEnteredEvent(int eventId)
			{
				if (!m_playerState.EnteredEvents.Contains(eventId))
				{
					m_playerState.EnteredEvents.Add(eventId);
				}
			}

			public void RemoveEnteredEvent(int eventId)
			{
				m_playerState.EnteredEvents.Remove(eventId);
			}

			public void SetFirstEventPlayTime(DateTime time)
			{
				m_playerState.FirstEventPlayTime = time;
			}

			public bool LogFTUEActionTriggered(string name)
			{
				if (m_playerState.FTUEActionsTriggered.Contains(name))
				{
					return false;
				}
				m_playerState.FTUEActionsTriggered.Add(name);
				return true;
			}

			public void AddToInventory(string id, int count)
			{
				int value;
				if (m_playerState.Inventory.TryGetValue(id, out value))
				{
					m_playerState.Inventory[id] = value + count;
				}
				else
				{
					m_playerState.Inventory.Add(id, count);
				}
			}

			public void AddToInbox(InboxManager.InboxItem item)
			{
				m_playerState.LocalInboxItems.Add(item);
			}

			public void RemoveFromInbox(int index)
			{
				m_playerState.LocalInboxItems.RemoveAt(index);
			}

			public void IncrementNextInboxId()
			{
				m_playerState.NextInboxId++;
			}

			public void RecordClaimedMessage(long messageId)
			{
				m_playerState.ClaimedRemoteInboxItems.Add(messageId);
			}

			public void RemoveClaimedMessage(int index)
			{
				m_playerState.ClaimedRemoteInboxItems.RemoveAt(index);
			}

			public void SetLastDataSpawnedRSR(HLTime.HLDateTime lastDaySpawned)
			{
				m_playerState.LastDaySpawnedRSR = lastDaySpawned;
			}

			public void setNumRSRCollectedToday(int count)
			{
				m_playerState.NumRSRCollectedToday = count;
			}

			public void SetAchievementProgress(string achievementName, float progress)
			{
				m_playerState.AchievementProgress[achievementName] = progress;
			}

			public void SetPlayersAge(int age)
			{
				m_playerState.PlayersAge = age;
				m_playerState.PlayersAgeRangeMin = age;
				m_playerState.PlayersAgeRangeMax = age;
				m_playerState.PlayersAgeDateSet = HLTime.GetCurrentTime();
			}

			public void SetPlayersAgeRange(int min, int max)
			{
				m_playerState.PlayersAgeRangeMin = min;
				m_playerState.PlayersAgeRangeMax = max;
				m_playerState.PlayersAgeDateSet = HLTime.GetCurrentTime();
			}

			public void ResetVipUpsellEventDate(DateTime date)
			{
				m_playerState.CurrentVipUpsellEventDate = date;
				m_playerState.CurrentVipUpsellEventCounter = 0;
			}

			public void IncrementVipUpsellEventCounter()
			{
				m_playerState.CurrentVipUpsellEventCounter++;
			}

			public void ResetVipUpsellDailyDate(DateTime date)
			{
				m_playerState.CurrentVipUpsellDailyDate = date;
				m_playerState.CurrentVipUpsellDailyCounter = 0;
			}

			public void IncrementVipUpsellDailyCounter()
			{
				m_playerState.CurrentVipUpsellDailyCounter++;
			}

			public void SetAppRated(string version)
			{
				m_playerState.AppRated = true;
				m_playerState.AppRatedVersion = version;
			}

			public void SetCompletedFTUEPhases(int completedPhases)
			{
				m_playerState.CompletedFTUEPhases = completedPhases;
			}

			public void SetActiveFTUEPhases(int activePhases)
			{
				m_playerState.ActiveFTUEPhases = activePhases;
			}

			public void MarkFacebookLoginRewardAsReceived()
			{
				m_playerState.FacebookLoginRewarded = true;
			}

			public void SetDialogManagerProperty(string key, string value)
			{
				if (key != null)
				{
					if (value == null)
					{
						value = string.Empty;
					}
					m_playerState.DialogManager[key] = value;
				}
			}

			public void SetTargettedOfferImpressionID(int impressionID)
			{
				m_playerState.TargettedOfferImpressionID = impressionID;
			}

			public void SetTargettedOfferPurchaseID(int purchaseID)
			{
				m_playerState.TargettedOfferPurchaseID = purchaseID;
			}

			public void SetCurrentTargettedOffer(string productId)
			{
				m_playerState.CurrentTargettedOffer = productId;
			}

			public void IncreaseTargettedOfferImpressionHistory(string key)
			{
				int value;
				if (m_playerState.TargettedOfferImpressionHistory.TryGetValue(key, out value))
				{
					m_playerState.TargettedOfferImpressionHistory[key] = value + 1;
				}
				else
				{
					m_playerState.TargettedOfferImpressionHistory.Add(key, 1);
				}
			}

			public void IncreaseTargettedOfferPurchaseHistory(string key)
			{
				int value;
				if (m_playerState.TargettedOfferPurchaseHistory.TryGetValue(key, out value))
				{
					m_playerState.TargettedOfferPurchaseHistory[key] = value + 1;
				}
				else
				{
					m_playerState.TargettedOfferPurchaseHistory.Add(key, 1);
				}
			}

			public void ResetTargettedOfferImpressionHistory()
			{
				m_playerState.TargettedOfferImpressionHistory.Clear();
			}

			public void ResetTargettedOfferPurchaseHistory()
			{
				m_playerState.TargettedOfferPurchaseHistory.Clear();
			}

			public void SetTurboCharger(HLTime.HLDateTime aquiredTime, float additionalModifier)
			{
				m_playerState.TurboChargeAquiredTime = aquiredTime;
				m_playerState.TurboChargeAdditionalMultiplier = additionalModifier;
			}

			public void AddFriendRequest(FriendRequestManager.PendingFriendRequest request)
			{
				m_playerState.FriendsRequests.Add(request);
			}

			public void ChangeFriendRequestStatus(string friendCode, FriendRequestManager.RequestStatus newStatus)
			{
				for (int i = 0; i < m_playerState.FriendsRequests.Count; i++)
				{
					if (m_playerState.FriendsRequests[i].FriendCode.Equals(friendCode))
					{
						if (newStatus == FriendRequestManager.RequestStatus.Accepted || newStatus == FriendRequestManager.RequestStatus.Deleted)
						{
							m_playerState.FriendsRequests.RemoveAt(i);
							break;
						}
						FriendRequestManager.PendingFriendRequest value = new FriendRequestManager.PendingFriendRequest
						{
							FriendCode = friendCode,
							RequestCurrentStatus = newStatus
						};
						m_playerState.FriendsRequests[i] = value;
						break;
					}
				}
			}

			public void SetShowStorePricesMigrationDialog(bool show)
			{
				m_playerState.ShowStorePricesMigrationDialog = show;
			}
		}

		private readonly string[] CharacterNames = Enum.GetNames(typeof(CharacterDefines.Type));

		private static PlayerState m_instance;

		public static PlayerState Instance
		{
			get
			{
				return m_instance;
			}
		}

		public int ProfileAPIVersion { get; private set; }

		public int ProfileDevelopmentVersion { get; private set; }

		public int XP { get; private set; }

		public int GetXPLevel
		{
			get
			{
				return MonoSingleton<ProgressLadderManager>.Instance.GetLevelForXp(XP);
			}
		}

		public int ProgressLadderAnimatedXPAmount { get; private set; }

		public int ProgressLadderFirstXPAmount { get; private set; }

		public float GlobalMultiplier { get; private set; }

		public int Rings { get; private set; }

		public int RedStarRings
		{
			get
			{
				return RedStarRingsFree + RedStarRingsPurchased;
			}
		}

		private int RedStarRingsFree { get; set; }

		private int RedStarRingsPurchased { get; set; }

		public int Tickets { get; private set; }

		public DateTime LastTicketRefresh { get; private set; }

		public DateTime LastWatchedTicketAd { get; private set; }

		public int NumTicketAdsUsed { get; private set; }

		public HLTime.HLDateTime LastSpriteDropRefresh { get; private set; }

		public Dictionary<string, CharacterState> CharacterStates { get; private set; }

		public Dictionary<string, long> Stats { get; private set; }

		public DateTime VipSubscriptionDate { get; private set; }

		public int VipDurationHours { get; private set; }

		public int VipPurchases { get; private set; }

		[Obsolete("Use FTUEManager instead")]
		public Dictionary<string, int> FTUEState { get; private set; }

		public int FTUEMission { get; private set; }

		public int ChainAMission { get; private set; }

		public int ChainBMission { get; private set; }

		public int ChainAMissionProgress { get; private set; }

		public int ChainBMissionProgress { get; private set; }

		[Obsolete("Use FTUEManager instead")]
		public int EnerbeamTutorialComplete { get; private set; }

		[Obsolete("Use FTUEManager instead")]
		public int JunctionTutorialComplete { get; private set; }

		[Obsolete("Use FTUEManager instead")]
		public int GameplayTutorialComplete { get; private set; }

		[Obsolete("Use FTUEManager instead")]
		public bool KnucklesTutorialComplete { get; private set; }

		public int[] CharacterSlots { get; private set; }

		public int[] SpriteSlots { get; private set; }

		public int[] SpriteSlotUnlocks { get; private set; }

		public HLTime.HLDateTime LastClaimDate { get; private set; }

		public int LastClaimedDay { get; private set; }

		public int CharacterUnlocks { get; private set; }

		public long BestScore { get; private set; }

		public long BestScoreSnapShotPlayerData1 { get; private set; }

		public long BestScoreSnapShotPlayerData2 { get; private set; }

		public int NumUnlockedSpriteInventorySlots { get; private set; }

		public List<PackedSpriteState> SpriteInventoryState { get; private set; }

		public List<int> EnteredEvents { get; private set; }

		public DateTime FirstEventPlayTime { get; private set; }

		public Dictionary<string, int> Inventory { get; private set; }

		public List<InboxManager.InboxItem> LocalInboxItems { get; private set; }

		public long NextInboxId { get; private set; }

		public List<long> ClaimedRemoteInboxItems { get; private set; }

		public int ChainAMissionRuns { get; private set; }

		public int ChainBMissionRuns { get; private set; }

		public List<string> FTUEActionsTriggered { get; private set; }

		public List<FriendRequestManager.PendingFriendRequest> FriendsRequests { get; private set; }

		[Obsolete("Use IsNotificationEnabled instead")]
		public bool SpriteNotificationEnabled { get; private set; }

		[Obsolete("Use IsNotificationEnabled instead")]
		public bool TicketNotificationEnabled { get; private set; }

		[Obsolete("Use IsNotificationEnabled instead")]
		public bool NewEventNotificationEnabled { get; private set; }

		[Obsolete("Use IsNotificationEnabled instead")]
		public bool EventNearlyOverNotificationEnabled { get; private set; }

		[Obsolete("Use IsNotificationEnabled instead")]
		public bool EventOverNotificationEnabled { get; private set; }

		[Obsolete("Use IsNotificationEnabled instead")]
		public bool PlayReminderNotificationEnabled { get; private set; }

		[Obsolete("Use IsNotificationEnabled instead")]
		public bool FriendsNotificationEnabled { get; private set; }

		[Obsolete("Use HasNotificationBeenRequested instead")]
		public bool SeenEventNearlyOverPopup { get; private set; }

		[Obsolete("Use HasNotificationBeenRequested instead")]
		public bool SeenTicketsOverPopup { get; private set; }

		[Obsolete("Use HasNotificationBeenRequested instead")]
		public bool SeenEventRewardPopup { get; private set; }

		[Obsolete("Use IsNotificationEnabled instead")]
		public Dictionary<string, bool> NotificationsEnabled { get; private set; }

		public int NotificationsEnabledFlags { get; private set; }

		public bool InGameNotificationPromptShown { get; private set; }

		public bool DeviceNotificationPromptShown { get; private set; }

		public Dictionary<string, float> AchievementProgress { get; private set; }

		public float MusicVolume { get; private set; }

		public float SFXVolume { get; private set; }

		public HLTime.HLDateTime LastDaySpawnedRSR { get; private set; }

		public int NumRSRCollectedToday { get; private set; }

		public int PlayersAge { get; private set; }

		public int PlayersAgeRangeMin { get; private set; }

		public int PlayersAgeRangeMax { get; private set; }

		public HLTime.HLDateTime PlayersAgeDateSet { get; private set; }

		public DateTime CurrentVipUpsellEventDate { get; private set; }

		public int CurrentVipUpsellEventCounter { get; private set; }

		public DateTime CurrentVipUpsellDailyDate { get; private set; }

		public int CurrentVipUpsellDailyCounter { get; private set; }

		public bool AppRated { get; private set; }

		public string AppRatedVersion { get; private set; }

		public int CompletedFTUEPhases { get; private set; }

		public int ActiveFTUEPhases { get; private set; }

		public bool FacebookLoginRewarded { get; private set; }

		public Dictionary<string, string> DialogManager { get; private set; }

		public int TargettedOfferImpressionID { get; private set; }

		public int TargettedOfferPurchaseID { get; private set; }

		public string CurrentTargettedOffer { get; private set; }

		public Dictionary<string, int> TargettedOfferImpressionHistory { get; private set; }

		public Dictionary<string, int> TargettedOfferPurchaseHistory { get; private set; }

		public bool ShowStorePricesMigrationDialog { get; private set; }

		public HLTime.HLDateTime TurboChargeAquiredTime { get; private set; }

		public float TurboChargeAdditionalMultiplier { get; private set; }

		public PlayerState()
		{
			CharacterStates = new Dictionary<string, CharacterState>();
			Stats = new Dictionary<string, long>();
			CharacterSlots = new int[3];
			SpriteSlots = new int[3];
			SpriteSlotUnlocks = new int[3];
			FTUEState = new Dictionary<string, int>();
			SpriteInventoryState = new List<PackedSpriteState>();
			EnteredEvents = new List<int>();
			Inventory = new Dictionary<string, int>();
			DialogManager = new Dictionary<string, string>();
			TargettedOfferImpressionID = 0;
			TargettedOfferPurchaseID = 0;
			CurrentTargettedOffer = null;
			TargettedOfferImpressionHistory = new Dictionary<string, int>();
			TargettedOfferPurchaseHistory = new Dictionary<string, int>();
			LocalInboxItems = new List<InboxManager.InboxItem>();
			ClaimedRemoteInboxItems = new List<long>();
			FTUEActionsTriggered = new List<string>();
			FriendsRequests = new List<FriendRequestManager.PendingFriendRequest>();
			NotificationsEnabled = new Dictionary<string, bool>();
			AchievementProgress = new Dictionary<string, float>();
		}

		public CharacterState GetCharacterState(CharacterDefines.Type character)
		{
			CharacterState value;
			if (CharacterStates.TryGetValue(CharacterNames[(int)character], out value))
			{
				return value;
			}
			return default(CharacterState);
		}

		public CharacterDefines.Type GetCharacterSlot(int slotNum)
		{
			if (slotNum >= CharacterSlots.Length)
			{
				return CharacterDefines.Type.None;
			}
			return (CharacterDefines.Type)CharacterSlots[slotNum];
		}

		public int GetSpriteInventoryIndexInSlot(int slotNum)
		{
			int result = -1;
			if (slotNum >= 0 && slotNum < SpriteSlots.Length)
			{
				result = SpriteSlots[slotNum];
			}
			return result;
		}

		public int GetSlotForSpriteInventoryIndex(int inventoryIndex)
		{
			for (int i = 0; i < SpriteSlots.Length; i++)
			{
				if (SpriteSlots[i] == inventoryIndex)
				{
					return i;
				}
			}
			return -1;
		}

		public bool GetSpriteSlotUnlocked(int slotNum)
		{
			if (slotNum >= SpriteSlotUnlocks.Length)
			{
				return false;
			}
			return (SpriteSlotUnlocks[slotNum] > 0) ? true : false;
		}

		public int GetInventoryCount(string inventoryID)
		{
			int value;
			if (Inventory.TryGetValue(inventoryID, out value))
			{
				return value;
			}
			return 0;
		}

		public bool IsPushNotificationEnabled()
		{
			return IsNotificationEnabled(NotificationManager.NotificationType.PushNotifications);
		}

		public bool IsNotificationEnabled(NotificationManager.NotificationType notificationType)
		{
			return ((BitFlags32)NotificationsEnabledFlags).isIndexSet((int)notificationType);
		}

		public static bool Submit(PlayerStateDictionary dictionary)
		{
			PlayerState playerState = new PlayerState();
			PlayerStateDictionary.ToPlayerState(dictionary, playerState);
			m_instance = playerState;
			if (playerState.ProfileAPIVersion == 0)
			{
				using (PlayerStateWriter parameter = new PlayerStateWriter("StateCreationTransactionName"))
				{
					HLEventDispatch.GenerateEvent("PlayerStateCreated", parameter);
					playerState.ProfileAPIVersion = 8;
					playerState.ProfileDevelopmentVersion = 1;
				}
			}
			else if (playerState.ProfileAPIVersion < 8)
			{
				while (playerState.ProfileAPIVersion < 8)
				{
					using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("StateMigrationTransactionName"))
					{
						playerStateWriter.MarkAsMigrationWriter();
						int num = playerState.ProfileAPIVersion + 1;
						HLEventDispatch.GenerateEvent("PlayerStateMigrated", playerStateWriter, playerState, num);
						if (num == 8)
						{
							MigrateStorePriceChanges();
							playerState.ShowStorePricesMigrationDialog = true;
						}
						playerState.ProfileAPIVersion = num;
					}
				}
			}
			if (playerState.PlayersAge > 0 && playerState.PlayersAgeRangeMin < 0 && playerState.PlayersAgeRangeMax < 0)
			{
				int playerAgeRangeMin;
				int playerAgeRangeMax;
				if (!MonoSingleton<AgeLimitManager>.Instance.ConvertPlayerAgeToRange(playerState.PlayersAge, out playerAgeRangeMin, out playerAgeRangeMax))
				{
				}
				using (PlayerStateWriter playerStateWriter2 = new PlayerStateWriter("setting players age range"))
				{
					playerStateWriter2.PlayerState.SetPlayersAgeRange(playerAgeRangeMin, playerAgeRangeMax);
					HLEventDispatch.GenerateEvent("PlayersAgeRangeSet", playerStateWriter2);
				}
			}
			HLEventDispatch.GenerateEvent("PlayerStatePreLoadCompleteCheck", playerState);
			HLEventDispatch.GenerateEvent("PlayerStateLoadComplete", playerState);
			return playerState.ProfileDevelopmentVersion == 1;
		}

		private static void MigrateStorePriceChanges()
		{
			Instance.RedStarRingsPurchased *= 8;
			Instance.RedStarRingsFree *= 6;
		}
	}
}
