using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class DebugGainRingsHandler : MonoBehaviour
	{
		public int m_ringsToGive = 500;

		public int m_redRingsToGive = 10;

		public bool m_addBoomBoost;

		public void Click()
		{
			using (PlayerStateWriter writer = new PlayerStateWriter("Debug Add Rings"))
			{
				Vendor.RewardContext rewardContext = new Vendor.RewardContext("GoldRing");
				rewardContext.Quantity = m_ringsToGive;
				MonoSingleton<Vendor>.Instance.RewardContent(rewardContext, writer, null, "ViaDebug");
				Vendor.RewardContext rewardContext2 = new Vendor.RewardContext("RedStarRing");
				rewardContext2.Quantity = m_redRingsToGive;
				MonoSingleton<Vendor>.Instance.RewardContent(rewardContext2, writer, null, "ViaDebug");
				if (m_addBoomBoost)
				{
					Vendor.RewardContext context = new Vendor.RewardContext("VIPModePaidFirstTime");
					MonoSingleton<Vendor>.Instance.RewardContent(context, writer, null, "ViaDebug");
				}
			}
		}

		protected void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Click);
		}
	}
}
