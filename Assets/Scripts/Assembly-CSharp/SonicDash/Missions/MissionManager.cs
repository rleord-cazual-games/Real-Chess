using System;
using System.Collections;
using System.Collections.Generic;
using HLPlugin;
using SonicDash.Analytics;
using SonicDash.Inventory;
using SonicDash.UI;
using UnityEngine;

namespace SonicDash.Missions
{
	[Serializable]
	public class MissionManager : MonoSingleton<MissionManager>
	{
		[SerializeField]
		private MissionCriteria[] m_criteria = new MissionCriteria[Enum.GetValues(typeof(MissionCriteria.CriteriaType)).Length];

		private List<Mission> m_missionsA;

		private List<Mission> m_missionsB;

		private List<Mission> m_FTUEMissions;

		private List<Mission> m_CompletedMissions;

		private int m_FTUEMission;

		private int m_ChainAMission;

		private int m_ChainBMission;

		private Mission LastComplete;

		private bool m_active;

		public int NumCriteria
		{
			get
			{
				return (m_criteria != null) ? m_criteria.Length : 0;
			}
		}

		public bool IsActive()
		{
			return m_active;
		}

		private void UpdateIndicies(int missionEnded)
		{
			m_FTUEMission = PlayerState.Instance.FTUEMission;
			if ((missionEnded & 1) != 0)
			{
				m_ChainAMission = PlayerState.Instance.ChainAMission;
			}
			if ((missionEnded & 2) != 0)
			{
				m_ChainBMission = PlayerState.Instance.ChainBMission;
			}
		}

		public bool IsFTUEActive()
		{
			if (m_FTUEMission >= 0 && m_FTUEMission < m_FTUEMissions.Count)
			{
				return true;
			}
			return false;
		}

		public void SetFTUEMission(int index, PlayerStateWriter writer)
		{
			writer.PlayerState.SetFTUEMission(index);
			if (index == 0)
			{
				ResetMissions();
			}
		}

		public void ResetMissions()
		{
			for (int i = 0; i < m_FTUEMissions.Count; i++)
			{
				m_FTUEMissions[i].Reset();
			}
			for (int j = 0; j < m_missionsA.Count; j++)
			{
				m_missionsA[j].Reset();
			}
			for (int k = 0; k < m_missionsB.Count; k++)
			{
				m_missionsB[k].Reset();
			}
		}

		public void Add(Mission mission)
		{
			if (mission != null)
			{
				if (mission.m_IsFTUEMission)
				{
					m_FTUEMissions.Add(mission);
				}
				else if (mission.m_IsChainA)
				{
					m_missionsA.Add(mission);
				}
				else
				{
					m_missionsB.Add(mission);
				}
				mission.gameObject.SetActive(false);
				Sort();
			}
		}

		public void Sort()
		{
			m_missionsA.Sort((Mission mission1, Mission mission2) => mission1.m_ID.CompareTo(mission2.m_ID));
			m_missionsB.Sort((Mission mission1, Mission mission2) => mission1.m_ID.CompareTo(mission2.m_ID));
			m_FTUEMissions.Sort((Mission mission1, Mission mission2) => mission1.m_ID.CompareTo(mission2.m_ID));
		}

		public Mission GetFTUEMission(int index)
		{
			if (index < m_FTUEMissions.Count)
			{
				return m_FTUEMissions[index];
			}
			return null;
		}

		public Mission GetCurrentMission(bool isChainA)
		{
			if (IsFTUEActive())
			{
				if (isChainA)
				{
					return m_FTUEMissions[m_FTUEMission];
				}
				return null;
			}
			if (isChainA)
			{
				if (m_ChainAMission < m_missionsA.Count)
				{
					return m_missionsA[m_ChainAMission];
				}
			}
			else if (m_ChainBMission < m_missionsB.Count)
			{
				return m_missionsB[m_ChainBMission];
			}
			return null;
		}

		public int GetNextMissionIndex(bool isChainA)
		{
			if (IsFTUEActive())
			{
				if (isChainA)
				{
					return PlayerState.Instance.FTUEMission + 1;
				}
				return 0;
			}
			if (isChainA)
			{
				int num = PlayerState.Instance.ChainAMission + 1;
				return (num < m_missionsA.Count) ? num : 0;
			}
			int num2 = PlayerState.Instance.ChainBMission + 1;
			return (num2 < m_missionsB.Count) ? num2 : 0;
		}

		public Mission GetNextMission(bool isChainA)
		{
			if (IsFTUEActive())
			{
				if (isChainA && m_FTUEMission + 1 < m_FTUEMissions.Count)
				{
					return m_FTUEMissions[m_FTUEMission + 1];
				}
				return null;
			}
			if (isChainA)
			{
				int num = m_ChainAMission + 1;
				return m_missionsA[(num < m_missionsA.Count) ? num : 0];
			}
			int num2 = m_ChainBMission + 1;
			return m_missionsB[(num2 < m_missionsB.Count) ? num2 : 0];
		}

