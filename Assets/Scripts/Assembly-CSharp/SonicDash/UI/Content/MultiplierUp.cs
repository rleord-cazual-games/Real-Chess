using SonicDash.Progress;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class MultiplierUp : MenuPage
	{
		[SerializeField]
		public Text m_multiplierLabel;

		[SerializeField]
		public Text m_previousMultiplierLabel;

		private void OnShow(object xpObject)
		{
			int xp = (int)xpObject;
			int levelForXp = MonoSingleton<ProgressLadderManager>.Instance.GetLevelForXp(xp);
			float globalMultiplierForLevel = MonoSingleton<ProgressLadderManager>.Instance.GetGlobalMultiplierForLevel(levelForXp);
			float num = ((levelForXp <= 1) ? 1f : MonoSingleton<ProgressLadderManager>.Instance.GetGlobalMultiplierForLevel(levelForXp - 1));
			if (m_multiplierLabel != null)
			{
				m_multiplierLabel.text = string.Format("x{0}", globalMultiplierForLevel.ToString());
			}
			if (m_previousMultiplierLabel != null)
			{
				m_previousMultiplierLabel.text = string.Format("x{0}", num.ToString());
			}
		}
	}
}
