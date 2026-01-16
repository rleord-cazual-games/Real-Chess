using UnityEngine;

namespace SonicDash.Sprites
{
	public class SpriteColourModifier : MonoBehaviour
	{
		public enum UseColour
		{
			Primary = 0,
			Secondary = 1
		}

		[SerializeField]
		private UseColour m_useColour;

		private ParticleSystem.MinMaxGradient m_originalStartColour;

		private Color m_primaryColour;

		private Color m_secondaryColour;

		public UseColour SelectedColour
		{
			get
			{
				return m_useColour;
			}
			set
			{
				m_useColour = value;
			}
		}

		public void Reset()
		{
			m_useColour = UseColour.Primary;
		}

		public void Awake()
		{
			ParticleSystem component = GetComponent<ParticleSystem>();
			if ((bool)component)
			{
				m_originalStartColour = component.main.startColor;
			}
			ApplyParticleSystemColour();
		}

		public void SetColours(Color primaryColour, Color secondaryColour)
		{
			m_primaryColour = primaryColour;
			m_secondaryColour = secondaryColour;
			ApplyParticleSystemColour();
		}

		public void ResetColours()
		{
			ParticleSystem component = GetComponent<ParticleSystem>();
			ParticleSystem.MainModule main = component.main;
			if ((bool)component)
			{
				main.startColor = m_originalStartColour;
				component.Clear();
			}
		}

		private void ApplyParticleSystemColour()
		{
			ParticleSystem component = GetComponent<ParticleSystem>();
			ParticleSystem.MainModule main = component.main;
			if ((bool)component)
			{
				main.startColor = ((m_useColour != UseColour.Primary) ? m_secondaryColour : m_primaryColour);
				component.Clear();
			}
		}
	}
}
