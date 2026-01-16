using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using SonicDash.Templates;
using SonicDash.Utils;
using UnityEngine;

namespace SonicDash.Track
{
	public class TrackGenerator : MonoBehaviour
	{
		public enum GenerationType
		{
			Normal = 0,
			OrderedTrack = 1,
			SpecificSection = 2
		}

		private Track m_track;

		private GenerationType m_generationType;

		private GenerationType m_nextGenerationType;

		private List<TemplateSection> m_allSections = new List<TemplateSection>();

		private TemplateSectionList m_templates;

		private List<TemplateSection> m_currentDifficultyAvailableSections = new List<TemplateSection>();

		private List<TemplateSection> m_currentDifficultyUsedSections = new List<TemplateSection>();

		private List<TemplateSection> m_currentDifficultTunnelExitsSections = new List<TemplateSection>();

		private List<TemplateSection> m_currentDifficultyGroundRailsSections = new List<TemplateSection>();

		private TemplateSection[] m_orderedTrack;

		private TemplateSection m_specificSection;

		private int m_remainingSpecificSectionsToGenerate;

		private bool m_resetSegmentIndexWhenReturningToNormal;

		private bool m_pendingForcedRegeneration;

		private static float s_currentGenerationDifficulty = 1f;

		private static float s_nextGenerationDifficulty = 1f;

		private float m_currentAvailableSectionsDifficulty = 1f;

		private int m_currentSectionsIndex;

		private int m_currentSegmentIndex;

		private int m_currentSpecificSegmentIndex;

		private int m_currentOrderedSectionsIndex;

		private int m_currentOrderedSegmentIndex;

		private BitFlags32 m_possibleThemes = 0;

		[DefaultValue(false)]
		public bool IsLoaded { get; private set; }

		public static float CurrentDifficulty
		{
			get
			{
				return s_currentGenerationDifficulty;
			}
		}

		public GenerationType CurrentGenerationType
		{
			get
			{
				return m_generationType;
			}
		}

		public GenerationType NextGenerationType
		{
			get
			{
				return m_nextGenerationType;
			}
		}

		public static void ChangeDifficulty(float newDifficulty)
		{
			s_nextGenerationDifficulty = newDifficulty;
		}

		public void Reset(bool isOrdered)
		{
			m_currentSectionsIndex = 0;
			m_currentSegmentIndex = 0;
			m_currentSpecificSegmentIndex = 0;
			m_currentOrderedSectionsIndex = 0;
			m_currentOrderedSegmentIndex = 0;
			m_pendingForcedRegeneration = false;
			m_currentDifficultyUsedSections.Clear();
			if (!isOrdered)
			{
				UpdateForNewDifficulty(s_currentGenerationDifficulty, false);
			}
			else
			{
				SetGenerationToOrdered(m_orderedTrack, true, true);
			}
			m_track.Clear();
		}

		public void StartNextSection()
		{
			if (s_currentGenerationDifficulty != s_nextGenerationDifficulty || m_currentAvailableSectionsDifficulty != s_nextGenerationDifficulty)
			{
				UpdateForNewDifficulty(s_nextGenerationDifficulty, false);
				m_currentSectionsIndex = 0;
				m_currentSegmentIndex = 0;
			}
			else
			{
				m_currentSectionsIndex++;
				if (m_currentSectionsIndex >= m_currentDifficultyAvailableSections.Count)
				{
					UpdateForNewDifficulty(s_currentGenerationDifficulty, true);
					m_currentSectionsIndex = 0;
				}
			}
			m_currentSegmentIndex = 0;
		}

		public void SetGenerationToNormal(bool forceNow)
		{
			m_nextGenerationType = GenerationType.Normal;
			if (forceNow)
			{
				m_generationType = m_nextGenerationType;
				if (s_currentGenerationDifficulty != s_nextGenerationDifficulty)
				{
					UpdateForNewDifficulty(s_nextGenerationDifficulty, false);
				}
			}
			if (m_resetSegmentIndexWhenReturningToNormal)
			{
				m_currentSegmentIndex = 0;
			}
		}

