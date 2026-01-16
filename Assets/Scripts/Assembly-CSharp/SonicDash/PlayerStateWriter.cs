using System;
using CTNetTypes;
using SonicDash.FTUE;

namespace SonicDash
{
	public class PlayerStateWriter : IDisposable
	{
		private string m_transactionDescription;

		private IAPTransactionInfo m_iapData;

		private HiScoreReport m_hiScoreData;

		private EventScoreReport m_eventScoreData;

		private MessageClaim m_messageClaim;

		private int m_intialFreeRedStarRingCount;

		private int m_initialPurchasedRedStarRingCount;

		private int m_initialGoldRingCount;

		private bool m_isMigrationWriter;

		public static bool TransationActive { get; set; }

		public PlayerState.EditablePlayerState PlayerState { get; private set; }

		public string TransactionDescription
		{
			get
			{
				return m_transactionDescription;
			}
		}

		public IAPTransactionInfo IapData
		{
			get
			{
				return m_iapData;
			}
		}

		public HiScoreReport HiScoreData
		{
			get
			{
				return m_hiScoreData;
			}
		}

		public EventScoreReport EventScoreData
		{
			get
			{
				return m_eventScoreData;
			}
		}

		public MessageClaim MessageClaim
		{
			get
			{
				return m_messageClaim;
			}
		}

		public int InitialFreeRedStarRingCount
		{
			get
			{
				return m_intialFreeRedStarRingCount;
			}
		}

		public int InitialPurchasedRedStarRingCount
		{
			get
			{
				return m_initialPurchasedRedStarRingCount;
			}
		}

		public int InitialGoldRingCount
		{
			get
			{
				return m_initialGoldRingCount;
			}
		}

		public bool IsMigrationWriter
		{
			get
			{
				return m_isMigrationWriter;
			}
		}

		public PlayerStateWriter(string transactionDescription)
		{
			TransationActive = true;
			m_transactionDescription = transactionDescription;
			PlayerState = new PlayerState.EditablePlayerState(SonicDash.PlayerState.Instance);
			m_intialFreeRedStarRingCount = PlayerState.RedStarRingsFree;
			m_initialPurchasedRedStarRingCount = PlayerState.RedStarRingsPurchased;
			m_initialGoldRingCount = PlayerState.GoldRings;
		}

		public void Dispose()
		{
			MonoSingleton<FTUEManager>.Instance.PostTelemetryEvents(this);
			MonoSingleton<PlayerStateManager>.Instance.PostTransaction(this);
			TransationActive = false;
		}

		public void AttachIAPData(IAPTransactionInfo transactionInfo)
		{
			m_iapData = transactionInfo;
		}

		public void AttachEventScoreData(EventScoreReport eventScoreData)
		{
			m_eventScoreData = eventScoreData;
		}

		public void AttachHiScoreData(HiScoreReport hiScoreData)
		{
			m_hiScoreData = hiScoreData;
		}

		public void AttachMessageClaim(MessageClaim claim)
		{
			m_messageClaim = claim;
		}

		public void MarkAsMigrationWriter()
		{
			m_isMigrationWriter = true;
		}
	}
}
