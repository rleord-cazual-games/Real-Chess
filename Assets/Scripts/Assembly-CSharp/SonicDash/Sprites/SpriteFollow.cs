using SonicDash.Player;
using UnityEngine;

namespace SonicDash.Sprites
{
	public class SpriteFollow : MonoBehaviour
	{
		public enum Target
		{
			Center = 0,
			Left = 1,
			Right = 2,
			Max = 3
		}

		private Target m_target;

		private Character m_characterTarget;

		private GameObject m_spriteTarget;

		private void Start()
		{
			HLEventDispatch.RegisterInterest("StartRunning", this);
			HLEventDispatch.RegisterInterest("ResetRunning", this);
			HLEventDispatch.RegisterInterest("TeamSwapCharacterSelected", this);
			ResetTransform();
		}

		private void OnDestroy()
		{
			HLEventDispatch.UnregisterAllInterests(this);
		}

		private void Update()
		{
			if (!(MonoSingleton<Team>.Instance == null) && !(m_characterTarget == null) && m_characterTarget.TrackRunner != null && !(m_spriteTarget == null))
			{
				base.transform.position = m_spriteTarget.transform.position;
				base.transform.rotation = m_spriteTarget.transform.rotation;
			}
		}

		private void Event_StartRunning()
		{
			ResetTransform();
		}

		private void Event_ResetRunning()
		{
		}

		private void Event_TeamSwapCharacterSelected()
		{
			OnTargetChanged();
		}

		private void ResetTransform()
		{
			if ((bool)m_spriteTarget)
			{
				base.transform.position = m_spriteTarget.transform.position;
				base.transform.rotation = m_spriteTarget.transform.rotation;
			}
		}

		public void SetTarget(Target target)
		{
			if ((bool)MonoSingleton<Team>.Instance && (bool)MonoSingleton<Team>.Instance.CurrentCharacter)
			{
				m_target = target;
				OnTargetChanged();
			}
		}

		private void OnTargetChanged()
		{
			m_characterTarget = MonoSingleton<Team>.Instance.CurrentCharacter;
			switch (m_target)
			{
			case Target.Center:
				m_spriteTarget = m_characterTarget.SpriteTargetCenter;
				break;
			case Target.Left:
				m_spriteTarget = m_characterTarget.SpriteTargetLeft;
				break;
			case Target.Right:
				m_spriteTarget = m_characterTarget.SpriteTargetRight;
				break;
			}
		}
	}
}
