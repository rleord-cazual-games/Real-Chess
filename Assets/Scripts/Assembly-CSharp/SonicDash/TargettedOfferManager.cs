using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonicDash
{
	[RequireComponent(typeof(ABTesting))]
	public class TargettedOfferManager : MonoSingleton<TargettedOfferManager>
	{
		[Serializable]
		public class Offer
		{
			[Tooltip("The Product Id of the vendor store item.  Use the word BLANK for a blank offer - don't let this be empty.")]
			public string ProductId = string.Empty;

			[Tooltip("Whether this is a blank offer.  If so, set the ProductId to the word BLANK or it will not work.")]
			public bool isBlank;

			[Tooltip("Set the percentage discount this offer will be shown as.  A value of zero will not show the bonus text.")]
			public int Discount;

			[Tooltip("The number of impressions of this offer to show.")]
			public int ImpressionsToShow = 3;

			public string AsString()
			{
				return "ProductId: " + ProductId + ", isBlank: " + isBlank + ", discount: " + Discount + ", ImpressionsToShow: " + ImpressionsToShow;
			}
		}

		[SerializeField]
		[Tooltip("Collection of available offers - this data should be uploaded to the relevent cohort dev server.")]
		private Offer[] m_availableOffers = new Offer[16];

		[SerializeField]
		[Tooltip("Allow the server (via AB data) to force reset the impression history stored in the save data.")]
		private int m_impressionHistoryID;

		[SerializeField]
		[Tooltip("Allow the server (via AB data) to force reset the purchase history stored in the save data.")]
		private int m_purchaseHistoryID;

		public Offer CurrentOffer { get; private set; }

		protected override void Awake()
		{
			base.Awake();
			CurrentOffer = null;
		}

		private Offer FindAvailableOffer(string ProductId)
		{
			if (m_availableOffers != null)
			{
				for (int i = 0; i < m_availableOffers.Length; i++)
				{
					if (!string.IsNullOrEmpty(m_availableOffers[i].ProductId) && ProductId == m_availableOffers[i].ProductId)
					{
						return m_availableOffers[i];
					}
				}
			}
			return null;
		}

		private bool CanShowOffer(string productID, int maxImpressions)
		{
			int num = 0;
			if (PlayerState.Instance.TargettedOfferPurchaseHistory.ContainsKey(productID))
			{
				num = PlayerState.Instance.TargettedOfferPurchaseHistory[productID];
			}
			if (num > 0)
			{
				return false;
			}
			int num2 = 0;
			if (PlayerState.Instance.TargettedOfferImpressionHistory.ContainsKey(productID))
			{
				num2 = PlayerState.Instance.TargettedOfferImpressionHistory[productID];
			}
			if (num2 >= maxImpressions)
			{
				return false;
			}
			return true;
		}

		private Offer SelectNewOffer()
		{
			if (m_availableOffers != null)
			{
				List<int> list = new List<int>();
				for (int i = 0; i < m_availableOffers.Length; i++)
				{
					if (!string.IsNullOrEmpty(m_availableOffers[i].ProductId) && CanShowOffer(m_availableOffers[i].ProductId, m_availableOffers[i].ImpressionsToShow))
					{
						list.Add(i);
					}
				}
				if (list.Count > 0)
				{
					return m_availableOffers[list[UnityEngine.Random.Range(0, list.Count)]];
				}
			}
			return null;
		}

		public Offer DetermineCurrentOffer()
		{
			HandleHistoryReset();
			if (CurrentOffer == null)
			{
				CurrentOffer = FindAvailableOffer(PlayerState.Instance.CurrentTargettedOffer);
			}
			if (CurrentOffer != null && !CanShowOffer(CurrentOffer.ProductId, CurrentOffer.ImpressionsToShow))
			{
				CurrentOffer = null;
			}
			if (CurrentOffer == null)
			{
				CurrentOffer = SelectNewOffer();
			}
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("Targeted Offer Save Impressions"))
			{
				playerStateWriter.PlayerState.SetCurrentTargettedOffer((CurrentOffer != null) ? CurrentOffer.ProductId : null);
				if (CurrentOffer != null)
				{
					playerStateWriter.PlayerState.IncreaseTargettedOfferImpressionHistory(CurrentOffer.ProductId);
				}
			}
			return CurrentOffer;
		}

		private void HandleHistoryReset()
		{
			if (m_impressionHistoryID == PlayerState.Instance.TargettedOfferImpressionID && m_purchaseHistoryID == PlayerState.Instance.TargettedOfferPurchaseID)
			{
				return;
			}
			using (NonCriticalPlayerStateWriter nonCriticalPlayerStateWriter = new NonCriticalPlayerStateWriter())
			{
				nonCriticalPlayerStateWriter.PlayerState.SetCurrentTargettedOffer(null);
				if (m_impressionHistoryID != PlayerState.Instance.TargettedOfferImpressionID)
				{
					nonCriticalPlayerStateWriter.PlayerState.SetTargettedOfferImpressionID(m_impressionHistoryID);
					nonCriticalPlayerStateWriter.PlayerState.ResetTargettedOfferImpressionHistory();
				}
				if (m_purchaseHistoryID != PlayerState.Instance.TargettedOfferPurchaseID)
				{
					nonCriticalPlayerStateWriter.PlayerState.SetTargettedOfferPurchaseID(m_purchaseHistoryID);
					nonCriticalPlayerStateWriter.PlayerState.ResetTargettedOfferPurchaseHistory();
				}
			}
		}
	}
}
