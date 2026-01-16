using Hardlight.Localisation;
using SonicDash.Constants;
using SonicDash.Inventory;
using SonicDash.Player;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI.Content
{
	public class DistanceBarHandler : MonoBehaviour
	{
		[SerializeField]
		private int m_slot;

		[SerializeField]
		private float m_counterDuration = 1f;

		[SerializeField]
		private PropertyReference m_progressBar;

		[SerializeField]
		private PropertyReference m_progressTarget;

		[SerializeField]
		private PropertyReference m_progressValue;

		[SerializeField]
		private UnityEvent m_onFinished = new UnityEvent();

		private float m_progressIncrement;

		private float m_currentDistance;

		private int m_targetDistance;

		private int m_barStartFrom;

		private int m_nextDistanceThreshold;

		private bool m_isCounting;

		private CharacterDefines.Type m_character;

		private const int m_kToKiometers = 1000;

		public bool IsCounting
		{
			get
			{
				return m_isCounting;
			}
		}

		public bool PastLastThresold
		{
			get
			{
				return m_nextDistanceThreshold == 0;
			}
		}

		public void StartCounter()
		{
			m_isCounting = true;
		}

		protected void OnEnable()
		{
			InitBar();
		}

		private void InitBar()
		{
			m_character = PlayerState.Instance.GetCharacterSlot(m_slot);
			if (m_character != CharacterDefines.Type.None && m_progressBar != null && m_progressBar.isValid)
			{
				int num = (int)MonoSingleton<PlayerStats>.Instance.GetStatForCharacter(PlayerStats.Stat.DistanceRun_Run, m_character);
				int num2 = (int)MonoSingleton<PlayerStats>.Instance.GetStatForCharacter(PlayerStats.Stat.DistanceRun_TotalProfile, m_character);
				m_currentDistance = num2 - num;
				if (m_character == MonoSingleton<Team>.Instance.GetCharacterType(0) || m_character == MonoSingleton<Team>.Instance.GetCharacterType(1) || m_character == MonoSingleton<Team>.Instance.GetCharacterType(2))
				{
					m_targetDistance = num2;
				}
				else
				{
					m_targetDistance = (int)m_currentDistance;
				}
				CalcBarTarget();
			}
		}

		private void CalcBarTarget()
		{
			m_barStartFrom = MonoSingleton<DistancePrizeManager>.Instance.CalcNextDistancePrizeLevelStart((int)(m_currentDistance / 1000f)) * 1000;
			m_nextDistanceThreshold = MonoSingleton<DistancePrizeManager>.Instance.CalcNextDistancePrizeLevel((int)(m_currentDistance / 1000f)) * 1000;
			m_progressIncrement = (float)(m_nextDistanceThreshold - m_barStartFrom) / m_counterDuration;
		}

		private void UpdateProgressBar()
		{
			if (m_progressBar != null && m_progressBar.isValid)
			{
				float num = (m_currentDistance - (float)m_barStartFrom) / (float)(m_nextDistanceThreshold - m_barStartFrom);
				m_progressBar.Set(num);
			}
		}

		private void Update()
		{
			if (m_progressBar == null || !m_progressBar.isValid)
			{
				return;
			}
			if (m_isCounting)
			{
				m_currentDistance += (int)(m_progressIncrement * Time.deltaTime);
				if (m_currentDistance >= (float)m_targetDistance || PastLastThresold)
				{
					m_currentDistance = m_targetDistance;
					m_isCounting = false;
					m_onFinished.Invoke();
				}
				if (m_currentDistance >= (float)m_nextDistanceThreshold)
				{
					Reward distancePrizeForTarget = MonoSingleton<DistancePrizeManager>.Instance.GetDistancePrizeForTarget(m_nextDistanceThreshold / 1000);
					if (distancePrizeForTarget != null)
					{
						MonoSingleton<InboxManager>.Instance.AddItem(LanguageStringIdentifier.INBOX_DEFAULT_TITLE, LanguageStringIdentifier.INBOX_DISTANCE_PRIZE, distancePrizeForTarget.ProductID, distancePrizeForTarget.RewardInteger);
					}
					CalcBarTarget();
				}
			}
			if (m_progressValue != null && m_progressValue.isValid)
			{
				if (PastLastThresold)
				{
					m_progressValue.Set(string.Empty);
				}
				else
				{
					float num = m_currentDistance / 1000f;
					m_progressValue.Set(num.ToString("F1"));
				}
			}
			if (m_progressTarget != null && m_progressTarget.isValid)
			{
				if (PastLastThresold)
				{
					m_progressTarget.Set(string.Empty);
				}
				else
				{
					int num2 = m_nextDistanceThreshold / 1000;
					string value = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_DISTANCE_TARGET), num2);
					m_progressTarget.Set(value);
				}
			}
			UpdateProgressBar();
		}
	}
}
