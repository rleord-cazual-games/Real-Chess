using UnityEngine;

namespace SonicDash.Templates
{
	public class TemplateSectionList : ScriptableObject
	{
		[SerializeField]
		private TemplateSection[] m_templates;

		public TemplateSection[] Templates
		{
			get
			{
				return m_templates;
			}
		}
	}
}
