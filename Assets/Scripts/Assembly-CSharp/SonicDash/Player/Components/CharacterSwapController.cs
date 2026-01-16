using System;
using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Player.Components
{
	[Serializable]
	public class CharacterSwapController : MonoBehaviour
	{
		private enum State
		{
			Idle = 0,
			Prepare = 1,
			Running = 2,
			Following = 3,
			Leaving = 4,
			Arriving = 5,
			OffScreen = 6,
			SmoothIntoInactive = 7
		}

		private StateMachine<State> m_stateMachine;

		private float m_timer;

		private CurveRunner m_leavingPattern;

		private CurveRunner m_arrivingPattern;

		private CharacterSwapControllerParameters m_parameters;

		private CharacterBase m_character;

		private void Awake()
		{
			CharacterBase component = GetComponent<CharacterBase>();
			CharacterSwapControllerParametersOverride componentInChildren = component.GetComponentInChildren<CharacterSwapControllerParametersOverride>();
			m_parameters = ((!(null == componentInChildren)) ? componentInChildren.m_characterSwapParameters : MonoSingleton<CharacterDefaultParameters>.Instance.m_characterSwapControllerParameters);
			m_character = component;
			m_stateMachine = new StateMachine<State>(this);
			m_leavingPattern = new CurveRunner(m_parameters.m_leavingCurve, 0f, 1f);
			m_arrivingPattern = new CurveRunner(m_parameters.m_arrivingCurve, 0f, 1f);
			HLEventDispatch.RegisterInterest("StartRunning", this);
		}

		private void OnDestroy()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		private void FixedUpdate()
		{
			if (!m_character.Hibernate && m_stateMachine != null)
			{
				m_stateMachine.UpdateStateChanges();
				m_stateMachine.Update();
			}
		}

		private void Event_StartRunning()
		{
			m_stateMachine.SetState(0);
		}

		public void StartArriving()
		{
			m_stateMachine.SetState(5);
		}

		public void StartLeaving()
		{
			m_stateMachine.SetState(4);
		}

		public void StartSwap()
		{
			m_stateMachine.SetState(1);
		}

		public void Activate()
		{
			m_stateMachine.SetState(2);
		}

		public void Deactivate()
		{
			m_stateMachine.SetState(0);
		}

		public bool hasFinishedSwapping()
		{
			if (m_character == MonoSingleton<Team>.Instance.CurrentCharacter)
			{
				return m_stateMachine.getState() == 2;
			}
			return m_stateMachine.getState() == 3;
		}

		private void Enter_Prepare()
		{
			if (m_character as Character != null)
			{
				(m_character as Character).TrackRunner.IncreaseSpeed = false;
			}
			if (m_character == MonoSingleton<Team>.Instance.CurrentCharacter)
			{
				MonoSingleton<Team>.Instance.CurrentCharacter.TrackRunner.ForceMoveToLane(TrackPiece.Lane.Middle);
				m_stateMachine.SetState(2);
			}
			else
			{
				m_stateMachine.SetState(5);
			}
		}

		private void Enter_Leaving()
		{
			m_leavingPattern.Reset(0f);
		}

		private void Update_Leaving()
		{
			m_leavingPattern.Update();
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			LightweightTransform laneTransform = currentCharacter.TrackRunner.getLaneTransform(TrackPiece.Lane.Middle);
			Vector3 vector = laneTransform.Location + calculateFollowOffset();
			Vector3 b = vector - laneTransform.Forwards * m_parameters.m_fallBackDistance;
			m_character.transform.position = Vector3.Lerp(vector, b, m_leavingPattern.Evaluate());
			if (m_leavingPattern.Finished)
			{
				m_stateMachine.SetState(6);
			}
		}

		private void Enter_OffScreen()
		{
			m_character.Hibernate = true;
		}

		private void Enter_Arriving()
		{
			if (m_character.MainTrackMovementController != null)
			{
				m_character.MainTrackMovementController.Enabled = false;
			}
			if (m_character.AnimationController != null)
			{
				m_character.AnimationController.Enabled = false;
			}
			m_arrivingPattern.Reset(0f);
		}

		private void Update_Arriving()
		{
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			LightweightTransform laneTransform = currentCharacter.TrackRunner.getLaneTransform(TrackPiece.Lane.Middle);
			m_arrivingPattern.Update();
			Vector3 vector = laneTransform.Location + calculateFollowOffset();
			Vector3 a = vector - laneTransform.Forwards * m_parameters.m_fallBackDistance;
			if (m_character.CharacterRigidBody != null)
			{
				m_character.CharacterRigidBody.MovePosition(Vector3.Lerp(a, vector, m_arrivingPattern.Evaluate()));
				m_character.CharacterRigidBody.MoveRotation(currentCharacter.transform.rotation);
			}
			else
			{
				m_character.transform.position = Vector3.Lerp(a, vector, m_arrivingPattern.Evaluate());
				m_character.transform.rotation = currentCharacter.transform.rotation;
			}
			if (m_arrivingPattern.Finished)
			{
				m_stateMachine.SetState(3);
			}
		}

		private void Enter_Following()
		{
			if (m_character.MainTrackMovementController != null)
			{
				m_character.MainTrackMovementController.Enabled = false;
			}
			if (m_character.AnimationController != null)
			{
				m_character.AnimationController.Enabled = false;
			}
			TrackPiece.Lane startLane = MonoSingleton<Team>.Instance.getStartLane(m_character.GetCharacterType());
			m_character.MainTrackMovementController.Enabled = TrackPiece.Lane.Middle == startLane;
		}

		private void Update_Following()
		{
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			LightweightTransform laneTransform = currentCharacter.TrackRunner.getLaneTransform(TrackPiece.Lane.Middle);
			Vector3 vector = calculateFollowOffset();
			Vector3 position = laneTransform.Location + vector;
			if (m_character.CharacterRigidBody != null)
			{
				m_character.CharacterRigidBody.MovePosition(position);
				m_character.CharacterRigidBody.MoveRotation(laneTransform.Orientation);
			}
			else
			{
				m_character.transform.position = position;
				m_character.transform.rotation = laneTransform.Orientation;
			}
			if (m_character.AnimationController != null)
			{
				m_character.AnimationController.SetSpeedProgress(currentCharacter.MainTrackMovementController.SpeedMultiplier);
			}
			else
			{
				m_character.GetComponent<Animator>().SetFloat(Animator.StringToHash(string.Empty), currentCharacter.MainTrackMovementController.SpeedMultiplier);
			}
		}

		private void Enter_SmoothIntoInactive()
		{
			m_timer = 0f;
		}

		private void Update_SmoothIntoInactive()
		{
			m_timer += Time.deltaTime;
			float num = Mathf.Clamp01(m_timer / m_parameters.m_characterSwapTime);
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			LightweightTransform laneTransform = currentCharacter.TrackRunner.getLaneTransform(TrackPiece.Lane.Middle);
			Vector3 b = laneTransform.Location + calculateFollowOffset();
			Vector3 location = laneTransform.Location;
			m_character.transform.position = Vector3.Lerp(location, b, num);
			m_character.transform.rotation = currentCharacter.transform.rotation;
			if (num >= 1f)
			{
				m_stateMachine.SetState(3);
			}
		}

		private void Enter_Running()
		{
			if (m_character as Character != null)
			{
				(m_character as Character).TrackRunner.IncreaseSpeed = true;
			}
		}

		private Vector3 calculateFollowOffset()
		{
			TrackPiece.Lane startLane = MonoSingleton<Team>.Instance.getStartLane(m_character.GetCharacterType());
			Vector3 swapOffsetFromCenterLane = m_parameters.m_swapOffsetFromCenterLane;
			if (startLane == TrackPiece.Lane.Left)
			{
				swapOffsetFromCenterLane.x = 0f - swapOffsetFromCenterLane.x;
			}
			return MonoSingleton<Team>.Instance.CurrentCharacter.transform.TransformDirection(swapOffsetFromCenterLane);
		}

		private void Enter_Idle()
		{
		}

		private void Update_Idle()
		{
		}
	}
}
