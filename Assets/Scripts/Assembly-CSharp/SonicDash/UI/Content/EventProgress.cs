using System.Collections.Generic;
using Hardlight.Localisation;
using SonicDash.Events;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class EventProgress : MonoBehaviour
	{
		[SerializeField]
		private GameObject m_progress;

		[SerializeField]
		private Text m_labelText;

		[SerializeField]
		private GameObject m_percentage;

		[SerializeField]
		private Text m_percentageText;

		[SerializeField]
		private GameObject m_completed;

		[SerializeField]
		private GameObject m_dailyIcon;

		[SerializeField]
		private GameObject m_progressIcon;

		[SerializeField]
		private GameObject m_globalIcon;

		[SerializeField]
		private GameObject m_inProgressCircle;

		[SerializeField]
		private GameObject m_completedCircle;

		[SerializeField]
		private GameObject m_dailyTargetText;

		[SerializeField]
		private GameObject m_progressTargetText;

		[SerializeField]
		private GameObject m_globalTargetText;

		[SerializeField]
		private GameObject m_rewardProgressMarkerPrefab;

		[SerializeField]
		private Transform m_rewardProgressMarkerParent;

		private List<GameObject> m_rewardProgressMarkers;

		private SonicDash.Events.Event m_lastEventProcessed;

		public int NumEventProgressRewards
		{
			get
			{
				if (EventInfo.Event == null)
				{
					return 0;
				}
				return EventInfo.Event.GetNumProgressRewards();
			}
			set
			{
			}
		}

		private void OnEnable()
		{
			Refresh();
		}

		public void Refresh()
		{
			SonicDash.Events.Event obj = EventInfo.Event;
			if (obj == null)
			{
				obj = MonoSingleton<EventsController>.Instance.GetLastEventRun();
			}
			if (obj == null)
			{
				return;
			}
			if (m_progress != null)
			{
				Image component = m_progress.GetComponent<Image>();
				component.fillAmount = CalculateRewardProgressBarFill(obj);
			}
			ManageRewardProgressMarkers(obj);
			if (m_labelText != null)
			{
				m_labelText.text = obj.Info;
			}
			float num = obj.PercentageComplete();
			if (num >= 100f)
			{
				if (m_completed != null)
				{
					m_completed.SetActive(true);
				}
				m_percentage.gameObject.SetActive(false);
				if (m_inProgressCircle != null)
				{
					m_inProgressCircle.SetActive(false);
				}
				if (m_completedCircle != null)
				{
					m_completedCircle.SetActive(true);
				}
			}
			else
			{
				if (m_completed != null)
				{
					m_completed.SetActive(false);
				}
				if (m_percentage != null)
				{
					string format = HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_PROGRESS_PERCENTAGE);
					m_percentageText.text = string.Format(format, (int)num);
					m_percentage.gameObject.SetActive(true);
				}
				if (m_inProgressCircle != null)
				{
					m_inProgressCircle.SetActive(true);
				}
				if (m_completedCircle != null)
				{
					m_completedCircle.SetActive(false);
				}
			}
			if (m_dailyIcon != null)
			{
				m_dailyIcon.SetActive(obj.EventClassification == EventDefinition.Classification.Daily);
			}
			if (m_progressIcon != null)
			{
				m_progressIcon.SetActive(obj.EventClassification == EventDefinition.Classification.Progress);
			}
			if (m_globalIcon != null)
			{
				m_globalIcon.SetActive(obj.EventClassification == EventDefinition.Classification.Global);
			}
			if (m_dailyTargetText != null)
			{
				m_dailyTargetText.SetActive(obj.EventClassification == EventDefinition.Classification.Daily);
			}
			if (m_progressTargetText != null)
			{
				m_progressTargetText.SetActive(obj.EventClassification == EventDefinition.Classification.Progress);
			}
			if (m_globalTargetText != null)
			{
				m_globalTargetText.SetActive(obj.EventClassification == EventDefinition.Classification.Global);
			}
		}

		private void ManageRewardProgressMarkers(SonicDash.Events.Event theEvent)
		{
			CreateRewardMarkers(theEvent);
			for (int i = 0; i < NumEventProgressRewards; i++)
			{
				UpdateRewardMarkerContent(m_rewardProgressMarkers[i], theEvent, i);
			}
		}

		private void CreateRewardMarkers(SonicDash.Events.Event theEvent)
		{
			if (m_lastEventProcessed == theEvent)
			{
				return;
			}
			if (m_rewardProgressMarkers == null)
			{
				m_rewardProgressMarkers = new List<GameObject>();
			}
			else
			{
				for (int i = 0; i < m_rewardProgressMarkers.Count; i++)
				{
					Object.Destroy(m_rewardProgressMarkers[i]);
				}
				m_rewardProgressMarkers.Clear();
			}
			for (int j = 0; j < NumEventProgressRewards; j++)
			{
				GameObject gameObject = Object.Instantiate(m_rewardProgressMarkerPrefab, Vector3.zero, Quaternion.identity);
				gameObject.transform.SetParent(m_rewardProgressMarkerParent, false);
				EventRewardProgressMarker component = gameObject.GetComponent<EventRewardProgressMarker>();
				if (component != null)
				{
					component.RewardIndex = j + 1;
				}
				m_rewardProgressMarkers.Add(gameObject);
			}
			m_lastEventProcessed = theEvent;
		}

		private void UpdateRewardMarkerContent(GameObject obj, SonicDash.Events.Event theEvent, int index)
		{
			if (!(obj != null))
			{
				return;
			}
			EventReward progressReward = theEvent.GetProgressReward(index);
			obj.SetActive(progressReward != null);
			int numEventProgressRewards = NumEventProgressRewards;
			if (progressReward != null)
			{
				float threshold = (float)Mathf.Min(index + 1, numEventProgressRewards) / (float)numEventProgressRewards;
				SetMarkerPosition(obj, threshold);
				bool flag = theEvent.IsProgressRewardAwarded(index);
				Transform transform = obj.transform.Find("Complete Fill");
				if (transform != null)
				{
					transform.gameObject.SetActive(flag);
				}
				Transform transform2 = obj.transform.Find("In Progress Fill");
				if (transform2 != null)
				{
					transform2.gameObject.SetActive(!flag);
				}
			}
		}

		private void SetMarkerPosition(GameObject obj, float threshold)
		{
			RectTransform component = obj.GetComponent<RectTransform>();
			if (component != null)
			{
				component.anchorMin = new Vector2(threshold, component.anchorMin.y);
				component.anchorMax = new Vector2(threshold, component.anchorMax.y);
			}
		}

		private float CalculateRewardProgressBarFill(SonicDash.Events.Event theEvent)
		{
			float result = 0f;
			if (theEvent != null && m_progress != null)
			{
				float num = theEvent.PercentageComplete() * 0.01f;
				int numEventProgressRewards = NumEventProgressRewards;
				for (int i = 0; i < numEventProgressRewards; i++)
				{
					EventReward progressReward = theEvent.GetProgressReward(i);
					int num2 = i + 1;
					if (progressReward == null)
					{
						continue;
					}
					float num3 = (float)progressReward.Threshold / (float)theEvent.Target;
					if (!(num3 >= num))
					{
						continue;
					}
					int b = Mathf.Min(num2 - 1, numEventProgressRewards);
					b = Mathf.Max(0, b);
					float num4 = (float)b / (float)numEventProgressRewards;
					float num5 = (float)Mathf.Min(num2, numEventProgressRewards) / (float)numEventProgressRewards;
					float num6 = num5 - num4;
					float num7 = 0f;
					int num8 = Mathf.Max(0, i - 1);
					if (i != num8)
					{
						EventReward progressReward2 = theEvent.GetProgressReward(num8);
						if (progressReward2 != null)
						{
							float num9 = (float)progressReward2.Threshold / (float)theEvent.Target;
							num7 = (num - num9) / (num3 - num9);
							num7 = Mathf.Clamp01(num7);
						}
					}
					else
					{
						num7 = num / num3;
						num7 = Mathf.Clamp01(num7);
					}
					result = num4 + num6 * num7;
					break;
				}
			}
			return result;
		}
	}
}
