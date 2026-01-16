using SonicDash.Constants;
using SonicDash.Progress;
using SonicDash.UI;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.DebugMenu
{
	[RequireComponent(typeof(Button))]
	public class LaunchLevelUpRewardInterstitial : MonoBehaviour
	{
		public string ButtonText { get; set; }

		public void Click()
		{
			LevelUpInterstitialDialog.InterstitialRewardType type = LevelUpInterstitialDialog.InterstitialRewardType.Character;
			MonoSingleton<ProgressLadderManager>.Instance.AddInterstitialListDebug(new LevelUpInterstitialDialog.IntersititialRewardDisplayInfo(type, 0, "+25%", "silver Box", "Tails", "Second Chance", "One extra free revive per run", CharacterDefines.Type.Tails, MenuPageIdentifier.None, null));
			type = LevelUpInterstitialDialog.InterstitialRewardType.Feature;
			MonoSingleton<ProgressLadderManager>.Instance.AddInterstitialListDebug(new LevelUpInterstitialDialog.IntersititialRewardDisplayInfo(type, 0, "+25%", "silver Box", "Tails", "Second Chance", "One extra free revive per run", CharacterDefines.Type.Tails, MenuPageIdentifier.landing, null));
			type = LevelUpInterstitialDialog.InterstitialRewardType.MultiplierUpgrade;
			MonoSingleton<ProgressLadderManager>.Instance.AddInterstitialListDebug(new LevelUpInterstitialDialog.IntersititialRewardDisplayInfo(type, 0, "+25%", "silver Box", "Tails", "Second Chance", "One extra free revive per run", CharacterDefines.Type.Tails, MenuPageIdentifier.None, null));
			type = LevelUpInterstitialDialog.InterstitialRewardType.PrizeBox;
			MonoSingleton<ProgressLadderManager>.Instance.AddInterstitialListDebug(new LevelUpInterstitialDialog.IntersititialRewardDisplayInfo(type, 0, "+25%", "silver Box", "Tails", "Second Chance", "One extra free revive per run", CharacterDefines.Type.Tails, MenuPageIdentifier.None, null));
			type = LevelUpInterstitialDialog.InterstitialRewardType.Combo;
			MonoSingleton<ProgressLadderManager>.Instance.AddInterstitialListDebug(new LevelUpInterstitialDialog.IntersititialRewardDisplayInfo(type, 0, "+25%", "silver Box", "Tails", "Second Chance", "One extra free revive per run", CharacterDefines.Type.Tails, MenuPageIdentifier.None, null));
			MonoSingleton<ProgressLadderManager>.Instance.ShowRewardInterstitials();
		}

		protected virtual void Awake()
		{
			GetComponent<Button>().onClick.AddListener(Click);
			ButtonText = "Launch LevelUp Reward Interstitial";
		}
	}
}
