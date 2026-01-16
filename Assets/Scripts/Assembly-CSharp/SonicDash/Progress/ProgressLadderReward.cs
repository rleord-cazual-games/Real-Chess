using System;
using SonicDash.Player.Components;
using UnityEngine;

namespace SonicDash.Progress
{
	[Serializable]
	public class ProgressLadderReward
	{
		public string m_name = "RewardItem";

		public ProgressLadderManager.RewardType m_rewardType;

		public string m_rewardIdentifier;

		public float m_rewardQuantity = 1f;

		public Sprite m_rewardImage;

		public string m_text = string.Empty;

		[NonSerialized]
		public TeamSwapCharacterInformation m_characterInfo;

		[NonSerialized]
		public UnlockableFeature m_featureInfo;

		public bool m_disabledByMigration;
	}
}
