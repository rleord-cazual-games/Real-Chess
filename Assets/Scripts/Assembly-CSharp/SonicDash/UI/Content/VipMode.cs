using Hardlight.Localisation;
using SonicDash.Analytics;
using SonicDash.Vip;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI.Content
{
	public class VipMode : MonoBehaviour
	{
		[SerializeField]
		private GameObject m_advertTriggers;

		[SerializeField]
		private GameObject m_boughtTriggers;

		[SerializeField]
		private ProductPriceHelper m_priceHelper;

		[SerializeField]
		private int m_vipModePriceRedStarRings = 500;

		[SerializeField]
		private UnityEvent m_onPurchaseComplete;

		private string m_vipBenefits = "Boom Boost Duration";

		private string m_vipBenefit1 = "Boom Boost Additional Tickets";

		private string m_vipBenefit2 = "Not Used";

		private string m_priceMoney = "$X.XX";

		private string m_priceRedStarRings = "9999";

		public string VipBenefits
		{
			get
			{
				return m_vipBenefits;
			}
			private set
			{
			}
		}

		public string VipBenefit1
		{
			get
			{
				return m_vipBenefit1;
			}
			private set
			{
			}
		}

		public string VipBenefit2
		{
			get
			{
				return m_vipBenefit2;
			}
			private set
			{
			}
		}

		public string PriceMoney
		{
			get
			{
				return m_priceMoney;
			}
			private set
			{
			}
		}

		public string PriceRedStarRings
		{
			get
			{
				return m_priceRedStarRings;
			}
			private set
			{
			}
		}

		public string PurchaseProductName
		{
			get
			{
				if (PlayerState.Instance != null && PlayerState.Instance.VipPurchases == 0)
				{
					return "VIPModePaidFirstTime";
				}
				return "VIPModePaid";
			}
			private set
			{
			}
		}

		public void SetScreenState()
		{
			if (MonoSingleton<VipManager>.Instance != null)
			{
				if (MonoSingleton<VipManager>.Instance.IsVip)
				{
					if (m_advertTriggers != null)
					{
						m_advertTriggers.SetActive(false);
					}
					if (m_boughtTriggers != null)
					{
						m_boughtTriggers.SetActive(true);
					}
				}
				else
				{
					if (m_advertTriggers != null)
					{
						m_advertTriggers.SetActive(true);
					}
					if (m_boughtTriggers != null)
					{
						m_boughtTriggers.SetActive(false);
					}
				}
				m_vipBenefits = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.HINT_VIP_BENEFITS), MonoSingleton<VipManager>.Instance.SubscriptionDays);
				float num = 3600f;
				m_vipBenefit1 = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_VIP_BENEFIT_TITLE_01), MonoSingleton<SpriteDropManager>.Instance.VipRefreshTime / num);
				if (MonoSingleton<TicketManager>.Instance != null)
				{
					m_vipBenefit2 = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_VIP_BENEFIT_01), MonoSingleton<VipManager>.Instance.VipTicketCapIncreaseValue);
				}
				if (m_priceHelper != null)
				{
					m_priceHelper.RefreshFields();
				}
			}
			m_priceMoney = "$4.99";
			m_priceRedStarRings = m_vipModePriceRedStarRings.ToString();
		}

		public void PurchaseVipModeMoney()
		{
			Telemetry.A1_LogVIPBuyButtonClicked();
			MonoSingleton<Vendor>.Instance.AttemptPurchase(PurchaseProductName, 0, true, PurchaseVipModeCallback);
		}

		private bool PurchaseVipModeCallback(bool success, PlayerStateWriter writer, Vendor.VendorContext context)
		{
			if (success)
			{
				Telemetry.A1_VipModePurchased();
				if (m_onPurchaseComplete != null)
				{
					m_onPurchaseComplete.Invoke();
				}
				writer.PlayerState.IncrementVipPurchases();
				SetScreenState();
			}
			return true;
		}
	}
}