		private void Start()
		{
			SortCriteria();
			m_missionsA = new List<Mission>(32);
			m_missionsB = new List<Mission>(32);
			m_FTUEMissions = new List<Mission>(32);
			m_CompletedMissions = new List<Mission>(2);
			HLEventDispatch.RegisterInterest("CutsceneFinished", this);
			HLEventDispatch.RegisterInterest("PlayerStateCreated", this);
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this);
		}

		private void Event_PlayerStateCreated(PlayerStateWriter writer)
		{
			writer.PlayerState.SetFTUEMission(0);
			writer.PlayerState.SetChainAMission(0);
			writer.PlayerState.SetChainBMission(0);
			writer.PlayerState.SetChainAMissionProgress(0);
			writer.PlayerState.SetChainBMissionProgress(0);
			ResetMissions();
			UpdateIndicies(3);
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			UpdateIndicies(3);
		}

		private void Event_CutsceneFinished()
		{
			if (m_active)
			{
				OverlaySystem.Instance.ShowPage(OverlayPageIdentifier.ingame_mission);
			}
		}

		public void StoreAllProgress(PlayerStateWriter writer)
		{
			if (writer == null)
			{
				return;
			}
			if (IsFTUEActive())
			{
				Mission currentMission = GetCurrentMission(true);
				if (currentMission.gameObject.activeSelf)
				{
					currentMission.StoreProgress(writer);
					currentMission.GetProgressFromPlayerState();
					currentMission.gameObject.SetActive(false);
				}
				return;
			}
			Mission currentMission2 = GetCurrentMission(true);
			if (currentMission2.gameObject.activeSelf)
			{
				currentMission2.StoreProgress(writer);
				currentMission2.GetProgressFromPlayerState();
				currentMission2.gameObject.SetActive(false);
			}
			currentMission2 = GetCurrentMission(false);
			if (currentMission2.gameObject.activeSelf)
			{
				currentMission2.StoreProgress(writer);
				currentMission2.GetProgressFromPlayerState();
				currentMission2.gameObject.SetActive(false);
			}
		}

