using System.Collections;
using System.Collections.Generic;
using SonicDash.Templates;
using SonicDash.Track;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SonicDash.Utils
{
	public class EditorLoader : MonoBehaviour
	{
		public bool m_falseEditor;

		public bool m_forceBoss;

		[SerializeField]
		private string m_gameSceneName = string.Empty;

		[SerializeField]
		private TemplateSection m_fillSection;

		[SerializeField]
		private int m_amountToFill;

		public const string EditorSceneNameStart = "s_editor";

		public const string TracksSegmentExportSuffix = "_Exported";

		public IEnumerator LoadScene()
		{
			List<TemplateSection> tSections = new List<TemplateSection>(Object.FindObjectsOfType<TemplateSection>());
			List<TemplateSection> tRailSections = new List<TemplateSection>();
			List<TemplateSection> tEnerbeamSections = new List<TemplateSection>();
			for (int num = tSections.Count; num > 0; num--)
			{
				if (tSections[num - 1].m_type == SonicDash.Track.Track.Type.Rails)
				{
					tRailSections.Add(tSections[num - 1]);
					tSections.RemoveAt(num - 1);
				}
				else if (tSections[num - 1].m_type == SonicDash.Track.Track.Type.Enerbeam)
				{
					tEnerbeamSections.Add(tSections[num - 1]);
					tSections.RemoveAt(num - 1);
				}
			}
			tSections.Sort((TemplateSection x, TemplateSection y) => string.Compare(x.name, y.name));
			tRailSections.Sort((TemplateSection x, TemplateSection y) => string.Compare(x.name, y.name));
			tEnerbeamSections.Sort((TemplateSection x, TemplateSection y) => string.Compare(x.name, y.name));
			for (int num2 = 0; num2 < tSections.Count; num2++)
			{
				tSections[num2].gameObject.SetActive(false);
			}
			for (int num3 = 0; num3 < tRailSections.Count; num3++)
			{
				tRailSections[num3].gameObject.SetActive(false);
			}
			for (int num4 = 0; num4 < tEnerbeamSections.Count; num4++)
			{
				tEnerbeamSections[num4].gameObject.SetActive(false);
			}
			if (!m_falseEditor)
			{
				SceneManager.LoadScene(m_gameSceneName, LoadSceneMode.Additive);
				yield return null;
			}
			SceneManager.LoadScene("s_tracks", LoadSceneMode.Additive);
			yield return null;
			TracksManager tManager = Object.FindObjectOfType<TracksManager>();
			TemplateSection[] newSections = new TemplateSection[tSections.Count + m_amountToFill];
			tSections.CopyTo(newSections, 0);
			for (int num5 = 0; num5 < m_amountToFill; num5++)
			{
				newSections[num5 + tSections.Count] = m_fillSection;
			}
			tManager.SetOrderedGameplayForTrack(SonicDash.Track.Track.Type.Main, newSections, true, true);
			if (tRailSections.Count > 0)
			{
				TemplateSection[] array = new TemplateSection[tRailSections.Count];
				tRailSections.CopyTo(array);
				tManager.SetOrderedGameplayForTrack(SonicDash.Track.Track.Type.Rails, array, true, true);
			}
			if (tEnerbeamSections.Count > 0)
			{
				TemplateSection[] array2 = new TemplateSection[tEnerbeamSections.Count];
				tEnerbeamSections.CopyTo(array2);
				tManager.SetOrderedGameplayForTrack(SonicDash.Track.Track.Type.Enerbeam, array2, true, true);
			}
			if (!m_falseEditor)
			{
				GetComponent<GlobalBendShader>().enabled = false;
			}
		}
	}
}
