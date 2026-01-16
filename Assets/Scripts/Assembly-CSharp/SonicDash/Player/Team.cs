using System;
using System.Collections;
using SonicDash.Analytics;
using SonicDash.Cameras;
using SonicDash.Constants;
using SonicDash.FTUE;
using SonicDash.Gameplay;
using SonicDash.Track;
using SonicDash.UI;
using SonicDash.Vip;
using UnityEngine;

namespace SonicDash.Player
{
	public class Team : MonoSingleton<Team>
	{
		public enum SwapState
		{
			None = 0,
			Starting = 1,
			Selecting = 2,
			Ending = 3
		}

		private struct CharacterData
		{
			public CharacterDefines.Type m_type;

			public Character m_character;
		}

		public int laneSelection = 1;

		private SwapState m_swapState;

		private CharacterData[] m_characters = new CharacterData[3];

		private const int UnselectedIndex = -1;

		private int m_selectedIndex = -1;

		private bool m_waitingForFreeze;

		[SerializeField]
		private Transform m_cameraDummy;

		[SerializeField]
		private float m_freezeFrameMinimumDuration = 1f;

		[SerializeField]
		private bool m_videoReviveAlwaysAppears;

		public Character CurrentCharacter
		{
			get
			{
				return m_characters[1].m_character;
			}
		}

		public CharacterDefines.Type CurrentCharacterType
		{
			get
			{
				return m_characters[1].m_type;
			}
		}

		public int SelectedSlot
		{
			get
			{
				return m_selectedIndex;
			}
		}

		public SwapState TeamSwapState
		{
			get
			{
				return m_swapState;
			}
		}

		public bool VideoReviveAlwaysAppears
		{
			get
			{
				return m_videoReviveAlwaysAppears;
			}
		}

		public event Action m_transitionOnAnimationFinished = delegate
		{
		};

		public CharacterDefines.Type GetCharacterType(int lane)
		{
			return m_characters[lane].m_type;
		}

		public void InitialiseCharacters(GameObject[] characters, CharacterDefines.Type[] charTypes)
		{
			CharacterData characterData = default(CharacterData);
			for (int i = 0; i < 3; i++)
			{
				if (characters[i] != null)
				{
					characters[i].transform.parent = base.transform;
					characterData.m_character = characters[i].GetComponentInChildren<Character>();
					characterData.m_type = charTypes[i];
					m_characters[i] = characterData;
					m_characters[i].m_character.SetCharType(charTypes[i]);
				}
			}
			m_characters[1].m_character.EnableInput = true;
			m_cameraDummy.parent = CurrentCharacter.transform;
			m_cameraDummy.localPosition = Vector3.zero;
			CameraStateMachine.Instance.SetState(CameraStates.Following);
			m_cameraDummy.parent = CurrentCharacter.transform;
			m_cameraDummy.localPosition = Vector3.zero;
		}

		public void FreezeGame()
		{
			m_waitingForFreeze = false;
		}

		public void FinishedTransitionAnim()
		{
		}

		public void retrieveCameraDummy()
		{
			m_cameraDummy.transform.parent = base.transform;
		}

		public TrackPiece.Lane getStartLane(Character character)
		{
			for (int i = 0; i < 3; i++)
			{
				if (m_characters[i].m_character == character)
				{
					return (TrackPiece.Lane)i;
				}
			}
			return TrackPiece.Lane.Any;
		}

		public TrackPiece.Lane getStartLane(CharacterDefines.Type characterType)
		{
			for (int i = 0; i < 3; i++)
			{
				if (m_characters[i].m_type == characterType)
				{
					return (TrackPiece.Lane)i;
				}
			}
			return TrackPiece.Lane.Any;
		}

		private IEnumerator PerformTeamMateLeaving(float waitTime)
		{
			yield return new WaitForSeconds(waitTime);
			if ((bool)m_characters[0].m_character)
			{
				m_characters[0].m_character.SwapController.StartLeaving();
			}
			if ((bool)m_characters[2].m_character)
			{
				m_characters[2].m_character.SwapController.StartLeaving();
			}
			m_characters[1].m_character.EnableInput = true;
			m_cameraDummy.parent = CurrentCharacter.transform;
			m_cameraDummy.localPosition = Vector3.zero;
		}

