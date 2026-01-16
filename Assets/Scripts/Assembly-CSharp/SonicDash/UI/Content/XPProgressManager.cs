using System;
using SonicDash.Gameplay;
using SonicDash.Progress;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class XPProgressManager : MonoSingleton<XPProgressManager>
	{
		public float m_initialProgressSpeed = 50f;

		public float m_progressAcceleration = 50f;

		private float m_currentProgressSpeed = 1f;

		private float m_currentExperience;

		private float m_timeIncreasingXP;

		private bool m_levelUpScreenPending;

		private float m_previousLevelMultiplier;

		private bool m_bPaused;

		private int m_pauseRequestCounter;

		public bool LevelUpPending { get; private set; }

		public static bool LevelUpShownSinceLastRun { get; private set; }

		public float ProgressBarValue()
		{
			if (LevelUpPending)
			{
				return 1f;
			}
			int levelForXp = MonoSingleton<ProgressLadderManager>.Instance.GetLevelForXp((int)m_currentExperience);
			int num = 0;
			if (levelForXp != 0)
			{
				num = MonoSingleton<ProgressLadderManager>.Instance.GetXpForLevel(levelForXp - 1);
			}
			int xpForLevel = MonoSingleton<ProgressLadderManager>.Instance.GetXpForLevel(levelForXp);
			float num2 = m_currentExperience - (float)num;
			float num3 = xpForLevel - num;
			return num2 / num3;
		}

		public float ProgressBarCurrentExperience()
		{
			return m_currentExperience;
		}

		public int LevelMultiplierAsPercentageInt(float globalMultiplier)
		{
			float num = (globalMultiplier - 1f) * 100f;
			return (int)num;
		}

		public string LevelMultiplierAsPercentageString(float globalMultiplier)
		{
			return string.Format("+{0}%", LevelMultiplierAsPercentageInt(globalMultiplier).ToString());
		}

		public string GlobalMultiplierAsPercentageString()
		{
			return string.Format("+{0}%", LevelMultiplierAsPercentageInt(PlayerState.Instance.GlobalMultiplier).ToString());
		}

		public string LevelMultiplierAsMultiplierString(float globalMultiplier)
		{
			return string.Format("x{0}", globalMultiplier.ToString());
		}

		public string GlobalMultiplierAsMultiplierString()
		{
			return string.Format("x{0}", (PlayerState.Instance.GlobalMultiplier + MonoSingleton<TurboCharger>.Instance.GetCurrentTurboChargeAdditionalMultiplier()).ToString());
		}

		private void OnEnable()
		{
			HLEventDispatch.RegisterInterest("OnPauseXP", this);
			HLEventDispatch.RegisterInterest("PlayerStatePreLoadCompleteCheck", this);
			HLEventDispatch.RegisterInterest("PlayerStateCreated", this);
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this);
			HLEventDispatch.RegisterInterest("OnPauseCounterReset", this);
			HLEventDispatch.RegisterInterest("MenuSystemPageClosed", this);
			HLEventDispatch.RegisterInterest("DebugXPValueTweaked", this);
			HLEventDispatch.RegisterInterest("StartRunning", this);
		}

		private void Event_PlayerStatePreLoadCompleteCheck(PlayerState state)
		{
			int num = Math.Min(state.XP, MonoSingleton<ProgressLadderManager>.Instance.GetMaxXP());
			if (state.XP == num)
			{
				return;
			}
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("XP Load Adjusted"))
			{
				playerStateWriter.PlayerState.SetXP(num);
				float globalMultiplier = state.GlobalMultiplier;
				float globalMultiplierForLevel = MonoSingleton<ProgressLadderManager>.Instance.GetGlobalMultiplierForLevel(state.GetXPLevel);
				float globalMultiplier2 = Mathf.Max(globalMultiplier, globalMultiplierForLevel);
				if (globalMultiplierForLevel > globalMultiplier)
				{
					playerStateWriter.PlayerState.SetGlobalMultiplier(globalMultiplier2);
				}
				HLEventDispatch.GenerateEvent("OnIncreaseXPLevel");
			}
		}

		private void Event_PlayerStateCreated(PlayerStateWriter writer)
		{
			m_bPaused = false;
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			m_currentExperience = state.ProgressLadderAnimatedXPAmount;
			m_bPaused = false;
			LevelUpPending = false;
		}

		private void Event_DebugXPValueTweaked()
		{
			m_currentExperience = PlayerState.Instance.ProgressLadderAnimatedXPAmount;
			m_bPaused = false;
			LevelUpPending = false;
		}

		private void Update()
		{
			if (m_bPaused || PlayerState.Instance == null)
			{
				return;
			}
			int progressLadderAnimatedXPAmount = PlayerState.Instance.ProgressLadderAnimatedXPAmount;
			int levelForXp = MonoSingleton<ProgressLadderManager>.Instance.GetLevelForXp(progressLadderAnimatedXPAmount);
			int xpForLevel = MonoSingleton<ProgressLadderManager>.Instance.GetXpForLevel(levelForXp);
			int num = Math.Min(xpForLevel, PlayerState.Instance.XP);
			LevelUpPending = (int)m_currentExperience >= xpForLevel && xpForLevel != MonoSingleton<ProgressLadderManager>.Instance.GetMaxXP();
			if ((int)m_currentExperience < num)
			{
				m_timeIncreasingXP += Time.deltaTime;
				m_currentProgressSpeed += m_progressAcceleration * m_timeIncreasingXP;
				m_currentExperience += m_currentProgressSpeed * Time.deltaTime;
				if ((int)m_currentExperience >= num)
				{
					m_currentProgressSpeed = m_initialProgressSpeed;
					m_currentExperience = num;
				}
			}
			else
			{
				m_timeIncreasingXP = 0f;
			}
		}

		private void Event_OnPauseXP(bool bPaused)
		{
			if (bPaused)
			{
				m_pauseRequestCounter++;
			}
			else if (m_pauseRequestCounter > 0)
			{
				m_pauseRequestCounter--;
			}
			if (m_pauseRequestCounter == 0)
			{
				m_bPaused = false;
			}
			else
			{
				m_bPaused = true;
			}
		}

		private void Event_OnPauseCounterReset()
		{
			m_pauseRequestCounter = 0;
			m_bPaused = false;
		}

		private void Event_MenuSystemPageClosed(MenuPage currentPage)
		{
			int levelForXp = MonoSingleton<ProgressLadderManager>.Instance.GetLevelForXp(PlayerState.Instance.ProgressLadderAnimatedXPAmount);
			int levelForXp2 = MonoSingleton<ProgressLadderManager>.Instance.GetLevelForXp(PlayerState.Instance.XP);
			if (levelForXp < levelForXp2 && MenuSystem.Instance.NextPageID == 796970992)
			{
				m_levelUpScreenPending = true;
				m_previousLevelMultiplier = PlayerState.Instance.GlobalMultiplier;
				MenuSystem.Instance.MoveToPage(MenuPageIdentifier.progressLadder, false);
				LevelUpShownSinceLastRun = true;
			}
			if (currentPage.Identifier.Equals(MenuPageIdentifier.progressLadder.ToString()) && m_levelUpScreenPending && m_previousLevelMultiplier < PlayerState.Instance.GlobalMultiplier)
			{
				m_levelUpScreenPending = false;
			}
		}

		private void Event_StartRunning()
		{
			LevelUpShownSinceLastRun = false;
		}
	}
}
