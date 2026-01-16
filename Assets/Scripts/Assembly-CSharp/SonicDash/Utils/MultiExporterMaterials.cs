using UnityEngine;

namespace SonicDash.Utils
{
	public class MultiExporterMaterials : MonoBehaviour
	{
		public string m_suffix = string.Empty;

		public Material[] m_originalMaterials;

		public Material[] m_replacementMaterials;
	}
}
