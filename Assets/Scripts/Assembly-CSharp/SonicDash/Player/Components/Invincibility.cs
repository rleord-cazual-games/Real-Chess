using System;
using UnityEngine;

namespace SonicDash.Player.Components
{
	[Serializable]
	public class Invincibility
	{
		[Flags]
		private enum Flags
		{
			Invincible = 1,
			PlayerHidden = 2
		}

		public bool JustRespawned;

		private const float FlashLength = 0.1f;

		private Flags m_flags;

		private float m_invincibleTimer;

		private float m_flashTimer;

		private InvincibilityParameters m_parameters;

		[SerializeField]
		private Renderer m_playerMesh;

		public bool Invincible
		{
			get
			{
				return (m_flags & Flags.Invincible) != 0;
			}
			set
			{
				if (value)
				{
					m_flags |= Flags.Invincible;
				}
				else
				{
					Reset();
				}
			}
		}

		public void Initialise(Character character)
		{
			InvincibilityParametersOverride componentInChildren = character.GetComponentInChildren<InvincibilityParametersOverride>();
			m_parameters = ((!(null == componentInChildren)) ? componentInChildren.m_invincibilityParameters : MonoSingleton<CharacterDefaultParameters>.Instance.m_invincibilityParameters);
		}

		public void Reset()
		{
			m_flashTimer = 0f;
			m_invincibleTimer = 0f;
			JustRespawned = false;
			m_playerMesh.enabled = true;
			m_flags = (Flags)0;
		}

		public void Update(float timeDelta)
		{
			if ((m_flags & Flags.Invincible) != 0)
			{
				m_invincibleTimer += timeDelta;
				if (m_invincibleTimer >= m_parameters.m_invincibleTimer)
				{
					m_flags &= ~Flags.Invincible;
				}
				if ((m_flags & Flags.Invincible) != 0)
				{
					UpdateFlash(timeDelta);
				}
				else
				{
					Reset();
				}
			}
		}

		private void UpdateFlash(float timeDelta)
		{
			m_flashTimer += timeDelta;
			if (m_flashTimer >= 0.1f)
			{
				if ((m_flags & Flags.PlayerHidden) == 0)
				{
					m_flags |= Flags.PlayerHidden;
					m_playerMesh.enabled = false;
				}
				else
				{
					m_flags &= ~Flags.PlayerHidden;
					m_playerMesh.enabled = true;
				}
				m_flashTimer = 0f;
			}
		}
	}
}
