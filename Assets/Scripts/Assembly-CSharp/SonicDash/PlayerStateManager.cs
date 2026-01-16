using System;
using System.Collections;
using System.Collections.Generic;
using CTNetTypes;
using HLPlugin;
using SonicDash.FTUE;
using SonicDash.Track;
using SonicDash.UI;

namespace SonicDash
{
	public class PlayerStateManager : MonoSingleton<PlayerStateManager>
	{
		public const string StateCreationTransactionName = "StateCreationTransactionName";

		public const string StateMigrationTransactionName = "StateMigrationTransactionName";

		private const string PlayerStateBase = "PSM_BasePlayerState";

		private const string BaseVersion = "PSM_BaseVersion";

		private const string TransactionCount = "PSM_TransactionCount";

		private const string TransactionName = "PSM_TransactionCount_{0}";

		private PlayerStateDictionary m_currentDictionary = new PlayerStateDictionary();

		private PlayerStateDictionary m_baseDictionary = new PlayerStateDictionary();

		private List<PlayerStateDataTransaction> m_transactions = new List<PlayerStateDataTransaction>();

		private int m_basePlayerStateVersion;

		private PlayerStateDictionary m_conflictingDictionary;

		private int m_conflictingVersion;

		public PlayerStateDataTransaction[] PlayerStateDataTransactions
		{
			get
			{
				return m_transactions.ToArray();
			}
		}

		public bool HasTransactionsPending
		{
			get
			{
				if (m_transactions.Count == 1 && m_transactions[0].TransactionName == "StateCreationTransactionName")
				{
					return false;
				}
				return m_transactions.Count > 0;
			}
		}

		public bool IsInConflict
		{
			get
			{
				return m_conflictingDictionary != null;
			}
		}

		public PlayerStateDictionary CurrentDictionary
		{
			get
			{
				return m_currentDictionary;
			}
		}

		public PlayerStateDictionary ConflictDictionary
		{
			get
			{
				return m_conflictingDictionary;
			}
		}

		public PlayerStateDataTransaction[] GetPlayerStateDataTransactions(int maxTransactions)
		{
			int count = Math.Min(maxTransactions, m_transactions.Count);
			return m_transactions.GetRange(0, count).ToArray();
		}

		private void Start()
		{
			HLEventDispatch.RegisterInterest("OnPropertyStoreSave", this);
			HLEventDispatch.RegisterInterest("OnPropertyStoreLoad", this);
		}

		public void PostTransaction(PlayerStateWriter writer)
		{
			bool flag = writer.IapData != null || writer.EventScoreData != null || writer.HiScoreData != null;
			if (!flag)
			{
				PlayerStateDictionary to = PlayerStateDictionary.FromPlayerState(PlayerState.Instance);
				PlayerStateDataTransaction playerStateDataTransaction = GenerateTransaction(writer.TransactionDescription, m_currentDictionary, to, false);
				if (playerStateDataTransaction == null)
				{
					return;
				}
			}
			if (!writer.IsMigrationWriter)
			{
				MonoSingleton<PlayerStats>.Instance.WriteValuesToPlayerState(writer);
			}
			PlayerStateDictionary playerStateDictionary = PlayerStateDictionary.FromPlayerState(PlayerState.Instance);
			PlayerStateDataTransaction playerStateDataTransaction2 = GenerateTransaction(writer.TransactionDescription, m_currentDictionary, playerStateDictionary, flag);
			if (playerStateDataTransaction2 != null)
			{
				playerStateDataTransaction2.IapInfo = writer.IapData;
				playerStateDataTransaction2.HiScore = writer.HiScoreData;
				playerStateDataTransaction2.EventScore = writer.EventScoreData;
				playerStateDataTransaction2.MessageClaim = writer.MessageClaim;
				playerStateDataTransaction2.RedStarRingsFreeDelta = writer.PlayerState.RedStarRingsFree - writer.InitialFreeRedStarRingCount;
				playerStateDataTransaction2.RedStarRingsPurchasedDelta = writer.PlayerState.RedStarRingsPurchased - writer.InitialPurchasedRedStarRingCount;
				playerStateDataTransaction2.GoldRingsDelta = writer.PlayerState.GoldRings - writer.InitialGoldRingCount;
				m_transactions.Add(playerStateDataTransaction2);
				m_currentDictionary = playerStateDictionary;
				HLNetObjectMap objectMap = new HLNetObjectMap();
				playerStateDataTransaction2.serialize(objectMap);
				if (HLPropertyStore.CanSave)
				{
					HLPropertyStore.Save();
				}
			}
		}

