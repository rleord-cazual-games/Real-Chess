using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SonicDash.Boss
{
	public class BossLoader : MonoSingleton<BossLoader>
	{
		private const string BossTag = "Boss";

		public BossController CurrentBoss { get; private set; }

		public Transform ProjectilesHolder { get; private set; }

		private void Start()
		{
			base.transform.localPosition = Vector3.zero;
			base.transform.localRotation = Quaternion.identity;
			base.transform.localScale = Vector3.one;
			GameObject gameObject = new GameObject("Projectiles");
			ProjectilesHolder = gameObject.transform;
			ProjectilesHolder.parent = base.transform;
		}

		public IEnumerator LoadBoss(bool startBehaviour)
		{
			SceneManager.LoadScene("s_eggmanBoss", LoadSceneMode.Additive);
			yield return null;
			GameObject bossGameObject = GameObject.FindGameObjectWithTag("Boss");
			bossGameObject.transform.parent = base.transform;
			CurrentBoss = bossGameObject.GetComponent<BossController>();
			CurrentBoss.Initialise(startBehaviour);
		}

		public void UnLoadBoss()
		{
			Object.Destroy(CurrentBoss.gameObject);
			CurrentBoss = null;
			for (int i = 0; i < ProjectilesHolder.childCount; i++)
			{
				Object.Destroy(ProjectilesHolder.GetChild(i).gameObject);
			}
		}

		public bool IsBossLoaded()
		{
			return CurrentBoss != null;
		}
	}
}