		public void SetGenerationToOrdered(TemplateSection[] orderedTrack, bool forceNow, bool resetToBeginning)
		{
			m_nextGenerationType = GenerationType.OrderedTrack;
			if (forceNow)
			{
				m_generationType = m_nextGenerationType;
			}
			if (orderedTrack != null)
			{
				m_orderedTrack = orderedTrack;
			}
			if (resetToBeginning)
			{
				m_currentOrderedSectionsIndex = 0;
				m_currentOrderedSegmentIndex = 0;
			}
		}

		public void SetGenerationToSpecific(TemplateSection specificSection, int amount, bool forceNow, bool resetToBeginning, bool resetSegmentIndexWhenReturningToNormal)
		{
			m_nextGenerationType = GenerationType.SpecificSection;
			m_remainingSpecificSectionsToGenerate = amount;
			m_resetSegmentIndexWhenReturningToNormal = resetSegmentIndexWhenReturningToNormal;
			if (forceNow)
			{
				m_generationType = m_nextGenerationType;
			}
			m_specificSection = specificSection;
			if (resetToBeginning)
			{
				m_currentSpecificSegmentIndex = 0;
			}
		}

		public void GenerateGroundRails()
		{
			if (m_currentDifficultyGroundRailsSections.Count != 0)
			{
				int index = Random.Range(0, m_currentDifficultyGroundRailsSections.Count);
				SetGenerationToSpecific(m_currentDifficultyGroundRailsSections[index], 1, false, true, false);
			}
		}

		public void GenerateTunnelExit()
		{
			int index = Random.Range(0, m_currentDifficultTunnelExitsSections.Count);
			SetGenerationToSpecific(m_currentDifficultTunnelExitsSections[index], 1, false, true, true);
		}

		public IEnumerator GenerateNextSegment(TrackPiece.Lane lane, Pair<TemplateSection, TemplateSegment> result, bool restrictGaps, bool blocking)
		{
			int requiredLength = 0;
			if (m_generationType == GenerationType.SpecificSection)
			{
				yield return StartCoroutine(GenerateNextSegmentSpecificSection(lane, result, restrictGaps, blocking));
				requiredLength = m_currentSpecificSegmentIndex;
			}
			else if (m_generationType == GenerationType.OrderedTrack)
			{
				yield return StartCoroutine(GenerateNextSegmentOrderedTrack(lane, result, restrictGaps, blocking));
				requiredLength = m_currentOrderedSegmentIndex;
			}
			else
			{
				yield return StartCoroutine(GenerateNextSegmentNormal(lane, result, restrictGaps, blocking));
				requiredLength = m_currentSegmentIndex;
			}
			if (result.First.m_templateSegments.Length != requiredLength)
			{
				yield break;
			}
			if (m_generationType == GenerationType.SpecificSection)
			{
				m_remainingSpecificSectionsToGenerate--;
				if (m_remainingSpecificSectionsToGenerate == 0)
				{
					SetGenerationToNormal(false);
				}
			}
			if (m_generationType != m_nextGenerationType)
			{
				m_generationType = m_nextGenerationType;
			}
			if (m_generationType == GenerationType.Normal && (s_currentGenerationDifficulty != s_nextGenerationDifficulty || m_pendingForcedRegeneration))
			{
				UpdateForNewDifficulty(s_nextGenerationDifficulty, false);
			}
		}

		private IEnumerator GenerateNextSegmentSpecificSection(TrackPiece.Lane lane, Pair<TemplateSection, TemplateSegment> result, bool restrictGaps, bool blocking)
		{
			result.First = m_specificSection;
			if (result.First.m_templateSegments.Length == m_currentSpecificSegmentIndex)
			{
				m_currentSpecificSegmentIndex = 0;
			}
			if (m_currentSpecificSegmentIndex == 0)
			{
				m_track.StartSection(result.First.name, lane);
			}
			result.Second = result.First.m_templateSegments[m_currentSpecificSegmentIndex];
			yield return StartCoroutine(m_track.CreateNextSegmentLike(result.First, result.Second, lane, restrictGaps, blocking));
			if (result.Second.IsFork())
			{
				m_pendingForcedRegeneration = true;
			}
			m_currentSpecificSegmentIndex++;
		}