		private PlayerStateDataTransaction GenerateTransaction(string description, PlayerStateDictionary from, PlayerStateDictionary to, bool createIfNoDiff)
		{
			PlayerStateDictionary difference_Additions = PlayerStateDictionary.GetDifference_Additions(from, to);
			PlayerStateDictionary difference_Removals = PlayerStateDictionary.GetDifference_Removals(from, to);
			PlayerStateDictionary difference_Edits = PlayerStateDictionary.GetDifference_Edits(from, to);
			if (difference_Additions.HasContents() || difference_Removals.HasContents() || difference_Edits.HasContents() || createIfNoDiff)
			{
				PlayerStateDataTransaction playerStateDataTransaction = new PlayerStateDataTransaction();
				playerStateDataTransaction.ConflictLocalBaseVersion = -1;
				playerStateDataTransaction.Additions = PlayerStateDictionary.ToPlayerStateDataDictionary(difference_Additions);
				playerStateDataTransaction.Removals = PlayerStateDictionary.ToPlayerStateDataDictionary(difference_Removals);
				playerStateDataTransaction.Updates = PlayerStateDictionary.ToPlayerStateDataDictionary(difference_Edits);
				playerStateDataTransaction.TransactionName = description;
				return playerStateDataTransaction;
			}
			return null;
		}

		public int GetInitialStateVersion()
		{
			return m_basePlayerStateVersion;
		}

		public void ResetPlayerState()
		{
			HLPropertyStore.Reset();
			HLPropertyStore.Save();
		}

		private void OnApplicationQuit()
		{
			using (new PlayerStateWriter("Closing Game"))
			{
			}
			TrackingEvent.Send("sd_session_end", new Dictionary<string, string>
			{
				{
					"goldRingsBalance",
					PlayerState.Instance.Rings.ToString()
				},
				{
					"redRingsBalance",
					PlayerState.Instance.RedStarRings.ToString()
				},
				{
					"pveRunCount",
					MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.NumberOfRuns_TotalProfile).ToString()
				}
			});
		}

		public void OnSeverTransactionUploadComplete(int transactionCount, int newBaseVersion)
		{
			for (int i = 0; i < transactionCount; i++)
			{
				m_baseDictionary.ApplyTransaction(m_transactions[0]);
				m_transactions.RemoveAt(0);
			}
			m_basePlayerStateVersion = newBaseVersion;
			HLPropertyStore.Save();
		}

		public void OnConflict(PlayerStateDictionary conflictDictionary, int conflictingVersion)
		{
			m_conflictingDictionary = conflictDictionary;
			m_conflictingVersion = conflictingVersion;
		}

		public void OnDownloadedNewState(PlayerStateDictionary newPlayerState, int version)
		{
			m_basePlayerStateVersion = version;
			m_baseDictionary = newPlayerState;
			m_currentDictionary = m_baseDictionary.Clone() as PlayerStateDictionary;
			m_transactions.Clear();
			PlayerState.Submit(m_currentDictionary);
			HLPropertyStore.Save();
		}

		public void ResolveConflictAcceptLocalVersion()
		{
			string description = string.Format("conflict: reverting from version {0} to {1}", m_basePlayerStateVersion, m_conflictingVersion);
			PlayerStateDataTransaction playerStateDataTransaction = GenerateTransaction(description, m_conflictingDictionary, m_baseDictionary, false);
			if (playerStateDataTransaction != null)
			{
				playerStateDataTransaction.ConflictLocalBaseVersion = m_basePlayerStateVersion;
				string text = m_conflictingDictionary.ExtractData("Rings");
				string text2 = m_baseDictionary.ExtractData("Rings");
				int num = ((text != string.Empty) ? int.Parse(text) : 0);
				int num2 = ((text2 != string.Empty) ? int.Parse(text2) : 0);
				playerStateDataTransaction.GoldRingsDelta = num2 - num;
				string text3 = m_conflictingDictionary.ExtractData("RedStarRingsFree");
				string text4 = m_baseDictionary.ExtractData("RedStarRingsFree");
				int num3 = ((text3 != string.Empty) ? int.Parse(text3) : 0);
				int num4 = ((text4 != string.Empty) ? int.Parse(text4) : 0);
				playerStateDataTransaction.RedStarRingsFreeDelta = num4 - num3;
				string text5 = m_conflictingDictionary.ExtractData("RedStarRingsPurchased");
				string text6 = m_baseDictionary.ExtractData("RedStarRingsPurchased");
				int num5 = ((text5 != string.Empty) ? int.Parse(text5) : 0);
				int num6 = ((text6 != string.Empty) ? int.Parse(text6) : 0);
				playerStateDataTransaction.RedStarRingsPurchasedDelta = num6 - num5;
				m_transactions.Insert(0, playerStateDataTransaction);
			}
			m_basePlayerStateVersion = m_conflictingVersion;
			m_baseDictionary = m_conflictingDictionary;
			m_conflictingDictionary = null;
			HLPropertyStore.Save();
		}

