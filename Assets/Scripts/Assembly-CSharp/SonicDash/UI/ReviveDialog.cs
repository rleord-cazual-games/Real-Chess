using Hardlight;
using Hardlight.Localisation;
using SonicDash.Events;
using SonicDash.Inventory;
using SonicDash.Missions;
using SonicDash.Player;
using SonicDash.UI.Content;
using SonicDash.Vip;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class ReviveDialog : DialogPage
	{
		[SerializeField]
		private float m_missionPriorityThresholdHigh = 85f;

		[SerializeField]
		private float m_missionPriorityThresholdLow = 50f;

		[SerializeField]
		private GameObject[] m_characterPortraits;

		[SerializeField]
		private GameObject[] m_characterBackgrounds;

		[SerializeField]
		public bool m_showingAd;

		private bool m_showPrizeImage = true;

		private bool m_reviveRequested;

		public int ReviveCostIndex
		{
			get
			{
				if (MonoSingleton<PlayerStats>.Instance != null)
				{
					if (MonoSingleton<Team>.Instance != null && !MonoSingleton<Team>.Instance.VideoReviveAlwaysAppears)
					{
						return (int)(MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.PaidRevive_Run) + MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FreeVideoRevive_Run));
					}
					return (int)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.PaidRevive_Run);
				}
				return 0;
			}
			private set
			{
			}
		}

		public string ReviveCostProduct
		{
			get
			{
				return "Revive";
			}
			private set
			{
			}
		}

		public bool IsVipReviveAvailable
		{
			get
			{
				if (MonoSingleton<VipManager>.Instance != null && MonoSingleton<Team>.Instance != null)
				{
					return MonoSingleton<Team>.Instance.CanVipRevive();
				}
				return false;
			}
			private set
			{
			}
		}

		public string CurrentRSR
		{
			get
			{
				if (PlayerState.Instance != null)
				{
					return PlayerState.Instance.RedStarRings.ToString();
				}
				return "0";
			}
			private set
			{
			}
		}

		public string CurrentRings
		{
			get
			{
				if (PlayerState.Instance != null)
				{
					return PlayerState.Instance.Rings.ToString();
				}
				return "0";
			}
			private set
			{
			}
		}

		public bool NoInternetConnection
		{
			get
			{
				return ServerDispatch.GetConnectionState() == ServerDispatch.ConnectionState.NoInternet;
			}
			set
			{
			}
		}

		public bool IsWaitingForAd { get; private set; }

		public string Heading { get; private set; }

		public string Title { get; private set; }

		public string Goal { get; private set; }

		public string Score { get; private set; }

		public string ProgressPercentString { get; private set; }

		public float ProgressFactor { get; private set; }

		public Sprite PrizeImage { get; set; }

		public string PrizeName { get; set; }

		public bool ShowPrizeImage
		{
			get
			{
				return m_showPrizeImage;
			}
			private set
			{
				m_showPrizeImage = value;
			}
		}

		public override void Show(object parameters)
		{
			m_reviveRequested = false;
			base.Show(parameters);
			if (!Ads.IsPlayerPurchaseMade)
			{
				m_showingAd = true;
				Ads.DisplayBanner(false, true);
			}
			else
			{
				m_showingAd = false;
			}
		}

		public override void Hide()
		{
			base.Hide();
			if (m_showingAd)
			{
				Ads.CloseBanner(true);
			}
		}

		public void Revive(bool advert)
		{
			if (m_reviveRequested)
			{
				return;
			}
			m_reviveRequested = true;
			if (!MonoSingleton<Team>.Instance.CanRevive(advert))
			{
				return;
			}
			DialogSystem.Instance.CloseAllPages();
			if (IsVipReviveAvailable)
			{
				MonoSingleton<Team>.Instance.Revive(false, null, 0);
				return;
			}
			Vendor.PurchaseContext purchaseContext = new Vendor.PurchaseContext("Revive");
			purchaseContext.PayWithIncentivisedAd = advert;
			purchaseContext.PurchaseIndex = ReviveCostIndex;
			Ads.SetReviveAdRequested(advert);
			if (advert)
			{
				Ads.CloseBanner(true);
			}
			MonoSingleton<Vendor>.Instance.AttemptPurchase(purchaseContext, delegate(bool success, PlayerStateWriter w, Vendor.VendorContext c)
			{
				if (success)
				{
					Vendor.PurchaseContext purchaseContext2 = (Vendor.PurchaseContext)c;
					if (purchaseContext2.PayWithIncentivisedAd)
					{
						MonoSingleton<Team>.Instance.Revive(true, null, 0);
					}
					else
					{
						int cost;
						VendorProduct.ProductCost.Type type;
						MonoSingleton<Vendor>.Instance.GetProduct(c.ProductID).CalculateCost((Vendor.PurchaseContext)c, out cost, out type);
						MonoSingleton<Team>.Instance.Revive(false, type, cost);
					}
				}
				else
				{
					DialogSystem.Instance.EnqueuePage(DialogPageIdentifier.revive);
					if (MonoSingleton<PauseSystem>.Instance.IsPaused)
					{
						MonoSingleton<PauseSystem>.Instance.RequestUnpause();
					}
				}
				return true;
			});
		}

		public void DontRevive()
		{
			if (DialogSystem.Instance.CurrentState == PageStackSystem<DialogPage>.State.Open && !m_reviveRequested)
			{
				m_reviveRequested = true;
				MonoSingleton<Team>.Instance.CurrentCharacter.KillPlayer();
				if (m_showingAd)
				{
					Ads.CloseBanner(true);
				}
				if (MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FreeVideoRevive_Run) == 0)
				{
					MonoSingleton<InterstitialAdsManager>.Instance.RequestAd();
				}
			}
		}

		public void ShowVipDialog()
		{
			if (!m_reviveRequested)
			{
				DialogSystem.Instance.ShowPage(DialogPageIdentifier.vip_main);
			}
		}

		public void ReviveDialogButtonSetup()
		{
			UpdateDisplayProperties();
			UpdateBannerGradients();
			GameObject namedReference = GetNamedReference("VIPRevive");
			GameObject namedReference2 = GetNamedReference("StandardRevive");
			GameObject namedReference3 = GetNamedReference("RSRBalance");
			GameObject namedReference4 = GetNamedReference("Button_nointernet");
			GameObject namedReference5 = GetNamedReference("Button_waiting");
			GameObject namedReference6 = GetNamedReference("Button_freerevive");
			GameObject namedReference7 = GetNamedReference("Button_ringrevive");
			GameObject namedReference8 = GetNamedReference("Button_BuyVIP");
			if (IsVipReviveAvailable)
			{
				if ((bool)namedReference)
				{
					namedReference.SetActive(true);
				}
				namedReference2.SetActive(false);
				namedReference3.SetActive(false);
				return;
			}
			if ((bool)namedReference)
			{
				namedReference.SetActive(false);
			}
			namedReference2.SetActive(true);
			namedReference3.SetActive(true);
			if ((bool)namedReference8)
			{
				namedReference8.SetActive(!MonoSingleton<VipManager>.Instance.IsVip);
			}
			if (namedReference6 != null)
			{
				bool flag = false;
				if (MonoSingleton<Team>.Instance != null)
				{
					flag = MonoSingleton<Team>.Instance.CanRevive(true);
				}
				namedReference6.SetActive(flag);
				if (!flag)
				{
					if (NoInternetConnection)
					{
						namedReference4.SetActive(true);
						namedReference5.SetActive(false);
					}
					else
					{
						namedReference4.SetActive(false);
						if (MonoSingleton<Team>.Instance.CanReviveWithRV())
						{
							namedReference5.SetActive(true);
						}
						else
						{
							namedReference5.SetActive(false);
						}
					}
				}
			}
			if (namedReference7 != null)
			{
				Button component = namedReference7.GetComponent<Button>();
				if (component != null && MonoSingleton<Team>.Instance != null)
				{
					bool active = MonoSingleton<Team>.Instance.CanRevive(false);
					namedReference7.SetActive(active);
				}
			}
		}

		private void SetupPrizeImage(string reward)
		{
			if (MonoSingleton<PrizeManager>.Instance != null)
			{
				PrizeImage = MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeImage(reward);
				PrizeName = MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeText(reward);
			}
			ShowPrizeImage = reward.Length > 0;
		}

		protected override string CameraTagForCanvas()
		{
			return "Dialog Camera";
		}

		private void UpdateDisplayProperties()
		{
			Heading = "Heading Text";
			Goal = "Goal Text";
			ProgressFactor = 0.5f;
			ProgressPercentString = "50%";
			GameObject namedReference = GetNamedReference("MissionContainer");
			GameObject namedReference2 = GetNamedReference("ProgressEventContainer");
			GameObject namedReference3 = GetNamedReference("RankingEventContainer");
			namedReference.SetActive(false);
			namedReference2.SetActive(false);
			namedReference3.SetActive(false);
			if (MonoSingleton<EventsController>.Instance != null && MonoSingleton<EventsController>.Instance.HasEnrolledEvent())
			{
				SonicDash.Events.Event lastActiveEvent = MonoSingleton<EventsController>.Instance.LastActiveEvent;
				ProgressPercentString = lastActiveEvent.PercentageComplete().ToString("N0") + "%";
				ProgressFactor = lastActiveEvent.PercentageComplete() / 100f;
				Title = lastActiveEvent.Title;
				Goal = lastActiveEvent.Info;
				if (lastActiveEvent.EventClassification == EventDefinition.Classification.Daily || lastActiveEvent.EventClassification == EventDefinition.Classification.Progress || lastActiveEvent.EventClassification == EventDefinition.Classification.Global)
				{
					Heading = GetStringForProgress(lastActiveEvent.PercentageComplete());
					EventReward progressReward = lastActiveEvent.GetProgressReward(lastActiveEvent.GetNumProgressRewards() - 1);
					string theType;
					int quantity;
					progressReward.GetTopPrize(out theType, out quantity);
					SetupPrizeImage(theType);
					if (ShowPrizeImage)
					{
						namedReference2.SetActive(true);
					}
					return;
				}
				Heading = GetStringForProgress(0f);
				Score = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_REVIVE_YOUR_SCORE), lastActiveEvent.Progress);
				EventReward rankingReward = lastActiveEvent.GetRankingReward(0);
				string theType2;
				int quantity2;
				rankingReward.GetTopPrize(out theType2, out quantity2);
				SetupPrizeImage(theType2);
				int position = 0;
				int total = 0;
				lastActiveEvent.LocalPlayerRanking(out position, out total);
				int num = 0;
				if (position > 0)
				{
					long num2 = lastActiveEvent.Progress;
					long userScore = lastActiveEvent.GetUserScore(position - 1);
					if (num2 > userScore)
					{
						num = lastActiveEvent.EstimateRank(lastActiveEvent.Progress);
					}
				}
				else
				{
					num = lastActiveEvent.EstimateRank(lastActiveEvent.Progress);
				}
				GameObject namedReference4 = GetNamedReference("FriendBanner");
				if (namedReference4 != null)
				{
					RankingEventEntry component = namedReference4.GetComponent<RankingEventEntry>();
					if (component != null)
					{
						int num3 = ((num <= 0) ? position : num);
						if (num3 > 2)
						{
							component.gameObject.SetActive(true);
							int num4 = lastActiveEvent.CalcRewardIndexFromRank(num3 - 1);
							if (num4 > 0)
							{
								EventReward rankingReward2 = lastActiveEvent.GetRankingReward(num4 - 1);
								int leaderboardIndex = rankingReward2.Threshold - 1;
								component.RefreshLayout(lastActiveEvent, null, leaderboardIndex, 0);
								rankingReward2.GetTopPrize(out theType2, out quantity2);
								SetupPrizeImage(theType2);
							}
							else
							{
								component.RefreshLayout(lastActiveEvent, null, 0, 0);
							}
						}
						else
						{
							component.gameObject.SetActive(false);
						}
					}
				}
				if (ShowPrizeImage)
				{
					namedReference3.SetActive(true);
				}
			}
			else
			{
				if (!(MonoSingleton<MissionManager>.Instance != null))
				{
					return;
				}
				Mission missionToDisplay = GetMissionToDisplay();
				if (missionToDisplay == null)
				{
					Heading = HLLanguage.Strings.GetString(LanguageStringIdentifier.MESSAGE_REVIVE_MOTIVATION_3);
					SetupPrizeImage(string.Empty);
					return;
				}
				ProgressFactor = missionToDisplay.CalculateProgressFactor();
				float progressPercent = ProgressFactor * 100f;
				Goal = missionToDisplay.Description;
				ProgressPercentString = progressPercent.ToString("N0") + "%";
				Heading = GetStringForProgress(progressPercent);
				Reward component2 = missionToDisplay.GetComponent<Reward>();
				if (component2 != null)
				{
					SetupPrizeImage(component2.ProductID);
				}
				if (ShowPrizeImage)
				{
					namedReference.SetActive(true);
				}
			}
		}

		private void UpdateBannerGradients()
		{
			TeamColouriserGradient[] componentsInChildren = GetComponentsInChildren<TeamColouriserGradient>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].Colourise(MonoSingleton<Team>.Instance.CurrentCharacter.GetCharacterType());
			}
			int num = (int)(MonoSingleton<Team>.Instance.CurrentCharacter.GetCharacterType() - 1);
			for (int j = 0; j < m_characterPortraits.Length; j++)
			{
				m_characterPortraits[j].SetActive(j == num);
				m_characterBackgrounds[j].SetActive(j == num);
			}
		}

		private int GetMissionPriority(Mission m)
		{
			int num = 0;
			float num2 = m.CalculateProgressFactor() * 100f;
			if (num2 >= m_missionPriorityThresholdHigh)
			{
				num += 2;
			}
			if (num2 >= m_missionPriorityThresholdLow)
			{
				num += 2;
			}
			if (m.m_InOneRun)
			{
				num++;
			}
			return num;
		}

		private Mission GetMissionToDisplay()
		{
			Mission currentMission = MonoSingleton<MissionManager>.Instance.GetCurrentMission(true);
			Mission currentMission2 = MonoSingleton<MissionManager>.Instance.GetCurrentMission(false);
			if (currentMission == null && currentMission2 == null)
			{
				return null;
			}
			if (currentMission == null)
			{
				return currentMission2;
			}
			if (currentMission2 == null)
			{
				return currentMission;
			}
			if (currentMission.Complete && currentMission2.Complete)
			{
				return null;
			}
			if (currentMission.Complete)
			{
				return currentMission2;
			}
			if (currentMission2.Complete)
			{
				return currentMission;
			}
			int missionPriority = GetMissionPriority(currentMission);
			int missionPriority2 = GetMissionPriority(currentMission2);
			if (missionPriority > missionPriority2)
			{
				return currentMission;
			}
			if (missionPriority2 > missionPriority)
			{
				return currentMission2;
			}
			if (currentMission.CalculateProgressFactor() > currentMission2.CalculateProgressFactor())
			{
				return currentMission;
			}
			return currentMission2;
		}

		private string GetStringForProgress(float progressPercent)
		{
			if (progressPercent >= 100f)
			{
				return HLLanguage.Strings.GetString(LanguageStringIdentifier.MESSAGE_REVIVE_MOTIVATION_COMPLETE);
			}
			if (progressPercent >= m_missionPriorityThresholdHigh)
			{
				return HLLanguage.Strings.GetString(LanguageStringIdentifier.MESSAGE_REVIVE_MOTIVATION_1);
			}
			if (progressPercent >= m_missionPriorityThresholdLow)
			{
				return HLLanguage.Strings.GetString(LanguageStringIdentifier.MESSAGE_REVIVE_MOTIVATION_2);
			}
			return HLLanguage.Strings.GetString(LanguageStringIdentifier.MESSAGE_REVIVE_MOTIVATION_3);
		}
	}
}