		public void StartTeamSwap()
		{
			StartCoroutine(PerformTeamSwap());
		}

		public void ResetCurrentCharacters()
		{
			for (int i = 0; i < m_characters.Length; i++)
			{
				m_characters[i].m_type = CharacterDefines.Type.None;
			}
		}

		private IEnumerator PerformTeamSwap()
		{
			bool useKnucklesTutorial = false;
			if (m_swapState != SwapState.None)
			{
				yield break;
			}
			OverlaySystem.Instance.HidePage(OverlayPageIdentifier.ingameHUD);
			CurrentCharacter.EnableInput = false;
			while (CurrentCharacter.MainTrackMovementController.TrackRunner.ChangingLanes)
			{
				yield return null;
			}
			CurrentCharacter.AnimationController.Reset();
			m_swapState = SwapState.Starting;
			for (int i = 0; i < 3; i++)
			{
				if (m_characters[i].m_character != null)
				{
					m_characters[i].m_character.StartTeamSwap((TrackPiece.Lane)i);
				}
			}
			yield return new WaitForSeconds(2f);
			m_selectedIndex = -1;
			m_swapState = SwapState.Selecting;
			OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.ingame_switch);
			yield return new WaitForSeconds(0.1f);
			for (int j = 0; j < 3; j++)
			{
				if (m_characters[j].m_character != null)
				{
					if (m_characters[j].m_character.MainTrackMovementController != null)
					{
						m_characters[j].m_character.MainTrackMovementController.TrackerPaused = true;
					}
					m_characters[j].m_character.BroadcastMessage("Deactivate", SendMessageOptions.DontRequireReceiver);
				}
			}
			CameraController.Instance.CameraEnabled = false;
			m_waitingForFreeze = true;
			while (m_selectedIndex == -1)
			{
				yield return null;
			}
			while (m_waitingForFreeze)
			{
				yield return null;
			}
			TimeScaler.FreezeGame();
			MonoSingleton<CharacterLoader>.Instance.UpdateCharacters();
			if (m_selectedIndex != -1)
			{
				HLEventDispatch.GenerateEvent("ChangeZone");
				yield return StartCoroutine(Utilities.WaitForRealSeconds(m_freezeFrameMinimumDuration));
				while (TracksManager.Instance.IsLoading)
				{
					yield return null;
				}
				TimeScaler.UnfreezeGame();
				if (TracksManager.Instance.m_debugAutoRunResetDiffAndAutoSelectChar)
				{
					m_selectedIndex = UnityEngine.Random.Range(0, 3);
					while (MonoSingleton<Team>.Instance.GetCharacterType(m_selectedIndex) == CharacterDefines.Type.None)
					{
						m_selectedIndex = UnityEngine.Random.Range(0, 3);
					}
				}
				useKnucklesTutorial = m_characters[m_selectedIndex].m_type == CharacterDefines.Type.Knuckles && MonoSingleton<FTUEManager>.Instance.ShowKnucklesTutorial;
				bool useShadowTutorial = m_characters[m_selectedIndex].m_type == CharacterDefines.Type.Shadow && MonoSingleton<FTUEManager>.Instance.ShowShadowTutorial;
				TracksManager.Instance.GenerateTunnelExit(CurrentCharacter.TrackRunner.GetCurrentSegment(), useKnucklesTutorial, useShadowTutorial);
				CameraController.Instance.CameraEnabled = true;
				m_swapState = SwapState.Ending;
				yield return null;
				if (MonoSingleton<Team>.Instance.GetCharacterType(0) != CharacterDefines.Type.None)
				{
					m_characters[0].m_character.SetActive(m_selectedIndex == 0);
				}
				m_characters[1].m_character.SetActive(m_selectedIndex == 1);
				if (MonoSingleton<Team>.Instance.GetCharacterType(2) != CharacterDefines.Type.None)
				{
					m_characters[2].m_character.SetActive(m_selectedIndex == 2);
				}
				if (m_selectedIndex == 0)
				{
					SwapCharacterSlots(TrackPiece.Lane.Left, TrackPiece.Lane.Middle);
				}
				else if (m_selectedIndex == 2)
				{
					SwapCharacterSlots(TrackPiece.Lane.Right, TrackPiece.Lane.Middle);
				}
				for (int k = 0; k < 3; k++)
				{
					if (m_characters[k].m_character != null)
					{
						m_characters[k].m_character.MainTrackMovementController.TrackerPaused = false;
					}
				}
				this.m_transitionOnAnimationFinished();
			}
			yield return null;
			HLEventDispatch.GenerateEvent("TeamSwapCharacterSelected");
			yield return new WaitForSeconds(1f);
			m_swapState = SwapState.None;
			HLEventDispatch.GenerateEvent("EndTeamSwap");
			if (useKnucklesTutorial)
			{
				MonoSingleton<Dashing>.Instance.DepleteDashMeter();
			}
		}

