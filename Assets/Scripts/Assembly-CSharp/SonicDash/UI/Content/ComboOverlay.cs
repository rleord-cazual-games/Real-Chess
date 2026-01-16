using System.Collections;
using Hardlight.Localisation;
using SonicDash.Gameplay;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI.Content
{
	public class ComboOverlay : OverlayPage
	{
		public int[] m_labelScores;

		[SerializeField]
		protected UnityEvent m_onComboStart = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_onComboIncrease = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_onComboLevelIncrease = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_onComboEnd = new UnityEvent();

		[SerializeField]
		protected ComboScoreLabel[] m_scoreLabels;

		private int m_scoreLabelIndex;

		private string m_scoreForLabel;

		[DefaultPropertyValue(99)]
		public int CurrentComboCount
		{
			get
			{
				return MonoSingleton<Combo>.Instance.ComboCount;
			}
			set
			{
			}
		}

		[DefaultPropertyValue("Score Name")]
		public string ComboScoreDescription { get; set; }

		[DefaultPropertyValue(0.6f)]
		public float ComboTimer
		{
			get
			{
				return MonoSingleton<Combo>.Instance.ComboTimer;
			}
			set
			{
			}
		}

		[DefaultPropertyValue(1f)]
		public float ComboTimerNormalised
		{
			get
			{
				return MonoSingleton<Combo>.Instance.ComboTimer / MonoSingleton<Combo>.Instance.MaxComboTimer;
			}
			set
			{
			}
		}

		protected override void Awake()
		{
			base.Awake();
			m_labelScores = new int[m_scoreLabels.Length];
			StartCoroutine(RegisterDelegates());
			HLEventDispatch.RegisterInterest("StartBankRings", this);
			HLEventDispatch.RegisterInterest("EndTeamSwap", this);
		}

		private IEnumerator RegisterDelegates()
		{
			yield return StartCoroutine(MonoSingleton<Combo>.WaitOnInstance());
			MonoSingleton<Combo>.Instance.OnComboStart += ComboStartHandler;
			MonoSingleton<Combo>.Instance.OnComboIncrease += ComboIncreaseHandler;
			MonoSingleton<Combo>.Instance.OnComboLevelIncrease += ComboLevelIncreaseHandler;
			MonoSingleton<Combo>.Instance.OnComboEnd += ComboEndHandler;
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			MonoSingleton<Combo>.Instance.OnComboStart -= ComboStartHandler;
			MonoSingleton<Combo>.Instance.OnComboIncrease -= ComboIncreaseHandler;
			MonoSingleton<Combo>.Instance.OnComboLevelIncrease -= ComboLevelIncreaseHandler;
			MonoSingleton<Combo>.Instance.OnComboEnd -= ComboEndHandler;
			HLEventDispatch.UnregisterAllInterests(this);
		}

		private void ComboStartHandler(Scoring.ScoreCriteria critera, int score)
		{
			OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.combo);
			m_onComboStart.Invoke();
			DoCombo(critera, score);
			ShowLabel();
		}

		private void ComboIncreaseHandler(Scoring.ScoreCriteria critera, int score)
		{
			m_onComboIncrease.Invoke();
			DoCombo(critera, score);
			ShowLabel();
		}

		private void ComboLevelIncreaseHandler(int level)
		{
			m_onComboLevelIncrease.Invoke();
		}

		private void DoCombo(Scoring.ScoreCriteria criteria, int score)
		{
			m_scoreForLabel = "+" + score;
			switch (criteria)
			{
			case Scoring.ScoreCriteria.EnemiesDestroyed:
				ComboScoreDescription = HLLanguage.Strings.GetString(LanguageStringIdentifier.HUD_COMBO_ATTACK);
				break;
			case Scoring.ScoreCriteria.DashPadHit:
				ComboScoreDescription = HLLanguage.Strings.GetString(LanguageStringIdentifier.HUD_COMBO_DASHPAD);
				break;
			case Scoring.ScoreCriteria.Hoop:
				ComboScoreDescription = HLLanguage.Strings.GetString(LanguageStringIdentifier.HUD_COMBO_HOOP);
				break;
			case Scoring.ScoreCriteria.NearMiss:
				ComboScoreDescription = HLLanguage.Strings.GetString(LanguageStringIdentifier.HUD_COMBO_DODGE);
				break;
			case Scoring.ScoreCriteria.SpringHit:
				ComboScoreDescription = HLLanguage.Strings.GetString(LanguageStringIdentifier.HUD_COMBO_SPRING);
				break;
			case Scoring.ScoreCriteria.Touchdown:
				ComboScoreDescription = HLLanguage.Strings.GetString(LanguageStringIdentifier.HUD_COMBO_TOUCHDOWN);
				break;
			case Scoring.ScoreCriteria.Smash:
				ComboScoreDescription = HLLanguage.Strings.GetString(LanguageStringIdentifier.HUD_COMBO_SMASH);
				break;
			case Scoring.ScoreCriteria.Mine:
				ComboScoreDescription = HLLanguage.Strings.GetString(LanguageStringIdentifier.HUD_COMBO_MINE);
				break;
			default:
				ComboScoreDescription = HLLanguage.Strings.GetString(LanguageStringIdentifier.HUD_COMBO);
				break;
			}
		}

		private void ComboEndHandler()
		{
			m_onComboEnd.Invoke();
			Close();
		}

		private void ShowLabel()
		{
			m_scoreLabels[m_scoreLabelIndex].Score = m_scoreForLabel;
			m_scoreLabels[m_scoreLabelIndex].gameObject.SetActive(true);
			m_scoreLabelIndex++;
			if (m_scoreLabelIndex >= m_scoreLabels.Length)
			{
				m_scoreLabelIndex = 0;
			}
		}

		private void Event_StartBankRings()
		{
			if (CurrentComboCount > 0)
			{
				StartCoroutine(ShowOverlayAfterPause(1f, false));
			}
		}

		private void Event_EndTeamSwap()
		{
			if (CurrentComboCount > 0)
			{
				StartCoroutine(ShowOverlayAfterPause(2f, true));
			}
		}

		private IEnumerator ShowOverlayAfterPause(float seconds, bool show)
		{
			yield return new WaitForSeconds(seconds);
			if (show)
			{
				Show(null);
			}
			else
			{
				Hide();
			}
		}
	}
}
