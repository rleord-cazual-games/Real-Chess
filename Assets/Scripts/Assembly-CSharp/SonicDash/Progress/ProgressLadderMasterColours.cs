using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonicDash.Progress
{
	public class ProgressLadderMasterColours : MonoBehaviour
	{
		[Serializable]
		public class ProgressLadderPanelColours
		{
			public Color m_cornerEdgeColour = Color.black;

			public Color m_cornerInnerColour = Color.black;

			public Sprite m_backgroundTexture;

			public Color m_backgroundFadeStart = Color.black;

			public Color m_backgroundFadeEnd = Color.black;

			public Color m_borderColour = Color.black;

			public Material m_keyImageShader;

			public Color m_keyImageTint = Color.black;
		}

		[Serializable]
		public class ProgressLadderRewardColours
		{
			public Color m_edgeColour = Color.black;

			public Color m_innerColour = Color.black;

			public Color m_dropShadowColour = Color.black;

			public Material m_prizeBoxMaterial;

			public Color m_prizeBoxTint = Color.black;
		}

		[Serializable]
		public class ProgressLadderTextColours
		{
			public Color m_TextColour = Color.white;
		}

		[Serializable]
		public class ProgressLadderPanelColoursListElement
		{
			public string m_name;

			public ProgressLadderDisplayItem.ElementState state;

			public ProgressLadderPanelColours colours;
		}

		[Serializable]
		public class ProgressLadderRewardColoursListElement
		{
			public string m_name;

			public ProgressLadderDisplayItem.ElementState state;

			public ProgressLadderRewardColours colours;
		}

		[Serializable]
		public class ProgressLadderTextColoursListElement
		{
			public string m_name;

			public ProgressLadderDisplayItem.ElementState state;

			public ProgressLadderTextColours colours;
		}

		[SerializeField]
		private List<ProgressLadderPanelColoursListElement> m_defaultPanelColours;

		[SerializeField]
		private List<ProgressLadderRewardColoursListElement> m_defaultRewardColours;

		[SerializeField]
		private List<ProgressLadderTextColoursListElement> m_defaultTextColours;

		public List<ProgressLadderPanelColoursListElement> GetDefaultPanelColours()
		{
			return m_defaultPanelColours;
		}

		public List<ProgressLadderRewardColoursListElement> GeDefaultRewardColours()
		{
			return m_defaultRewardColours;
		}

		public List<ProgressLadderTextColoursListElement> GeDefaultTextColours()
		{
			return m_defaultTextColours;
		}
	}
}
