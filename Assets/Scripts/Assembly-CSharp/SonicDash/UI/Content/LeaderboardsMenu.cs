using UnityEngine;

namespace SonicDash.UI.Content
{
	public class LeaderboardsMenu : MenuPage
	{
		[SerializeField]
		public LeaderboardUIController m_leaderboardUIController;

		public static LeaderboardsMenu Instance { get; private set; }

		public bool IsAddFriendAvailable
		{
			get
			{
				return ServerDispatch.IsAddFriendAvailable();
			}
			set
			{
			}
		}

		protected override void Awake()
		{
			base.Awake();
			Instance = this;
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			if (!OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.info))
			{
				OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.info);
			}
			MonoSingleton<LeaderboardController>.Instance.RequestFetchFriendsLeaderboard(0f);
		}

		public override void Hide()
		{
			base.Hide();
			if (MenuSystem.Instance.NextPageID == 1595532785)
			{
				OverlaySystem.Instance.HidePage(OverlayPageIdentifier.info);
			}
		}
	}
}
