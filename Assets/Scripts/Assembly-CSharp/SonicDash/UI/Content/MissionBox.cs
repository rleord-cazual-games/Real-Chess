using System;
using System.Collections;
using Hardlight.Localisation;
using SonicDash.Analytics;
using SonicDash.Constants;
using SonicDash.Inventory;
using SonicDash.Missions;
using SonicDash.Sprites;
using SonicDash.Utils;
using SonicDash.Vip;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI.Content
{
	public class MissionBox : MonoBehaviour
	{
		[SerializeField]
		private string m_flipAnimationName = "mission_prize_swap";

		[SerializeField]
		private string m_awardAnimationName = "mission_prize_complete";

		[SerializeField]
		private string m_resetAnimationName = "mission_reset_box";

		[SerializeField]
		private float m_preFlipAnimationDelay = 2f;

		[SerializeField]
		private UnityEvent m_onCompletedMission;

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

		private int m_numPrizes;

		private Mission m_missionToSkip;

		private float m_progress;

		private float m_myTime;

		private float m_myDeltaTime;

		private bool m_bWasSkipped;

		[SerializeField]
		private int m_costIndex;

		[SerializeField]
		private PropertyReference m_progressBar;

		[SerializeField]
		private PropertyReference m_progressPercent;

		[SerializeField]
		private float m_progressSpeed = 1f;

		[SerializeField]
		private PropertyReference m_completed;

		[SerializeField]
		private bool m_IsChainA = true;

		[SerializeField]
		private bool m_refreshInUpdate;

		[SerializeField]
		public bool m_ignore;

		[SerializeField]
		public bool m_ReferenceNextMission;

		private Mission m_mission;

		private InboxManager.InboxItem m_inboxPrizeItem;

		private CachedStringFormatInt m_progressPercentFormatted = new CachedStringFormatInt("{0}%");

		public bool Finished { get; set; }

		public bool Started { get; set; }

		public Mission GetMission
		{
			get
			{
				return m_mission;
			}
		}

		public string MergedString { get; set; }

		public int CostIndex
		{
			get
			{
				return m_costIndex;
			}
			set
			{
				m_costIndex = value;
			}
		}

		public string ProductID
		{
			get
			{
				Mission missionFromManager = GetMissionFromManager();
				if (missionFromManager != null)
				{
					return missionFromManager.SkipProductID;
				}
				return "SkipMission1";
			}
			set
			{
			}
		}

		public bool Ignore
		{
			get
			{
				return m_ignore;
			}
			set
			{
				m_ignore = value;
			}
		}

		public bool IsCompleted()
		{
			return m_mission.IsComplete();
		}

		public void ClaimInboxPrize()
		{
			if (!IsCompleted())
			{
				return;
			}
			m_inboxPrizeItem = m_mission.InboxItemRewarded;
			MergedString = string.Format("{0} - {1}", m_inboxPrizeItem.GetTitleString(), m_inboxPrizeItem.GetDescriptionString());
			bool isVip = MonoSingleton<VipManager>.Instance.IsVip;
			m_onClaimed.Invoke();
			MonoSingleton<InboxManager>.Instance.ClaimPrize(m_inboxPrizeItem);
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
			VendorProduct product2 = MonoSingleton<Vendor>.Instance.GetProduct(m_inboxPrizeItem.ProductId);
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

		private float GetPrizeRevealTime()
		{
			return m_showPrizeStartDelay + (float)(MonoSingleton<PrizeManager>.Instance.PrizeLog.Count - 2) * m_showPrizeDelay;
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

		private Mission GetMissionFromManager()
		{
			if (!m_ReferenceNextMission)
			{
				return MonoSingleton<MissionManager>.Instance.GetCurrentMission(m_IsChainA);
			}
			return MonoSingleton<MissionManager>.Instance.GetNextMission(m_IsChainA);
		}

		public void AwardAnimationComplete()
		{
			if (m_bWasSkipped)
			{
				m_bWasSkipped = false;
				if (!string.IsNullOrEmpty(m_flipAnimationName))
				{
					GetComponent<Animator>().Play(m_flipAnimationName, -1, 0f);
				}
			}
			else
			{
				int missionEnded = (m_IsChainA ? 1 : 2);
				MonoSingleton<MissionManager>.Instance.ProcessEndRun(missionEnded);
				Finished = true;
			}
		}

		public void SwapAnimationReady()
		{
			int missionEnded = (m_IsChainA ? 1 : 2);
			MonoSingleton<MissionManager>.Instance.ProcessEndRun(missionEnded);
			UpdateSkipButton();
			UpdateMissionText(true);
			Refresh(true);
		}

		public void SwapAnimationComplete()
		{
			UpdateMissionText(false);
			Finished = true;
		}

		private IEnumerator DoCompleteMission()
		{
			yield return new WaitForSeconds(m_preFlipAnimationDelay);
			m_onCompletedMission.Invoke();
			UpdateSkipButton();
		}

		public void ScreenActive()
		{
			Finished = false;
			Started = true;
			ResetAnimation();
			m_mission = GetMissionFromManager();
			if (m_mission != null)
			{
				if (m_mission.IsComplete())
				{
					StartCoroutine(DoCompleteMission());
					return;
				}
				int missionEnded = (m_IsChainA ? 1 : 2);
				MonoSingleton<MissionManager>.Instance.ProcessEndRun(missionEnded);
				Finished = true;
			}
		}

		private void OnEnable()
		{
			m_bWasSkipped = false;
			m_myTime = Time.realtimeSinceStartup;
			m_mission = GetMissionFromManager();
			if (m_mission != null)
			{
				m_mission.GetProgressFromPlayerState();
			}
			UpdateSkipButton();
			UpdateMissionText(false);
			ResetAnimation();
		}

		private void OnDisable()
		{
			m_mission = GetMissionFromManager();
			if (m_mission != null && m_mission.IsComplete() && m_mission.IsSkipped() && !m_ReferenceNextMission)
			{
				int missionEnded = (m_IsChainA ? 1 : 2);
				MonoSingleton<MissionManager>.Instance.ProcessEndRun(missionEnded);
			}
		}

		private void ResetAnimation()
		{
			if (!string.IsNullOrEmpty(m_resetAnimationName))
			{
				Animator component = GetComponent<Animator>();
				if ((bool)component)
				{
					component.Play(m_resetAnimationName, -1, 0f);
				}
			}
		}

		private void UpdateSkipButton()
		{
			Transform transform = base.transform.Find("Button_Skip");
			if (!(transform != null))
			{
				return;
			}
			m_mission = GetMissionFromManager();
			if (m_mission != null)
			{
				UpdateSkipCostIndex();
				bool active = !MonoSingleton<MissionManager>.Instance.IsFTUEActive() && !m_mission.IsComplete();
				if (MonoSingleton<PauseSystem>.Instance.IsPaused)
				{
					active = false;
				}
				transform.gameObject.SetActive(active);
			}
		}

		private void UpdateSkipCostIndex()
		{
			m_mission = GetMissionFromManager();
			if (m_mission != null)
			{
				VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(m_mission.m_skipProductID);
				float num = m_mission.CalculateProgressFactor();
				if ((bool)product && num < 1f)
				{
					int costIndexCount = product.GetCostIndexCount();
					CostIndex = Mathf.FloorToInt((float)costIndexCount * num);
				}
			}
		}

		private void UpdateMissionText(bool bIgnoreNextMission)
		{
			MissionText[] componentsInChildrenNonRecursive = Utilities.GetComponentsInChildrenNonRecursive<MissionText>(base.gameObject, true);
			for (int i = 0; i < componentsInChildrenNonRecursive.Length; i++)
			{
				if (!bIgnoreNextMission || !bIgnoreNextMission || !componentsInChildrenNonRecursive[i].m_NextMission)
				{
					componentsInChildrenNonRecursive[i].Setup();
				}
			}
			ProductPriceHelper[] componentsInChildrenNonRecursive2 = Utilities.GetComponentsInChildrenNonRecursive<ProductPriceHelper>(base.gameObject, true);
			for (int j = 0; j < componentsInChildrenNonRecursive2.Length; j++)
			{
				componentsInChildrenNonRecursive2[j].RefreshFields();
			}
		}

		private void Update()
		{
			m_myDeltaTime = (Time.realtimeSinceStartup - m_myTime) * 0.01f;
			if (m_refreshInUpdate)
			{
				Refresh();
			}
		}

		public void Refresh(bool bForce = false)
		{
			m_mission = GetMissionFromManager();
			if (m_mission != null)
			{
				base.gameObject.SetActive(true);
				float num = ((!m_ReferenceNextMission) ? m_mission.CalculateProgressFactor() : 0f);
				if (!bForce)
				{
					float num2 = m_progressSpeed * m_myDeltaTime;
					if (m_progress < num)
					{
						m_progress += num2;
						if (m_progress > num)
						{
							m_progress = num;
						}
					}
					else
					{
						m_progress = num;
					}
				}
				else
				{
					m_progress = num;
				}
				if (m_progressBar != null)
				{
					m_progressBar.Set(m_progress);
				}
				if (m_progressPercent != null)
				{
					int val;
					if (m_progress < 100f)
					{
						val = (int)((double)m_progress * 100.0 + 0.5);
						val = Math.Min(val, 99);
					}
					else
					{
						val = 100;
					}
					m_progressPercent.Set(m_progressPercentFormatted.GetString(val));
				}
				if (m_completed != null)
				{
					m_completed.Set(m_progress >= 1f);
				}
			}
			else
			{
				base.gameObject.SetActive(false);
			}
		}

		private bool CompleteMissionSkip(bool success, PlayerStateWriter writer, Vendor.VendorContext context)
		{
			if (success)
			{
				Transform transform = base.transform.Find("Button_Skip");
				if (transform != null)
				{
					transform.gameObject.SetActive(false);
				}
				if (m_missionToSkip != null)
				{
					Vendor.PurchaseContext purchaseContext = context as Vendor.PurchaseContext;
					if (purchaseContext != null)
					{
						m_missionToSkip.SkipCostIndex = purchaseContext.PurchaseIndex;
					}
					m_missionToSkip.SetComplete(true);
					MonoSingleton<MissionManager>.Instance.Skipped(m_missionToSkip);
					MonoSingleton<MissionManager>.Instance.StoreCompletedMissionProgress(writer);
					Refresh(true);
					m_bWasSkipped = true;
					ResetAnimation();
					if (!string.IsNullOrEmpty(m_awardAnimationName))
					{
						GetComponent<Animator>().Play(m_awardAnimationName, -1, 0f);
					}
					m_missionToSkip = null;
				}
			}
			return true;
		}

		private void SkipMission(Mission mission)
		{
			if (mission != null)
			{
				m_missionToSkip = mission;
				MonoSingleton<Telemetry>.Instance.SkippingMission = mission;
				MonoSingleton<Vendor>.Instance.AttemptPurchase(mission.SkipProductID, CostIndex, true, CompleteMissionSkip);
			}
		}

		public void OnSkipMission()
		{
			SkipMission(MonoSingleton<MissionManager>.Instance.GetCurrentMission(m_IsChainA));
		}
	}
}
