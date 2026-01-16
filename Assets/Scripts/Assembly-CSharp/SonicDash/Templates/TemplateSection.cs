using System;
using SonicDash.Track;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Templates
{
	public class TemplateSection : MonoBehaviour
	{
		[Flags]
		public enum Themes
		{
			Rings = 1,
			Enemies = 2,
			Orbs = 4
		}

		public SonicDash.Track.Track.Type m_type;

		[HideInInspector]
		public float m_difficultyMin = 1f;

		[HideInInspector]
		public float m_difficultyMax = 1f;

		public TemplateSegment[] m_templateSegments;

		[HideInInspector]
		[SerializeField]
		private Themes m_themes;

		[SerializeField]
		private bool m_isTutorial;

		[SerializeField]
		private bool m_isGroundRails;

		[SerializeField]
		private bool m_isTunnelExit;

		[SerializeField]
		private int m_groupMask;

		public bool IsTutorial
		{
			get
			{
				return m_isTutorial;
			}
		}

		public bool IsGroundRails
		{
			get
			{
				return m_isGroundRails;
			}
		}

		public bool IsTunnelExit
		{
			get
			{
				return m_isTunnelExit;
			}
		}

		public int GroupMask
		{
			get
			{
				return m_groupMask;
			}
		}

		public Themes SectionThemes
		{
			get
			{
				return m_themes;
			}
			set
			{
				m_themes = value;
			}
		}

		public TrackSegment.Type? ContainsJuntion()
		{
			for (int i = 0; i < m_templateSegments.Length; i++)
			{
				if (m_templateSegments[i].IsFork())
				{
					return m_templateSegments[i].m_type;
				}
			}
			return null;
		}

		public bool IsInGroup(TemplateGroups.Group group)
		{
			return ((BitFlags32)GroupMask).isIndexSet((int)group);
		}
	}
}
