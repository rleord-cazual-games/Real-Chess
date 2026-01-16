using System.Collections;

namespace SonicDash.Inventory
{
	public class PrizeBoxManagerLoader : MonoSingleton<PrizeBoxManagerLoader>
	{
		protected override void Awake()
		{
			base.Awake();
			StartCoroutine(LoadPrizeBoxManager());
		}

		private IEnumerator LoadPrizeBoxManager()
		{
			if (MonoSingleton<PrizeBoxManager>.Instance == null)
			{
				yield return MonoSingleton<PrizeBoxManagerLoader>.WaitOnInstance();
			}
			MonoSingleton<PrizeBoxManager>.Instance.SetupPrizeBoxes();
		}
	}
}
