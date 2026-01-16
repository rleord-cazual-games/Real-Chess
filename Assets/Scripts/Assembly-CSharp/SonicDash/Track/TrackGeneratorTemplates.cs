using SonicDash.Templates;
using UnityEngine;

namespace SonicDash.Track
{
	public class TrackGeneratorTemplates : MonoBehaviour
	{
		[SerializeField]
		private TemplateGroups.Group m_group;

		private TemplateSectionList m_list;

		public bool IsLoaded { get; private set; }

		public TemplateSectionList TemplateSections
		{
			get
			{
				return m_list;
			}
		}

		private void Start()
		{
			LoadTemplates();
		}

		private void LoadTemplates()
		{
			string path = string.Format("{0}{1}", "Track/", TemplateGroups.GetNameForGroup(m_group));
			m_list = Resources.Load<TemplateSectionList>(path);
			IsLoaded = true;
		}

		public static bool TryLoadTrackTemplatesIntoGenerator(string trackParamter, TrackGenerator generator)
		{
			TemplateGroups.Group group;
			if (TemplateGroups.TryGetGroupForParameter(trackParamter, out group))
			{
				return TryLoadTrackTemplatesIntoGenerator(group, generator);
			}
			return false;
		}

		public static bool TryLoadTrackTemplatesIntoGenerator(TemplateGroups.Group group, TrackGenerator generator)
		{
			if (group != TemplateGroups.Group.Main)
			{
				string path = string.Format("{0}{1}", "Track/", TemplateGroups.GetNameForGroup(group));
				TemplateSectionList templateSectionList = Resources.Load<TemplateSectionList>(path);
				if ((bool)templateSectionList)
				{
					generator.OverrideTemplates(templateSectionList, true);
					return true;
				}
			}
			return false;
		}
	}
}
