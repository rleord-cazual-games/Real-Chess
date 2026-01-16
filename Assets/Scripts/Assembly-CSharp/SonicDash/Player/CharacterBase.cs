using SonicDash.Constants;
using SonicDash.Player.Components;
using SonicDash.Track;
using UnityEngine;

namespace SonicDash.Player
{
	public class CharacterBase : MonoBehaviour
	{
		[SerializeField]
		protected MainTrackMovementController m_MainTrackMovementController;

		[SerializeField]
		protected AnimationController m_animationController;

		protected CharacterDefines.Type m_characterDefineType;

		protected CharacterSwapController m_characterSwapController;

		protected bool m_characterInputEnabled;

		protected Rigidbody m_rigidBody;

		public MainTrackMovementController MainTrackMovementController
		{
			get
			{
				return m_MainTrackMovementController;
			}
		}

		public AnimationController AnimationController
		{
			get
			{
				return m_animationController;
			}
		}

		public Rigidbody CharacterRigidBody
		{
			get
			{
				return m_rigidBody;
			}
		}

		public CharacterSwapController SwapController
		{
			get
			{
				return m_characterSwapController;
			}
		}

		public bool EnableInput
		{
			get
			{
				return m_characterInputEnabled && !MonoSingleton<PauseSystem>.Instance.IsPaused;
			}
			set
			{
				m_characterInputEnabled = value;
			}
		}

		public bool Hibernate { get; set; }

		public CharacterDefines.Type GetCharacterType()
		{
			return m_characterDefineType;
		}

		public void SetCharType(CharacterDefines.Type charType)
		{
			m_characterDefineType = charType;
		}

		public void Start()
		{
			m_characterSwapController = GetComponent<CharacterSwapController>();
		}

		public void StartTeamSwap(TrackPiece.Lane lane)
		{
			EnableInput = false;
			Hibernate = false;
			m_characterSwapController.StartSwap();
		}

		public void SetActive(bool active)
		{
			EnableInput = active;
			Hibernate = !active;
		}
	}
}