		public void StoreCompletedMissionProgress(PlayerStateWriter writer)
		{
			if (m_CompletedMissions.Count <= 0)
			{
				return;
			}
			bool flag = false;
			if (writer == null)
			{
				writer = new PlayerStateWriter("StoreCompletedMissionProgress");
				flag = true;
			}
			for (int i = 0; i < m_CompletedMissions.Count; i++)
			{
				Mission mission = m_CompletedMissions[i];
				mission.Award(writer);
				mission.gameObject.SetActive(false);
				if (mission.m_IsFTUEMission)
				{
					writer.PlayerState.SetFTUEMission(PlayerState.Instance.FTUEMission + 1);
					Mission nextMission = GetNextMission(true);
					if ((bool)nextMission)
					{
						nextMission.Reset();
					}
					nextMission = GetNextMission(false);
					if ((bool)nextMission)
					{
						nextMission.Reset();
					}
				}
				else if (mission.m_IsChainA)
				{
					writer.PlayerState.SetChainAMission(GetNextMissionIndex(true));
				}
				else
				{
					writer.PlayerState.SetChainBMission(GetNextMissionIndex(false));
				}
				Telemetry.A8_LogMissionComplete(mission);
				Reward component = mission.gameObject.GetComponent<Reward>();
				string text = string.Empty;
				if (component != null)
				{
					text = component.ProductID;
				}
				TrackingEvent.Send("af_achievement_unlocked", new Dictionary<string, string>
				{
					{
						"af_content_type",
						((!mission.m_InOneRun) ? "Persistent" : "Temporary").ToLowerInvariant()
					},
					{
						"af_content_id",
						mission.name.ToLowerInvariant()
					},
					{
						"rewards",
						text.ToLowerInvariant()
					},
					{
						"totalMissionsCompleted",
						MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.MissionsCompleted_TotalProfile).ToString()
					}
				});
				mission = GetNextMission(mission.m_IsChainA);
				if ((bool)mission)
				{
					mission.Reset();
				}
			}
			m_CompletedMissions.Clear();
			if (flag)
			{
				writer.Dispose();
			}
		}

		public void ProcessEndRun(int missionEnded)
		{
			UpdateIndicies(missionEnded);
			Mission currentMission = GetCurrentMission(true);
			currentMission.EndRun();
			currentMission = GetCurrentMission(false);
			if (currentMission != null)
			{
				currentMission.EndRun();
			}
			m_active = false;
		}

		public void Completed(Mission m)
		{
			LastComplete = m;
			m_CompletedMissions.Add(m);
			StartCoroutine(DelayShowMissionCompleted(LastComplete));
		}

		public void Skipped(Mission m)
		{
			m_CompletedMissions.Add(m);
		}

		private IEnumerator DelayShowMissionCompleted(Mission mission)
		{
			float delay = 0f;
			if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.ingame_switch))
			{
				delay = 4f;
			}
			if ((float)MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_Run) < 4000f)
			{
				delay = (float)(4000 - MonoSingleton<PlayerStats>.Instance.GetStat(PlayerStats.Stat.TimeRun_Run)) / 1000f;
			}
			if (delay > 0f)
			{
				yield return new WaitForSeconds(delay);
			}
			HLEventDispatch.GenerateEvent("ShowMissionCompleted", mission);
		}

		public bool PrepareForResults()
		{
			bool flag = false;
			Mission currentMission = GetCurrentMission(true);
			if (currentMission != null && currentMission.IsComplete())
			{
				flag = true;
			}
			currentMission = GetCurrentMission(false);
			if (currentMission != null && currentMission.IsComplete())
			{
				flag = true;
			}
			if (!flag)
			{
				ProcessEndRun(3);
			}
			return flag;
		}

		public void StartMissions()
		{
			m_CompletedMissions.Clear();
			m_active = true;
			if (IsFTUEActive())
			{
				Mission currentMission = GetCurrentMission(true);
				if (currentMission != null)
				{
					currentMission.StartMission();
				}
				return;
			}
			Mission currentMission2 = GetCurrentMission(true);
			if (currentMission2 != null)
			{
				currentMission2.StartMission();
			}
			currentMission2 = GetCurrentMission(false);
			if (currentMission2 != null)
			{
				currentMission2.StartMission();
			}
		}

		public void EndMissions(PlayerStateWriter writer)
		{
			StoreCompletedMissionProgress(writer);
			StoreAllProgress(writer);
		}

		public bool LastCompleteChainA()
		{
			if (LastComplete != null)
			{
				return LastComplete.m_IsChainA;
			}
			return true;
		}

		public void GetOverallMissionProgress(out int completed, out int total)
		{
			total = m_missionsA.Count + m_missionsB.Count + m_FTUEMissions.Count;
			completed = 0;
			for (int i = 0; i < m_FTUEMissions.Count; i++)
			{
				completed += (m_FTUEMissions[i].Complete ? 1 : 0);
			}
			for (int j = 0; j < m_missionsA.Count; j++)
			{
				completed += (m_missionsA[j].Complete ? 1 : 0);
			}
			for (int k = 0; k < m_missionsA.Count; k++)
			{
				completed += (m_missionsB[k].Complete ? 1 : 0);
			}
		}

		public void AddNewCriteria()
		{
			AddCriteria(new MissionCriteria("criteria_" + NumCriteria));
		}

		public void SortCriteria()
		{
			if (m_criteria != null)
			{
				Array.Sort(m_criteria);
			}
		}

		public string GetCriteriaKey(int criteriaIndex)
		{
			if (criteriaIndex >= 0 && criteriaIndex < m_criteria.Length)
			{
				return m_criteria[criteriaIndex].Key;
			}
			return null;
		}

		public MissionCriteria GetCriteriaByIndex(int criteriaIndex)
		{
			if (criteriaIndex >= 0 && criteriaIndex < m_criteria.Length)
			{
				return m_criteria[criteriaIndex];
			}
			return null;
		}

		public MissionCriteria FindMissionCriteria(string keyValue)
		{
			if (m_criteria != null)
			{
				MissionCriteria value = new MissionCriteria(keyValue);
				int criteriaIndex = Array.BinarySearch(m_criteria, value);
				return GetCriteriaByIndex(criteriaIndex);
			}
			return null;
		}

		public MissionCriteria FindMissionCriteriaByType(MissionCriteria.CriteriaType criteriaType)
		{
			if (m_criteria != null)
			{
				int i;
				for (i = 0; i < m_criteria.Length && m_criteria[i].Type != criteriaType; i++)
				{
				}
				return GetCriteriaByIndex(i);
			}
			return null;
		}

		public void AddCriteria(MissionCriteria criteria)
		{
			if (m_criteria != null)
			{
				int num = Array.BinarySearch(m_criteria, criteria);
				if (num < 0)
				{
					int num2 = m_criteria.Length;
					MissionCriteria[] array = new MissionCriteria[num2 + 1];
					m_criteria.CopyTo(array, 0);
					m_criteria = array;
					m_criteria[num2] = criteria;
				}
				else
				{
					m_criteria[num] = criteria;
				}
			}
			else
			{
				m_criteria = new MissionCriteria[1];
				m_criteria[0] = criteria;
			}
		}

		public bool RemoveCriteria(MissionCriteria criteria)
		{
			int num = Array.BinarySearch(m_criteria, criteria);
			if (num >= 0 && num < m_criteria.Length)
			{
				MissionCriteria[] array = new MissionCriteria[m_criteria.Length - 1];
				if (num > 0)
				{
					Array.ConstrainedCopy(m_criteria, 0, array, 0, num);
				}
				if (num < m_criteria.Length - 1)
				{
					Array.ConstrainedCopy(m_criteria, num + 1, array, num, m_criteria.Length - 1 - num);
				}
				m_criteria = array;
				return true;
			}
			return false;
		}
	}
}
