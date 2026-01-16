using System.Collections;
using Hardlight.Localisation;
using SonicDash.Analytics;
using SonicDash.Constants;
using SonicDash.Inventory;
using SonicDash.Sprites;
using SonicDash.Vip;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI.Content
{
	public class InboxBanner : MonoBehaviour
	{
		[SerializeField]
		private UnityEngine.Sprite m_defaultPrizeImage;

		[SerializeField]
		private UnityEvent m_onReset;

		[SerializeField]
		private UnityEvent m_onClaimed;

		[SerializeField]
		private UnityEvent m_onShowPrize1;

		[SerializeField]
		private UnityEvent m_onShowPrize2;

		[SerializeField]
		private UnityEvent m_onShowPrize3;

		[SerializeField]
		private UnityEvent m_onShowPrize4;

		[SerializeField]
		private UnityEvent m_onShowPrize5;

		[SerializeField]
		private float m_showPrizeStartDelay = 1f;

		[SerializeField]
		private float m_showPrizeDelay = 0.5f;

		[SerializeField]
		private float m_showPrizePopupDelay = 0.5f;

		[SerializeField]
		private InboxPrizeIcon[] m_prizeIcons;

		[SerializeField]
		private InboxManager.InboxItem m_myItem;

		private bool m_setup;

		[SerializeField]
		private bool m_IAP;

		private int m_numPrizes;

		public string TitleString
		{
			get
			{
				if (m_setup)
				{
					return m_myItem.GetTitleString();
				}
				return "Title String";
			}
			set
			{
			}
		}

		public string DescriptionString
		{
			get
			{
				if (m_setup)
				{
					return m_myItem.GetDescriptionString();
				}
				return "Description String";
			}
			set
			{
			}
		}

		public string MergedString
		{
			get
			{
				if (m_setup)
				{
					return m_myItem.GetTitleString() + " - " + m_myItem.GetDescriptionString();
				}
				return "Merged String";
			}
			set
			{
			}
		}

		public bool HasPrize
		{
			get
			{
				if (m_setup)
				{
					return !string.IsNullOrEmpty(m_myItem.ProductId);
				}
				return true;
			}
			set
			{
			}
		}

		public UnityEngine.Sprite PrizeImage
		{
			get
			{
				if (m_setup && MonoSingleton<PrizeManager>.Instance != null)
				{
					UnityEngine.Sprite sprite = MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeImage(m_myItem.ProductId);
					if (sprite != null)
					{
						return sprite;
					}
					if (MonoSingleton<Vendor>.Instance == null || MonoSingleton<Vendor>.Instance.GetProduct(m_myItem.ProductId) == null)
					{
						return m_defaultPrizeImage;
					}
					sprite = MonoSingleton<Vendor>.Instance.GetProduct(m_myItem.ProductId).StoreImage;
					if (sprite != null)
					{
						return sprite;
					}
				}
				return m_defaultPrizeImage;
			}
			set
			{
			}
		}

		public string PrizeString
		{
			get
			{
				if (m_setup && MonoSingleton<PrizeManager>.Instance != null)
				{
					string text = MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeText(m_myItem.ProductId);
					if (!text.Equals(HLLanguage.Strings.GetString(LanguageStringIdentifier.None)))
					{
						return text;
					}
					if (MonoSingleton<Vendor>.Instance == null || MonoSingleton<Vendor>.Instance.GetProduct(m_myItem.ProductId) == null)
					{
						return HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_BRONZE_PRIZE);
					}
					text = HLLanguage.Strings.GetString(MonoSingleton<Vendor>.Instance.GetProduct(m_myItem.ProductId).StoreDescription);
					if (!text.Equals(HLLanguage.Strings.GetString(LanguageStringIdentifier.None)))
					{
						return text;
					}
				}
				return HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_BRONZE_PRIZE);
			}
			set
			{
			}
		}

		public bool HasPrizeImage
		{
			get
			{
				return PrizeImage != null;
			}
			set
			{
			}
		}

		public void Setup(InboxManager.InboxItem theItem)
		{
			m_onReset.Invoke();
			m_myItem = theItem;
			base.gameObject.SetActive(true);
			m_setup = true;
			MergedString = string.Format("{0} - {1}", m_myItem.GetTitleString(), m_myItem.GetDescriptionString());
			if (MonoSingleton<Vendor>.Instance != null && MonoSingleton<Vendor>.Instance.GetProduct(m_myItem.ProductId) != null)
			{
				VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(m_myItem.ProductId);
				if (!string.IsNullOrEmpty(HLLanguage.Strings.GetString(product.StoreDescription)))
				{
					m_IAP = true;
				}
			}
		}

		public void ClaimPrize()
		{
			bool isVip = MonoSingleton<VipManager>.Instance.IsVip;
			m_onClaimed.Invoke();
			MonoSingleton<InboxManager>.Instance.ClaimPrize(m_myItem);
			if (m_IAP)
			{
				ClaimIAP(isVip);
				return;
			}
			int num = 0;
			for (int i = 0; i < MonoSingleton<PrizeManager>.Instance.PrizeLog.Count; i++)
			{
				string productId = MonoSingleton<PrizeManager>.Instance.PrizeLog[i].ProductId;
				VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(productId);
				if (product.Category == VendorProduct.ProductCategory.PrizeBox)
				{
					continue;
				}
				m_prizeIcons[num].PrizeType = product.Category;
				int quantity = MonoSingleton<PrizeManager>.Instance.PrizeLog[i].Quantity;
				switch (product.Category)
				{
				case VendorProduct.ProductCategory.XP:
					m_prizeIcons[num].PrizeText = quantity.ToString();
					HLEventDispatch.GenerateEvent("OnPauseXP", true);
					break;
				case VendorProduct.ProductCategory.Character:
				{
					CharacterDefines.Type type = (CharacterDefines.Type)MonoSingleton<PrizeManager>.Instance.PrizeLog[i].Context.Metadata;
					m_prizeIcons[num].PrizeText = HLLanguage.Strings.GetString(CharacterDefines.GetLocalisedName(type));
					m_prizeIcons[num].CustomSprite = CharacterDefines.GetIcon(type);
					StartCoroutine(ShowCharacterDialog(m_showPrizePopupDelay + GetPrizeRevealTime(), type));
					break;
				}
				case VendorProduct.ProductCategory.Sprite:
				{
					SpriteInstance spriteInstance = (SpriteInstance)MonoSingleton<PrizeManager>.Instance.PrizeLog[i].Context.Metadata;
					m_prizeIcons[num].PrizeText = HLLanguage.Strings.GetString(spriteInstance.Parent.NameStringIdentifier);
					m_prizeIcons[num].CustomSprite = spriteInstance.DisplayImage;
					StartCoroutine(ShowSpriteDialog(m_showPrizePopupDelay + GetPrizeRevealTime(), spriteInstance));
					break;
				}
				case VendorProduct.ProductCategory.VIP:
					if (quantity == 1)
					{
						m_prizeIcons[num].PrizeText = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_VIP_DURATION_1H), quantity);
					}
					else
					{
						m_prizeIcons[num].PrizeText = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_VIP_DURATION), quantity);
					}
					StartCoroutine(ShowVipDialog(m_showPrizePopupDelay + GetPrizeRevealTime(), MonoSingleton<PrizeManager>.Instance.PrizeLog[i].Quantity, isVip));
					break;
				default:
					m_prizeIcons[num].PrizeText = quantity.ToString();
					break;
				}
				m_prizeIcons[num].Refresh();
				num++;
			}
			VendorProduct product2 = MonoSingleton<Vendor>.Instance.GetProduct(m_myItem.ProductId);
			if (product2 != null && product2.Category == VendorProduct.ProductCategory.PrizeBox)
			{
				Telemetry.A11_MysteryBoxOpened();
			}
			m_numPrizes = num;
			if (m_numPrizes != 0)
			{
				StartCoroutine(ShowPrizes());
			}
		}

		private void ClaimIAP(bool wasVip)
		{
			VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(m_myItem.ProductId);
			if (product.Category == VendorProduct.ProductCategory.InGameProduct)
			{
				switch (product.StoreDescription)
				{
				case LanguageStringIdentifier.STORE_RSR_BUNDLE_4:
				case LanguageStringIdentifier.STORE_RSR_BUNDLE_1:
				case LanguageStringIdentifier.STORE_RSR_BUNDLE_5:
				case LanguageStringIdentifier.STORE_RSR_BUNDLE_3:
				case LanguageStringIdentifier.STORE_RSR_BUNDLE_2:
				case LanguageStringIdentifier.STORE_RSR_BUNDLE_6:
					m_prizeIcons[0].PrizeType = VendorProduct.ProductCategory.RedRing;
					m_prizeIcons[0].PrizeText = product.GetQuantityOfItem("RedStarRings").ToString();
					break;
				case LanguageStringIdentifier.STORE_GOLD_BUNDLE_6:
				case LanguageStringIdentifier.STORE_GOLD_BUNDLE_2:
				case LanguageStringIdentifier.STORE_GOLD_BUNDLE_3:
				case LanguageStringIdentifier.STORE_GOLD_BUNDLE_5:
				case LanguageStringIdentifier.STORE_GOLD_BUNDLE_1:
				case LanguageStringIdentifier.STORE_GOLD_BUNDLE_4:
					m_prizeIcons[0].PrizeType = VendorProduct.ProductCategory.GoldRing;
					m_prizeIcons[0].PrizeText = product.GetQuantityOfItem("GoldRings").ToString();
					break;
				case LanguageStringIdentifier.STORE_VIP_PACK:
					m_prizeIcons[0].PrizeType = VendorProduct.ProductCategory.VIP;
					m_prizeIcons[0].PrizeText = product.GetQuantityOfItem("VIPMode").ToString();
					StartCoroutine(ShowVipDialog(m_showPrizePopupDelay + GetPrizeRevealTime(), product.GetQuantityOfItem("VIPMode"), wasVip));
					break;
				default:
					m_prizeIcons[0].PrizeType = product.Category;
					m_prizeIcons[0].PrizeText = HLLanguage.Strings.GetString(product.StoreDescription);
					break;
				}
			}
			else
			{
				m_prizeIcons[0].PrizeType = product.Category;
				m_prizeIcons[0].PrizeText = HLLanguage.Strings.GetString(product.StoreDescription);
			}
			m_prizeIcons[0].Refresh();
			m_numPrizes = 1;
			StartCoroutine(ShowPrizes());
		}

		private float GetPrizeRevealTime()
		{
			return m_showPrizeStartDelay + (float)(MonoSingleton<PrizeManager>.Instance.PrizeLog.Count - 2) * m_showPrizeDelay;
		}

		public void ShowMessage()
		{
			if (m_myItem.MenuPage != 0)
			{
				MenuSystem.Instance.MoveToPage((MenuPageIdentifier)m_myItem.MenuPage);
			}
			else if (m_myItem.MessageType == 2)
			{
				DialogSystem.Instance.ShowPage(DialogPageIdentifier.league_ranking, null, delegate(DialogPage page)
				{
					((LeagueRankingDialog)page).Setup(m_myItem);
				});
			}
			else
			{
				DialogSystem.Instance.ShowPage(DialogPageIdentifier.inbox_message, null, delegate(DialogPage page)
				{
					InboxMessageBox component = page.GetComponent<InboxMessageBox>();
					component.MessageTitle = m_myItem.GetTitleString();
					component.MessageBody = m_myItem.GetDescriptionString();
				});
			}
			MonoSingleton<InboxManager>.Instance.ClaimPrize(m_myItem);
		}

		private IEnumerator ShowPrizes()
		{
			yield return new WaitForSeconds(m_showPrizeStartDelay);
			m_onShowPrize1.Invoke();
			if (m_numPrizes == 1)
			{
				yield break;
			}
			yield return new WaitForSeconds(m_showPrizeDelay);
			m_onShowPrize2.Invoke();
			if (m_numPrizes == 2)
			{
				yield break;
			}
			yield return new WaitForSeconds(m_showPrizeDelay);
			m_onShowPrize3.Invoke();
			if (m_numPrizes != 3)
			{
				yield return new WaitForSeconds(m_showPrizeDelay);
				m_onShowPrize4.Invoke();
				if (m_numPrizes != 4)
				{
					yield return new WaitForSeconds(m_showPrizeDelay);
					m_onShowPrize5.Invoke();
				}
			}
		}

		private IEnumerator ShowSpriteDialog(float delay, SpriteInstance awardedSprite)
		{
			yield return new WaitForSeconds(delay);
			while (!DialogSystem.Instance.Empty)
			{
				yield return new WaitForSeconds(0.5f);
			}
			SpriteDropDialog.SpriteWon = awardedSprite;
			SpriteDropDialog.AwardingFTUESprite = false;
			DialogSystem.Instance.EnqueuePage(DialogPageIdentifier.sprite_drop_dialog);
		}

		private IEnumerator ShowCharacterDialog(float delay, CharacterDefines.Type awardedCharacter)
		{
			yield return new WaitForSeconds(delay);
			while (!DialogSystem.Instance.Empty)
			{
				yield return new WaitForSeconds(0.5f);
			}
			DialogConfirmedPurchase.DisplayProperties displayProperties = new DialogConfirmedPurchase.DisplayProperties
			{
				m_characterSpriteLabelID = CharacterDefines.GetLocalisedName(awardedCharacter),
				m_character = awardedCharacter
			};
			DialogConfirmedPurchaseHelper.GetCharacterAbilityStrings(awardedCharacter, ref displayProperties);
			DialogConfirmedPurchaseHelper.OpenDialogConfirmedPurchase(displayProperties);
		}

		private IEnumerator ShowVipDialog(float delay, int hours, bool extension)
		{
			yield return new WaitForSeconds(delay);
			while (!DialogSystem.Instance.Empty)
			{
				yield return new WaitForSeconds(0.5f);
			}
			DialogSystem.Instance.EnqueuePage(DialogPageIdentifier.won_VIP, null, delegate(DialogPage page)
			{
				WonVipDialog component = page.GetComponent<WonVipDialog>();
				component.VipHours = hours;
				component.VipExtension = extension;
			});
		}
	}
}
