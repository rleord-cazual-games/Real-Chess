using UnityEngine;

namespace SonicDash.UI.Content
{
	public class NextScoreHudAnimHelper : MonoBehaviour
	{
		[SerializeField]
		private NextScoreHud m_nextScoreHud;

		public void FinishedClosing()
		{
			m_nextScoreHud.FinishedClosing();
		}
	}
}
