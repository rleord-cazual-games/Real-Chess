using System;
using SonicDash.Gameplay;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI.Content
{
	public class RingsBanked : OverlayPage
	{
		[DefaultPropertyValue(1234)]
		public int m_ringsBanked;

		[DefaultPropertyValue(321)]
		public int m_ringsbeforeMultiplier;

		[DefaultPropertyValue("x3")]
		public string m_multiplierUsed = "x0";

		[DefaultPropertyValue("x2")]
		public string m_multiplierPrevious = "x0";

		[SerializeField]
		public UnityEvent m_onMultiplierIncreased = new UnityEvent();

		[SerializeField]
		public UnityEvent m_onMultiplierCapped = new UnityEvent();

		private int m_maxMultiplier = 5;

		private int m_multiplierValue;

		private int m_previousMultiplierValue;

		public override void Show(object parameters)
		{
			if (MonoSingleton<Scoring>.Instance != null)
			{
				m_maxMultiplier = MonoSingleton<Scoring>.Instance.m_maxRingsBankingMultiplier;
			}
			m_ringsBanked = MonoSingleton<Scoring>.Instance.CurrentHeldRings;
			m_multiplierValue = (int)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.Stages_Run);
			base.Show(parameters);
			if (m_multiplierValue > m_maxMultiplier)
			{
				m_multiplierValue = m_maxMultiplier;
				m_previousMultiplierValue = m_maxMultiplier;
				m_onMultiplierCapped.Invoke();
			}
			else
			{
				m_previousMultiplierValue = Math.Max(1, m_multiplierValue - 1);
			}
			m_multiplierPrevious = "x" + m_previousMultiplierValue;
			m_multiplierUsed = "x" + m_multiplierValue;
			m_ringsbeforeMultiplier = m_ringsBanked / m_multiplierValue;
		}

		public void UpdateMultiplierLabelIfNeeded()
		{
			if (m_multiplierValue > 1 && m_multiplierValue != m_previousMultiplierValue)
			{
				m_onMultiplierIncreased.Invoke();
			}
		}

		public void ShowMaxedMultiplierIfNeeded()
		{
			if (m_multiplierValue == m_maxMultiplier)
			{
				m_onMultiplierCapped.Invoke();
			}
		}
	}
}
