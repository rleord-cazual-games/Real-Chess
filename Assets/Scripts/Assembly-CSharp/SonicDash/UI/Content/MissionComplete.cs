using SonicDash.Missions;

namespace SonicDash.UI.Content
{
	public class MissionComplete : OverlayPage
	{
		public bool ChainA { get; private set; }

		public void Refresh()
		{
			if (MonoSingleton<MissionManager>.Instance != null)
			{
				ChainA = MonoSingleton<MissionManager>.Instance.LastCompleteChainA();
			}
		}
	}
}
