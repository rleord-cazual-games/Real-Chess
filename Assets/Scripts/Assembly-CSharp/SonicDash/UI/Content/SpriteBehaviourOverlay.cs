using Hardlight.Localisation;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class SpriteBehaviourOverlay : OverlayPage
	{
		private Color m_initialBackgroundColour = Color.white;

		[SerializeField]
		private Text m_behaviourText;

		[SerializeField]
		private Image m_spriteImage;

		[SerializeField]
		private Image m_backgroundImage;

		protected override void Awake()
		{
			base.Awake();
			m_initialBackgroundColour = m_backgroundImage.color;
		}

		public void SetUpFreeReviveOverlay(Sprite spriteImage, Color backgroundColour, int revivesUsed, int initialNumRevives)
		{
			m_spriteImage.sprite = spriteImage;
			m_behaviourText.text = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_SPRITE_REVIVE_FEEDBACK), revivesUsed, initialNumRevives);
			m_backgroundImage.color = m_initialBackgroundColour * backgroundColour;
		}

		public void SetUpRingsBankedOverlay(Sprite spriteImage, Color backgroundColour, int numRingsBanked)
		{
			m_spriteImage.sprite = spriteImage;
			m_behaviourText.text = string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_SPRITE_RINGS_BANKED_FEEDBACK), numRingsBanked);
			m_backgroundImage.color = m_initialBackgroundColour * backgroundColour;
		}
	}
}
