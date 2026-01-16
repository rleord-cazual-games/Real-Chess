using System.Collections.Generic;
using SonicDash.Player;
using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Cameras
{
	public class CameraStateMachine : MonoBehaviour
	{
		public enum Transitions
		{
			None = 0,
			ToTeamSwap = 1,
			FromTeamSwap = 2
		}

		[SerializeField]
		private List<CameraProxy> m_followCameras;

		[SerializeField]
		private List<CameraProxy> m_highRailsFollowCameras;

		[SerializeField]
		private List<CameraProxy> m_followUnderObstaclesCameras;

		[SerializeField]
		private AnimationCurve m_followUnderLerpCurve;

		[SerializeField]
		private CameraProxy m_teamSwapCamera;

		[SerializeField]
		private List<CameraProxy> m_dashCameras;

		[SerializeField]
		private CameraProxy m_enerBeamCamera;

		[SerializeField]
		private CameraProxy m_springJumpCamera;

		[SerializeField]
		private AnimationCurve m_springJumpCameraWeightCurve;

		private StateMachine<CameraStates> m_statemachine;

		private bool m_eventTrggered;

		private Vector3 m_closestRollUnderObstaclePosition = Vector3.zero;

		private CameraProxy m_externalProxy;

		private CurveRunner m_springJumpCameraWeightPattern;

		public static CameraStateMachine Instance { get; private set; }

		public void Awake()
		{
			m_statemachine = new StateMachine<CameraStates>(this);
			Instance = this;
			HLEventDispatch.RegisterInterest("EndRunning", this);
			m_springJumpCameraWeightPattern = new CurveRunner(m_springJumpCameraWeightCurve);
		}

		public void Start()
		{
			m_statemachine.SetState(0);
		}

		private void Event_EndRunning(PlayerStateWriter writer, string reason)
		{
			m_statemachine.SetState(0);
		}

		public void Update()
		{
			m_statemachine.UpdateStateChanges(true);
			m_statemachine.Update();
		}

		public void SetState(CameraStates state)
		{
			m_statemachine.SetState((int)state);
		}

		public bool IsInState(CameraStates state)
		{
			if (m_statemachine.getState() == (int)state)
			{
				return true;
			}
			return false;
		}

		private void Enter_Off()
		{
			CameraController.Instance.CameraEnabled = false;
		}

		private void Exit_Off()
		{
			CameraController.Instance.CameraEnabled = true;
		}

		public void SetIntroCutsceneState(CameraProxy proxy)
		{
			m_externalProxy = proxy;
			m_statemachine.SetState(1);
		}

		private void Enter_IntroCutscene()
		{
			if (m_externalProxy != null)
			{
				CameraTransition cameraTransition = ExtractValidTransitionData(m_externalProxy.gameObject);
				if (cameraTransition != null)
				{
					CameraController.Instance.setProxy(m_externalProxy, cameraTransition);
				}
				else
				{
					CameraController.Instance.setProxy(m_externalProxy);
				}
			}
		}

		private void Exit_IntroCutscene()
		{
		}

		private void Enter_Following()
		{
			CameraProxy validFollowCamera = GetValidFollowCamera();
			if (validFollowCamera != null)
			{
				CameraTransition cameraTransition = ExtractValidTransitionData(validFollowCamera.gameObject);
				if (cameraTransition != null)
				{
					CameraController.Instance.setProxy(validFollowCamera, cameraTransition);
				}
				else
				{
					CameraController.Instance.setProxy(validFollowCamera);
				}
				CameraProxy validFollowUnderCamera = GetValidFollowUnderCamera();
				CameraController.Instance.setSecondaryProxy(validFollowUnderCamera);
			}
			m_eventTrggered = false;
		}

		private void Update_Following()
		{
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			if (m_followUnderLerpCurve != null)
			{
				TrackRunner trackRunner = currentCharacter.TrackRunner;
				GameObject gameObject = null;
				float num = float.MaxValue;
				float time = m_followUnderLerpCurve.keys[m_followUnderLerpCurve.length - 1].time;
				if (currentCharacter.MainTrackMovementController.IsRolling)
				{
					BitFlags32 typeFlags = 0;
					typeFlags.setIndex(2, true);
					typeFlags.setIndex(3, true);
					Vector3 position = currentCharacter.transform.position;
					float closestDistance = float.MaxValue;
					TrackObstacle nearestObstacleInArc = trackRunner.GetCurrentTrack().GetNearestObstacleInArc(trackRunner.GetCurrentSegment(), position, currentCharacter.transform.forward, 90f, time, trackRunner.GetCurrentLane(), typeFlags, out closestDistance);
					if (nearestObstacleInArc != null)
					{
						Vector3 vector = CameraController.Instance.MainProxy.transform.position - nearestObstacleInArc.transform.position;
						vector.y = 0f;
						closestDistance = vector.magnitude;
					}
					if (nearestObstacleInArc != null)
					{
						gameObject = nearestObstacleInArc.gameObject;
						num = closestDistance;
					}
				}
				if (gameObject != null)
				{
					m_closestRollUnderObstaclePosition = gameObject.transform.position;
				}
				else if (m_closestRollUnderObstaclePosition != Vector3.zero)
				{
					Vector3 vector2 = m_closestRollUnderObstaclePosition - trackRunner.Position;
					vector2.y = 0f;
					num = vector2.magnitude;
				}
				if (num >= time)
				{
					m_closestRollUnderObstaclePosition = Vector3.zero;
				}
				float value = 1f - m_followUnderLerpCurve.Evaluate(num);
				value = Mathf.Clamp01(value);
				float currentVelocity = 0f;
				CameraController.Instance.setSecondaryProxyWeight(Mathf.SmoothDamp(CameraController.Instance.getSecondaryProxyWeight(), value, ref currentVelocity, 0.05f));
			}
			if (currentCharacter.TrackRunner.TrackType == SonicDash.Track.Track.Type.Rails)
			{
				SetState(CameraStates.FollowingOnHighRails);
			}
		}

		private void Enter_FollowingOnHighRails()
		{
			CameraProxy validHighRailsFollowCamera = GetValidHighRailsFollowCamera();
			if (validHighRailsFollowCamera != null)
			{
				CameraTransition cameraTransition = ExtractValidTransitionData(validHighRailsFollowCamera.gameObject);
				if (cameraTransition != null)
				{
					CameraController.Instance.setProxy(validHighRailsFollowCamera, cameraTransition);
				}
				else
				{
					CameraController.Instance.setProxy(validHighRailsFollowCamera);
				}
			}
			m_eventTrggered = false;
		}

		private void Update_FollowingOnHighRails()
		{
			Character currentCharacter = MonoSingleton<Team>.Instance.CurrentCharacter;
			if (currentCharacter.TrackRunner.TrackType == SonicDash.Track.Track.Type.Main)
			{
				SetState(CameraStates.Following);
			}
		}

		private void Enter_TeamSwapping()
		{
			CameraTransition cameraTransition = ExtractValidTransitionData(m_teamSwapCamera.gameObject);
			if (cameraTransition != null)
			{
				CameraController.Instance.setProxy(m_teamSwapCamera, cameraTransition);
			}
			else
			{
				CameraController.Instance.setProxy(m_teamSwapCamera);
			}
			m_eventTrggered = false;
		}

		private void Update_TeamSwapping()
		{
			if (!m_eventTrggered && !CameraController.Instance.isCameraTransitioning())
			{
				HLEventDispatch.GenerateEvent("CameraTransitionComplete", Transitions.ToTeamSwap);
				m_eventTrggered = true;
			}
		}

		private void Enter_EnerBeamFollowing()
		{
			CameraTransition transition = ExtractValidTransitionData(m_enerBeamCamera.gameObject);
			CameraController.Instance.setProxy(m_enerBeamCamera, transition);
		}

		private void Enter_Dashing()
		{
			CameraProxy validCameraFromList = GetValidCameraFromList(ref m_dashCameras);
			if (validCameraFromList != null)
			{
				CameraTransition cameraTransition = ExtractValidTransitionData(validCameraFromList.gameObject);
				if (cameraTransition != null)
				{
					CameraController.Instance.setProxy(validCameraFromList, cameraTransition);
				}
				else
				{
					CameraController.Instance.setProxy(validCameraFromList);
				}
			}
		}

		private void Exit_Dashing()
		{
		}

		private void Enter_SpringJumping()
		{
			CameraProxy validFollowCamera = GetValidFollowCamera();
			if (validFollowCamera != null)
			{
				CameraTransition cameraTransition = ExtractValidTransitionData(validFollowCamera.gameObject);
				if (cameraTransition != null)
				{
					CameraController.Instance.setProxy(validFollowCamera, cameraTransition);
				}
				else
				{
					CameraController.Instance.setProxy(validFollowCamera);
				}
				if (m_springJumpCamera != null)
				{
					CameraController.Instance.setSecondaryProxy(m_springJumpCamera);
					m_springJumpCameraWeightPattern.Reset(0f);
				}
			}
		}

		private void Update_SpringJumping()
		{
			m_springJumpCameraWeightPattern.Update();
			CameraController.Instance.setSecondaryProxyWeight(m_springJumpCameraWeightPattern.Evaluate());
			if (m_springJumpCameraWeightPattern.Finished)
			{
				SetState(CameraStates.Following);
			}
		}

		private void Exit_SpringJumping()
		{
		}

		private void Update_EnerBeamFollowing()
		{
		}

		private CameraProxy GetValidFollowCamera()
		{
			return GetValidCameraFromList(ref m_followCameras);
		}

		private CameraProxy GetValidHighRailsFollowCamera()
		{
			return GetValidCameraFromList(ref m_highRailsFollowCameras);
		}

		private CameraProxy GetValidFollowUnderCamera()
		{
			return GetValidCameraFromList(ref m_followUnderObstaclesCameras);
		}

		private static CameraProxy GetValidCameraFromList(ref List<CameraProxy> cameras)
		{
			for (int i = 0; i < cameras.Count; i++)
			{
				if (cameras[i].isCharacterSupported(MonoSingleton<Team>.Instance.CurrentCharacterType))
				{
					return cameras[i];
				}
			}
			return null;
		}

		private CameraTransition ExtractValidTransitionData(GameObject gameObject)
		{
			CameraTransition[] components = gameObject.GetComponents<CameraTransition>();
			for (int i = 0; i < components.Length; i++)
			{
				if (components[i].IsValidForTransitionFrom((CameraStates)m_statemachine.getPreviousState()))
				{
					return components[i];
				}
			}
			return null;
		}
	}
}