		private void SwapCharacterSlots(TrackPiece.Lane first, TrackPiece.Lane second)
		{
			CharacterData characterData = m_characters[(int)first];
			m_characters[(int)first] = m_characters[(int)second];
			m_characters[(int)second] = characterData;
		}

		public static void SwitchCharacter(TrackPiece.Lane lane)
		{
			SwitchCharacter((int)lane);
		}

		public static void SwitchCharacter(int lane)
		{
			if (MonoSingleton<Team>.Instance.m_swapState == SwapState.Selecting)
			{
				MonoSingleton<Team>.Instance.m_selectedIndex = lane;
			}
		}

		private void Start()
		{
			HLEventDispatch.RegisterInterest("StartTeamSwap", this);
			HLEventDispatch.RegisterInterest("EndRunning", this);
		}

		private void Update()
		{
		}

		private void Event_StartTeamSwap()
		{
			StartTeamSwap();
		}

		private void Event_EndRunning(PlayerStateWriter writer, string reason)
		{
			m_swapState = SwapState.None;
			StopAllCoroutines();
			CurrentCharacter.EnableInput = false;
			CameraController.Instance.CameraEnabled = true;
		}

		public bool CanRevive(bool advert)
		{
			if (advert)
			{
				if (MonoSingleton<Vendor>.Instance.CanPurchaseWithIncentivisedAd())
				{
					return CanReviveWithRV() && (m_videoReviveAlwaysAppears || MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.PaidRevive_Run) <= 0);
				}
				return false;
			}
			return MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.PaidRevive_Run) < CurrentCharacter.MaxNumRevives();
		}

		public bool CanReviveWithRV()
		{
			return MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FreeVideoRevive_Run) < CurrentCharacter.MaxNumAdRevives;
		}

		public bool CanVipRevive()
		{
			return MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.FreeVIPRevive_Run) < MonoSingleton<VipManager>.Instance.CurrentVipFreeRevives;
		}

		public void CompletePaidRevive(VendorProduct.ProductCost.Type type, int cost)
		{
			MonoSingleton<PauseSystem>.Instance.ForceUnpauseCountdown();
			CurrentCharacter.MainTrackMovementController.ResurrectNoDialog();
			MonoSingleton<PlayerStats>.Instance.OnUsedRevive();
			MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.PaidRevive, 1L);
			if (type == VendorProduct.ProductCost.Type.RedStarRings)
			{
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.RSRSpentReviving, cost);
			}
			Telemetry.A24_RunRevive("Paid", "Red Star Rings", cost);
		}

		public void Revive(bool advert, VendorProduct.ProductCost.Type? type, int cost)
		{
			if (advert)
			{
				MonoSingleton<PauseSystem>.Instance.ForceUnpauseCountdown();
				CurrentCharacter.MainTrackMovementController.Resurrect();
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.FreeVideoRevive, 1L);
				MonoSingleton<PlayerStats>.Instance.OnUsedRevive();
				Telemetry.A24_RunRevive("Free", "Incentivised Video", 0);
			}
			else if (CanVipRevive())
			{
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.FreeVIPRevive, 1L);
				FreeRevive("VIP Mode");
			}
			else
			{
				CompletePaidRevive(type.GetValueOrDefault(), cost);
			}
		}

		public void FreeRevive(string reason)
		{
			MonoSingleton<PauseSystem>.Instance.ForceUnpauseCountdown();
			CurrentCharacter.MainTrackMovementController.ResurrectNoDialog();
			MonoSingleton<PlayerStats>.Instance.OnUsedRevive();
			Telemetry.A24_RunRevive("Free", reason, 0);
		}
	}
}
