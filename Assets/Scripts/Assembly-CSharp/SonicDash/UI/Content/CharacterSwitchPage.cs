using System.Collections;
using SonicDash.Constants;
using SonicDash.FTUE;
using SonicDash.Player;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI.Content
{
	public class CharacterSwitchPage : OverlayPage
	{
		[SerializeField]
		protected UnityEvent m_onCharacterSelected = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_on2SlotSelection = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_on3SlotSelection = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_onFTUESelectionTimeOut = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_on2SlotSelectionTimeOut = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_on3SlotSelectionTimeOut = new UnityEvent();

		[SerializeField]
		protected CharacterSpecificContent[] m_freezeFrameCharacterContent;

		[SerializeField]
		protected float m_autoSelectTime = 10f;

		private bool m_selectionMade;

		public void SelectCharacterInLane(int lane)
		{
			CharacterDefines.Type characterType = MonoSingleton<Team>.Instance.CurrentCharacter.GetCharacterType();
			TeamSwapInformation.SelectedSlot(lane);
			int num = lane;
			if (lane == 0 && MonoSingleton<Team>.Instance.GetCharacterType(0) == CharacterDefines.Type.None)
			{
				num = 2;
			}
			MonoSingleton<Team>.Instance.laneSelection = num;
			CharacterDefines.Type characterType2 = MonoSingleton<Team>.Instance.GetCharacterType(num);
			if (characterType2 != characterType && !m_selectionMade)
			{
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.SwappedCharacters, 1L);
			}
			Team.SwitchCharacter(num);
			m_onCharacterSelected.Invoke();
			m_selectionMade = true;
		}

		public override void Hide()
		{
			base.Hide();
			MonoSingleton<FTUEManager>.Instance.TutorialCompletedThisRun();
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			m_selectionMade = false;
			if (MonoSingleton<CharacterLoader>.Instance.PendingTeamSize() == 2)
			{
				m_on2SlotSelection.Invoke();
			}
			else
			{
				m_on3SlotSelection.Invoke();
			}
			StartCoroutine(AutoSelectAfterTimeout());
		}

		protected override void Awake()
		{
			base.Awake();
			StartCoroutine(RegisterDelegates());
		}

		private IEnumerator RegisterDelegates()
		{
			yield return StartCoroutine(MonoSingleton<Team>.WaitOnInstance());
			MonoSingleton<Team>.Instance.m_transitionOnAnimationFinished += Close;
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			MonoSingleton<Team>.Instance.m_transitionOnAnimationFinished -= Close;
		}

		private IEnumerator AutoSelectAfterTimeout()
		{
			float timeElapsed = 0f;
			while (timeElapsed < m_autoSelectTime && !m_selectionMade)
			{
				timeElapsed += Time.deltaTime;
				yield return null;
			}
			if (m_selectionMade)
			{
				yield break;
			}
			if (MonoSingleton<CharacterLoader>.Instance.PendingTeamSize() == 2)
			{
				if (MonoSingleton<FTUEManager>.Instance.ShowJunctionTutorial)
				{
					m_onFTUESelectionTimeOut.Invoke();
				}
				else
				{
					m_on2SlotSelectionTimeOut.Invoke();
				}
			}
			else
			{
				m_on3SlotSelectionTimeOut.Invoke();
			}
		}
	}
}
