using SonicDash.Progress;
using SonicDash.Utils;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class XPProgress : MonoBehaviour
	{
		[SerializeField]
		private PropertyReference m_currentLevelText;

		[SerializeField]
		private PropertyReference m_experienceProgressBar;

		[SerializeField]
		private UnityEvent m_onExpand;

		[SerializeField]
		private UnityEvent m_onCollapse;

		[SerializeField]
		private Text XPProgressText;

		private bool m_isShowing;

		private ProgressLadder progressLadderScreen;

		private CachedStringFormatIntTwoArgs m_cachedXPProgressText = new CachedStringFormatIntTwoArgs("{0}/{1}");

		public bool ShowNormalLevelButton
		{
			get
			{
				return !MonoSingleton<XPProgressManager>.Instance.LevelUpPending;
			}
			set
			{
			}
		}

		private void Awake()
		{
			m_onCollapse.Invoke();
			progressLadderScreen = Object.FindObjectOfType<ProgressLadder>();
		}

		private void OnEnable()
		{
			UpdateDisplay();
		}

		private void Update()
		{
			UpdateDisplay();
		}

		private void UpdateDisplay()
		{
			if (progressLadderScreen != null && (bool)MenuSystem.Instance.CurrentPage && MenuSystem.Instance.CurrentPage.name == progressLadderScreen.name)
			{
				if (!m_isShowing)
				{
					m_onExpand.Invoke();
					m_isShowing = true;
				}
				if (XPProgressText != null)
				{
					XPProgressText.gameObject.SetActive(true);
					int maxXP = MonoSingleton<ProgressLadderManager>.Instance.GetMaxXP();
					int arg = Mathf.Min((int)MonoSingleton<XPProgressManager>.Instance.ProgressBarCurrentExperience(), maxXP);
					XPProgressText.text = m_cachedXPProgressText.GetString(arg, MonoSingleton<ProgressLadderManager>.Instance.GetXpForLevel(PlayerState.Instance.GetXPLevel));
				}
			}
			else if (m_isShowing)
			{
				m_onCollapse.Invoke();
				m_isShowing = false;
			}
			if (m_experienceProgressBar != null && m_experienceProgressBar.isValid)
			{
				float num = MonoSingleton<XPProgressManager>.Instance.ProgressBarValue();
				m_experienceProgressBar.Set(num);
			}
			if (m_currentLevelText != null && m_currentLevelText.isValid)
			{
				int maxXpLevel = MonoSingleton<ProgressLadderManager>.Instance.GetMaxXpLevel();
				int num2 = Mathf.Min(MonoSingleton<ProgressLadderManager>.Instance.GetLevelForXp((int)MonoSingleton<XPProgressManager>.Instance.ProgressBarCurrentExperience()) + 1, maxXpLevel);
				m_currentLevelText.Set(num2);
			}
		}
	}
}