		private IEnumerator GenerateNextSegmentOrderedTrack(TrackPiece.Lane lane, Pair<TemplateSection, TemplateSegment> result, bool restrictGaps, bool blocking)
		{
			result.First = m_orderedTrack[m_currentOrderedSectionsIndex];
			if (result.First.m_templateSegments.Length == m_currentOrderedSegmentIndex)
			{
				m_currentOrderedSectionsIndex = ++m_currentOrderedSectionsIndex % m_orderedTrack.Length;
				result.First = m_orderedTrack[m_currentOrderedSectionsIndex];
				m_currentOrderedSegmentIndex = 0;
			}
			if (m_currentOrderedSegmentIndex == 0 || m_track.m_sections.Count == 0)
			{
				m_track.StartSection(result.First.name, lane);
			}
			result.Second = result.First.m_templateSegments[m_currentOrderedSegmentIndex];
			yield return StartCoroutine(m_track.CreateNextSegmentLike(result.First, result.Second, lane, restrictGaps, blocking));
			m_currentOrderedSegmentIndex++;
		}

		private IEnumerator GenerateNextSegmentNormal(TrackPiece.Lane lane, Pair<TemplateSection, TemplateSegment> result, bool restrictGaps, bool blocking)
		{
			result.First = m_currentDifficultyAvailableSections[m_currentSectionsIndex];
			if (result.First.m_templateSegments.Length == m_currentSegmentIndex)
			{
				StartNextSection();
				result.First = m_currentDifficultyAvailableSections[m_currentSectionsIndex];
			}
			if (m_currentSegmentIndex == 0)
			{
				m_track.StartSection(result.First.name, lane);
			}
			result.Second = result.First.m_templateSegments[m_currentSegmentIndex];
			yield return StartCoroutine(m_track.CreateNextSegmentLike(result.First, result.Second, lane, restrictGaps, blocking));
			m_currentSegmentIndex++;
			if (result.First.m_templateSegments.Length == m_currentSegmentIndex)
			{
				m_currentDifficultyUsedSections.Add(result.First);
			}
		}

		public void DespawnFirstSegment()
		{
			m_track.DespawnSegmentAtIndex(0);
		}

		public void OverrideTemplates(TemplateSectionList templates, bool regenerateCurrentAvailableSections)
		{
			m_templates = templates;
			m_allSections.Clear();
			m_allSections.AddRange(m_templates.Templates);
			if (regenerateCurrentAvailableSections)
			{
				UpdateForNewDifficulty(CurrentDifficulty, true);
			}
			else
			{
				m_pendingForcedRegeneration = true;
			}
		}

		public void UseStandardTemplates(bool regenerateCurrentAvailableSections)
		{
			m_templates = GetComponent<TrackGeneratorTemplates>().TemplateSections;
			m_allSections.Clear();
			m_allSections.AddRange(m_templates.Templates);
			if (regenerateCurrentAvailableSections)
			{
				UpdateForNewDifficulty(CurrentDifficulty, true);
			}
			else
			{
				m_pendingForcedRegeneration = true;
			}
		}

		private void Start()
		{
			m_track = GetComponent<Track>();
			m_templates = GetComponent<TrackGeneratorTemplates>().TemplateSections;
			m_allSections.Clear();
			m_allSections.AddRange(m_templates.Templates);
			IsLoaded = true;
		}