		public void ResolveConflictAcceptServerVersion()
		{
			OnDownloadedNewState(m_conflictingDictionary, m_conflictingVersion);
			m_conflictingDictionary = null;
			HLPropertyStore.Save();
		}

		public bool AutoResolveConflict()
		{
			if (!MonoSingleton<FTUEManager>.Instance.IsPhaseComplete(FTUEManager.Phase.FTUE_Run_With_Second_Character))
			{
				ResolveConflictAcceptServerVersion();
				return true;
			}
			return false;
		}

		private void Event_OnPropertyStoreSave(HLPropertyList propertyList)
		{
			HLNetObjectMap hLNetObjectMap = new HLNetObjectMap();
			PlayerStateDictionary.ToPlayerStateDataDictionary(m_baseDictionary).serialize(hLNetObjectMap);
			propertyList.AddProperty("PSM_BasePlayerState", HLNetJSONSerializer.Encode(hLNetObjectMap));
			propertyList.AddProperty("PSM_BaseVersion", m_basePlayerStateVersion);
			propertyList.AddProperty("PSM_TransactionCount", m_transactions.Count);
			for (int i = 0; i < m_transactions.Count; i++)
			{
				PlayerStateDataTransaction playerStateDataTransaction = m_transactions[i];
				HLNetObjectMap hLNetObjectMap2 = new HLNetObjectMap();
				playerStateDataTransaction.serialize(hLNetObjectMap2);
				string property = HLNetJSONSerializer.Encode(hLNetObjectMap2);
				string propertyName = string.Format("PSM_TransactionCount_{0}", i.ToString());
				propertyList.AddProperty(propertyName, property);
			}
		}

		private void Event_OnPropertyStoreLoad(HLPropertyList propertyList)
		{
			if (propertyList.PropertyValid("PSM_BasePlayerState"))
			{
				string json = propertyList.AsString("PSM_BasePlayerState");
				HLNetObjectMap objectMap = HLNetJSONSerializer.Decode<HLNetObjectMap>(json);
				PlayerStateDataPairArray playerStateDataPairArray = new PlayerStateDataPairArray();
				if (!playerStateDataPairArray.deserialize(objectMap))
				{
					m_baseDictionary = new PlayerStateDictionary();
					m_currentDictionary = m_baseDictionary.Clone() as PlayerStateDictionary;
					m_basePlayerStateVersion = 0;
					m_transactions.Clear();
					PlayerState.Submit(m_baseDictionary);
					return;
				}
				m_baseDictionary = PlayerStateDictionary.FromPlayerStateDataDictionary(playerStateDataPairArray);
			}
			else
			{
				m_baseDictionary = new PlayerStateDictionary();
			}
			if (propertyList.PropertyValid("PSM_BaseVersion"))
			{
				m_basePlayerStateVersion = propertyList.AsInt("PSM_BaseVersion");
			}
			else
			{
				m_basePlayerStateVersion = 0;
			}
			m_transactions.Clear();
			int num = propertyList.AsInt("PSM_TransactionCount");
			for (int i = 0; i < num; i++)
			{
				string propertyName = string.Format("PSM_TransactionCount_{0}", i.ToString());
				string json2 = propertyList.AsString(propertyName);
				HLNetObjectMap objectMap2 = HLNetJSONSerializer.Decode<HLNetObjectMap>(json2);
				PlayerStateDataTransaction item = PlayerStateDataTransaction.fromObject(objectMap2);
				m_transactions.Add(item);
			}
			m_currentDictionary = m_baseDictionary.Clone() as PlayerStateDictionary;
			for (int j = 0; j < m_transactions.Count; j++)
			{
				m_currentDictionary.ApplyTransaction(m_transactions[j]);
			}
			if (!PlayerState.Submit(m_currentDictionary))
			{
				DebugClearEntirePlayerState();
			}
		}

		public void DebugClearEntirePlayerState()
		{
			StartCoroutine(ScheduleReset());
		}

		private IEnumerator ScheduleReset()
		{
			while (!HLPropertyStore.CanSave)
			{
				yield return null;
			}
			HLPropertyStore.DebugWipeSaveFile();
			HLPropertyStore.Reset();
			Vendor.RewardContext context = new Vendor.RewardContext("GoldRing");
			using (PlayerStateWriter writer = new PlayerStateWriter("Debug reset"))
			{
				MonoSingleton<Vendor>.Instance.RewardContent(context, writer, null, "DebugReset");
			}
			MonoSingleton<ServerDispatch>.Instance.DebugAutoSelectDeviceInConflict();
			TracksManager.Instance.ResetTrack();
			MenuSystem.Instance.MoveToPage(MenuPageIdentifier.splash);
			MonoSingleton<DashLegalPlugin>.Instance.DeleteSaveData();
		}

		public void Update()
		{
			HLPropertyStore.ResetState();
		}
	}
}
