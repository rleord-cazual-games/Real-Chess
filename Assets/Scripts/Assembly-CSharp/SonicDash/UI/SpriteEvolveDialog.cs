using Hardlight.Localisation;
using UnityEngine;

namespace SonicDash.UI
{
	public class SpriteEvolveDialog : MonoBehaviour
	{
		public class DialogProperties
		{
			public int m_level;

			public string m_name;

			public string m_ability;

			public int m_xpReward;

			public Sprite m_image;
		}

		public PropertyReference m_title;

		public PropertyReference m_ability;

		public PropertyReference m_level;

		public PropertyReference m_xpReward;

		public PropertyReference m_image;

		public void SetDialogProperties(DialogProperties properties)
		{
			m_title.Set(string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_SPRITE_EVOLVED), properties.m_name));
			m_ability.Set(properties.m_ability);
			m_level.Set(properties.m_level);
			m_xpReward.Set(properties.m_xpReward);
			m_image.Set(properties.m_image);
		}

		private void OnShow(object settings)
		{
			DialogProperties dialogProperties = (DialogProperties)settings;
			SetDialogProperties(dialogProperties);
		}
	}
}
