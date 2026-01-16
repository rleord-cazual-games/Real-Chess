using System.Collections;
using Hardlight.Localisation;
using SonicDash.Sprites;
using SonicDash.Track;
using SonicDash.UI;
using SonicDash.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SonicDash.Loaders
{
	public class EntryPoint : MonoBehaviour
	{
		public enum Mode
		{
			Common = 0,
			Game = 1,
			UI = 2,
			Dev_Character = 3,
			Dev_Zone = 4,
			GuiPage = 5,
			Boot = 6,
			Editor = 7
		}

		[SerializeField]
		public Mode m_entryMode;

		[SerializeField]
		public Shader m_replacementUIShader;

		[SerializeField]
		public Shader m_replacementFontShader;

		public static float LoadingProgress { get; private set; }

		public static bool LoadingComplete { get; private set; }

		private static EntryPoint Instance { get; set; }

		private void Awake()
		{
			if (Instance == null)
			{
				Instance = this;
			}
			else
			{
				Object.Destroy(this);
			}
		}

		private void Start()
		{
			Object.DontDestroyOnLoad(this);
			StartCoroutine(LoadGameScenes(m_entryMode));
			if (m_replacementUIShader != null)
			{
				Image componentInChildren = GetComponentInChildren<Image>();
				if (componentInChildren != null)
				{
					componentInChildren.material.shader = m_replacementUIShader;
				}
			}
			if (m_replacementFontShader != null)
			{
				Text componentInChildren2 = GetComponentInChildren<Text>();
				if (componentInChildren2 != null)
				{
					componentInChildren2.material.shader = m_replacementFontShader;
				}
			}
		}

		private IEnumerator LoadGameScenes(Mode entryMode)
		{
			yield return null;
			if (entryMode != Mode.Boot)
			{
				SceneManager.LoadScene("s_boot", LoadSceneMode.Additive);
			}
			while (!HLLanguageStrings.IsLoaded)
			{
				yield return null;
			}
			if (entryMode != Mode.Common)
			{
				SceneManager.LoadScene("s_common", LoadSceneMode.Additive);
			}
			TracksManager.GeneratingFromEditor = true;
			if (entryMode != Mode.Editor)
			{
				SceneManager.LoadScene("s_tracks", LoadSceneMode.Additive);
				TracksManager.GeneratingFromEditor = false;
			}
			SceneManager.LoadScene("s_sprites", LoadSceneMode.Additive);
			SceneManager.LoadScene("s_vendor", LoadSceneMode.Additive);
			if (entryMode != Mode.UI)
			{
				SceneManager.LoadScene("s_gui", LoadSceneMode.Additive);
			}
			if (entryMode != Mode.Game && entryMode != Mode.Editor)
			{
				SceneManager.LoadScene("s_game", LoadSceneMode.Additive);
			}
			SceneManager.LoadScene("s_missions", LoadSceneMode.Additive);
			SceneManager.LoadScene("s_daily_login_bonuses", LoadSceneMode.Additive);
			SceneManager.LoadScene("s_prizes", LoadSceneMode.Additive);
			if (entryMode == Mode.Editor)
			{
				EditorLoader eLoader = Object.FindObjectOfType<EditorLoader>();
				yield return StartCoroutine(eLoader.LoadScene());
			}
			LoadingProgress = 1f;
			LoadingComplete = true;
			while (MonoSingleton<SpriteDatabase>.Instance == null || !MonoSingleton<SpriteDatabase>.Instance.IsLoaded)
			{
				yield return null;
			}
			NotifyGame(entryMode);
		}

		private void NotifyGame(Mode entryMode)
		{
			if (HLBuildConfiguration.Current == HLBuildConfiguration.Build.Development)
			{
				HLPropertyStore.ClientVersion = 1;
			}
			HLPropertyStore.Key = "S0NiCda5hBo0M";
			HLPropertyStore.Load();
			HLEventDispatch.GenerateEvent("InitialGameLoadCompletePreGui");
			GuiInitializer.OpenPages();
			HLEventDispatch.GenerateEvent("InitialGameLoadComplete");
			MonoSingleton<DashLegalPlugin>.Instance.RequestLegalModuleAccess();
		}
	}
}
