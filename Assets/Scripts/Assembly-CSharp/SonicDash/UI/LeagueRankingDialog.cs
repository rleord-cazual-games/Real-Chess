using SonicDash.Inventory;
using SonicDash.UI.Content;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class LeagueRankingDialog : DialogPage
	{
		private InboxManager.InboxItem m_myItem;

		[SerializeField]
		private Image m_rankIcon;

		[SerializeField]
		private Text m_infoText;

		protected override void Awake()
		{
			base.Awake();
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			if (m_infoText != null)
			{
				m_infoText.text = m_myItem.DescriptionString;
			}
			if (m_rankIcon != null)
			{
				LeaderboardController.LoadRankIcon(m_rankIcon, m_myItem.NewRank);
			}
		}

		public void Setup(InboxManager.InboxItem myItem)
		{
			m_myItem = myItem;
		}
	}
}
