using Hardlight.Localisation;
using SonicDash.Events;
using SonicDash.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class EventPrizebox : MonoBehaviour
	{
		[SerializeField]
		private int m_prizeIdx;

		[SerializeField]
		private GameObject m_locked;

		[SerializeField]
		private GameObject m_unlocked;

		[SerializeField]
		private PropertyReference m_prizeImage;

		[SerializeField]
		private PropertyReference m_prizeText;

		[SerializeField]
		private GameObject m_boxTag;

		[SerializeField]
		private HLLocalisedString m_percentage;

		[SerializeField]
		private HLLocalisedString m_progress;

		[SerializeField]
		private Text m_inProgressNumber;

		[SerializeField]
		private Text m_completedNumber;

		[SerializeField]
		private Text m_rewardNumber;

		private bool m_refreshed;

		public int Prize
		{
			get
			{
				return m_prizeIdx;
			}
			private set
			{
				m_prizeIdx = value;
			}
		}

		private void Start()
		{
			Setup();
		}

		private void OnEnable()
		{
			Setup();
			m_refreshed = false;
		}

		private void Update()
		{
			if (!m_refreshed)
			{
				Setup();
				m_refreshed = true;
			}
		}

		public void SetPrize(int prizeidx)
		{
			m_prizeIdx = prizeidx;
			Setup();
		}

		private void Setup()
		{
			SonicDash.Events.Event obj = null;
			if (EventInfo.Instance != null)
			{
				obj = EventInfo.Event;
			}
			if (obj == null)
			{
				obj = MonoSingleton<EventsController>.Instance.GetLastEventRun();
				if (obj == null)
				{
					obj = MonoSingleton<EventsController>.Instance.LastActiveEvent;
				}
			}
			if (obj != null)
			{
				int num = m_prizeIdx;
				if (num < 0)
				{
					num = obj.GetNumProgressRewards() - 1;
				}
				EventReward progressReward = obj.GetProgressReward(num);
				if (progressReward != null)
				{
					bool flag = obj.IsProgressRewardAwarded(num);
					string theType = "GoldRing";
					int quantity = 0;
					progressReward.GetTopPrize(out theType, out quantity);
					if (m_locked != null)
					{
						m_locked.SetActive(!flag);
					}
					if (m_unlocked != null)
					{
						m_unlocked.gameObject.SetActive(flag);
					}
					if (m_percentage != null)
					{
						EventReward progressReward2 = obj.GetProgressReward(obj.GetNumProgressRewards() - 1);
						int num2 = progressReward.Threshold * 100 / progressReward2.Threshold;
						m_percentage.FormatString(num2);
					}
					if (m_progress != null)
					{
						m_progress.FormatString(obj.Progress, progressReward.Threshold);
					}
					if (m_prizeImage != null)
					{
						m_prizeImage.Set(MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeImage(theType));
					}
					if (m_prizeText != null)
					{
						m_prizeText.Set(MonoSingleton<PrizeManager>.Instance.ProductIdToPrizeText(theType));
					}
					if (m_boxTag != null)
					{
						m_boxTag.SetActive(quantity > 1);
						Text componentInChildren = m_boxTag.GetComponentInChildren<Text>();
						if (componentInChildren != null)
						{
							componentInChildren.text = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_PRIZE_MULTIPLIER), quantity);
						}
					}
					base.gameObject.SetActive(true);
					int num3 = m_prizeIdx + 1;
					if (m_inProgressNumber != null)
					{
						m_inProgressNumber.text = num3.ToString();
					}
					if (m_completedNumber != null)
					{
						m_completedNumber.text = num3.ToString();
					}
					if (m_rewardNumber != null)
					{
						m_rewardNumber.text = num3.ToString();
					}
				}
				else
				{
					base.gameObject.SetActive(false);
				}
			}
			else
			{
				base.gameObject.SetActive(false);
			}
		}
	}
}