		private void RemoveLowLevelSectionsFromUsedSections(float difficultyLevel)
		{
			for (int num = m_currentDifficultyUsedSections.Count - 1; num >= 0; num--)
			{
				if (m_currentDifficultyUsedSections[num].m_difficultyMax < difficultyLevel)
				{
					m_currentDifficultyUsedSections.RemoveAt(num);
				}
			}
		}

		private void GenerateCurrentSections(float difficultyLevel, bool changedDifficulty, bool ignoredUsed)
		{
			m_currentDifficultyAvailableSections.Clear();
			m_currentDifficultyGroundRailsSections.Clear();
			m_currentDifficultTunnelExitsSections.Clear();
			m_possibleThemes.clear();
			TemplateSection.Themes[] values = EnumUtilities.GetValues<TemplateSection.Themes>();
			if (changedDifficulty)
			{
				m_currentDifficultyUsedSections.Clear();
			}
			else
			{
				RemoveLowLevelSectionsFromUsedSections(difficultyLevel);
			}
			for (int i = 0; i < m_allSections.Count; i++)
			{
				if (!(m_allSections[i].m_difficultyMin <= difficultyLevel) || !(m_allSections[i].m_difficultyMax >= difficultyLevel) || (!ignoredUsed && m_currentDifficultyUsedSections.Contains(m_allSections[i])))
				{
					continue;
				}
				if (m_allSections[i].IsGroundRails)
				{
					m_currentDifficultyGroundRailsSections.Add(m_allSections[i]);
				}
				else if (m_allSections[i].IsTunnelExit)
				{
					m_currentDifficultTunnelExitsSections.Add(m_allSections[i]);
				}
				else
				{
					m_currentDifficultyAvailableSections.Add(m_allSections[i]);
				}
				for (int j = 0; j < values.Length; j++)
				{
					if (!m_possibleThemes.isSet((int)values[j]) && (m_allSections[i].SectionThemes & values[j]) == values[j])
					{
						m_possibleThemes.set((int)values[j], true);
					}
				}
			}
			int num = m_possibleThemes.numberOfSetBits();
			int nthSetBit = Random.Range(0, num + 1);
			int maskFromNthSetBit = m_possibleThemes.getMaskFromNthSetBit(nthSetBit);
			nthSetBit = 0;
			if (nthSetBit == num && m_currentDifficultyAvailableSections.Count == 0)
			{
				if (!ignoredUsed)
				{
					GenerateCurrentSections(difficultyLevel, false, true);
				}
				return;
			}
			for (int num2 = m_currentDifficultyAvailableSections.Count - 1; num2 >= 0; num2--)
			{
				if (((uint)m_currentDifficultyAvailableSections[num2].SectionThemes & (uint)maskFromNthSetBit) != (uint)maskFromNthSetBit)
				{
					m_currentDifficultyAvailableSections.RemoveAt(num2);
				}
			}
			if (m_currentDifficultyAvailableSections.Count == 0)
			{
				if (!ignoredUsed)
				{
					GenerateCurrentSections(difficultyLevel, false, true);
				}
			}
			else
			{
				m_currentAvailableSectionsDifficulty = difficultyLevel;
			}
		}

		private void log(string text)
		{
		}

		private void UpdateForNewDifficulty(float newDifficulty, bool ignoredUsed)
		{
			bool changedDifficulty = false;
			if (newDifficulty != s_currentGenerationDifficulty)
			{
				changedDifficulty = true;
			}
			s_currentGenerationDifficulty = newDifficulty;
			m_pendingForcedRegeneration = false;
			if (ignoredUsed)
			{
				m_currentDifficultyUsedSections.Clear();
			}
			GenerateCurrentSections(s_currentGenerationDifficulty, changedDifficulty, ignoredUsed);
			Utilities.Shuffle(m_currentDifficultyAvailableSections);
			Utilities.Shuffle(m_currentDifficultyGroundRailsSections);
			Utilities.Shuffle(m_currentDifficultTunnelExitsSections);
			m_currentSectionsIndex = 0;
			m_currentSegmentIndex = 0;
		}
	}
}
