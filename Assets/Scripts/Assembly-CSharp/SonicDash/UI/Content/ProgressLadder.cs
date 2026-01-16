using System;
using System.Collections;
using System.Collections.Generic;
using SonicDash.Progress;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SonicDash.UI.Content
{
	public class ProgressLadder : MonoBehaviour
	{
		public enum DisplayEntryType
		{
			None = 0,
			First = 1,
			End = 2,
			ItemDisplay = 3
		}

		[Serializable]
		public class ProgressLadderPrefab
		{
			public string m_name = "ProgressPrefab";

			public DisplayEntryType m_itemType;

			public int m_itemCount;

			public GameObject m_prefab;

			public int m_slotSize = 1;
		}

		public static int s_maxRewards = 2;

		[SerializeField]
		private RectTransform m_scrollContainer;

		[SerializeField]
		private ScrollRect m_scrollRect;

		[SerializeField]
		private RectTransform m_clipArea;

		[SerializeField]
		private UIScrollRectFocus m_rectFocus;

		[SerializeField]
		private List<ProgressLadderPrefab> prefabList = new List<ProgressLadderPrefab>();

		[SerializeField]
		public GameObject m_levelAchievedFxPrefab;

		[SerializeField]
		private bool m_allowOptimisation;

		[SerializeField]
		private UnityEvent m_onLevelUp_Started;

		[SerializeField]
		private UnityEvent m_onLevelUp_Complete;

		[SerializeField]
		private AudioSource m_progressTickerSound;

		[SerializeField]
		private AudioSource m_levelUpSound;

		[SerializeField]
		private AudioSource m_rewardSound;

		[SerializeField]
		private float m_initialDisplayItemY;

		[SerializeField]
		private float m_singleLevelFillSpeedSeconds = 1f;

		[SerializeField]
		private float m_levelUpAnimationLength = 1.5f;

		private bool m_levelUpAnimationInProgress;

		private bool m_audioTickerPlaying;

		private bool m_audioEnabled = true;

		private List<ProgressLadderItem> m_progressLadderItemList = new List<ProgressLadderItem>();

		private List<ProgressLadderDisplayItem> m_generatedProgressList = new List<ProgressLadderDisplayItem>();

		public Material m_progressBarMaterial;

		private float m_offset;

		[SerializeField]
		private float m_chevronAnimationSpeed = 1f;

		private Vector3[] panelCorners = new Vector3[4];

		private Vector3[] elementCorners = new Vector3[4];

		public bool IsAddFriendAvailable
		{
			get
			{
				return ServerDispatch.IsAddFriendAvailable();
			}
			set
			{
			}
		}

		private void Awake()
		{
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this, HLEventDispatch.Priority.Low);
			m_audioEnabled = MonoSingleton<GlobalSettings>.Instance.SfxVolume > 0f;
			GenerateMenuContent();
		}

		private void Update()
		{
			if ((bool)m_progressBarMaterial)
			{
				float num = 0f;
				if (m_generatedProgressList != null && m_generatedProgressList.Count > 0)
				{
					Vector3[] array = new Vector3[4];
					m_generatedProgressList[0].m_rectTranform.GetWorldCorners(array);
					num = array[0].y;
				}
				m_progressBarMaterial.SetFloat("_ScrollOffset", m_offset + num);
			}
			m_offset += m_chevronAnimationSpeed * Time.deltaTime;
			m_offset -= (int)m_offset;
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			GenerateMenuContent();
			CenterOnLevel(MonoSingleton<ProgressLadderManager>.Instance.GetLevelForXp(PlayerState.Instance.ProgressLadderAnimatedXPAmount), true);
		}

		public void PageEnter()
		{
			m_audioEnabled = MonoSingleton<GlobalSettings>.Instance.SfxVolume > 0f;
			if (MonoSingleton<ProgressLadderManager>.Instance != null)
			{
				MonoSingleton<ProgressLadderManager>.Instance.UpdatePrizeBoxImages();
				StartCoroutine(OptimiseListDisplay(m_clipArea));
				StartProgressAnimation(m_progressLadderItemList);
				MonoSingleton<ProgressLadderFriendsListManager>.Instance.PopulateFriendsList();
			}
		}

		public void PageExit()
		{
			StopAllCoroutines();
			SetInfoOverlayInteractability(true);
			MonoSingleton<ProgressLadderFriendsListManager>.Instance.StopUpdatingFriends();
			m_progressTickerSound.Stop();
			m_audioTickerPlaying = false;
		}

		public void GenerateMenuContent()
		{
			if (MonoSingleton<ProgressLadderManager>.Instance != null)
			{
				m_progressLadderItemList = MonoSingleton<ProgressLadderManager>.Instance.ProgressLadderItemList;
				PopulateList(m_progressLadderItemList);
			}
		}

		private void PopulateList(List<ProgressLadderItem> progressLadderItemList)
		{
			ClearDisplayItems();
			float num = m_initialDisplayItemY;
			for (int i = 0; i < progressLadderItemList.Count; i++)
			{
				DisplayEntryType prefabType = DisplayEntryType.ItemDisplay;
				if (i == 0)
				{
					prefabType = DisplayEntryType.First;
				}
				else if (i == progressLadderItemList.Count - 1)
				{
					prefabType = DisplayEntryType.End;
				}
				float displaySlotSize = 1f;
				GameObject bestPrefab = GetBestPrefab(progressLadderItemList[i], prefabType, out displaySlotSize);
				GameObject gameObject = UnityEngine.Object.Instantiate(bestPrefab);
				gameObject.transform.SetParent(m_scrollContainer.transform, false);
				RectTransform rectTransform = (RectTransform)gameObject.transform;
				num += rectTransform.sizeDelta.y;
				rectTransform.anchoredPosition = new Vector2(0f, num);
				rectTransform.localScale = new Vector3(1f, 1f, 1f);
				ProgressLadderDisplayItem component = gameObject.GetComponent<ProgressLadderDisplayItem>();
				component.Setup(i, progressLadderItemList[i], PlayerState.Instance.ProgressLadderAnimatedXPAmount, displaySlotSize);
				gameObject.SetActive(false);
				m_generatedProgressList.Add(component);
			}
			if (m_scrollContainer != null)
			{
				m_scrollContainer.sizeDelta = new Vector2(m_scrollContainer.sizeDelta.x, Mathf.Abs(num));
			}
			for (int j = 0; j < m_generatedProgressList.Count; j++)
			{
				if (m_generatedProgressList[j].m_rectTranform != null)
				{
					Vector2 anchoredPosition = m_generatedProgressList[j].m_rectTranform.anchoredPosition;
					anchoredPosition.y -= Mathf.Abs(num);
					m_generatedProgressList[j].m_rectTranform.anchoredPosition = anchoredPosition;
				}
			}
		}

		private void CenterOnLevel(int level, bool instant)
		{
			if (m_scrollContainer != null && m_scrollRect != null && m_rectFocus != null)
			{
				level = Mathf.Max(level, 0);
				level = Mathf.Min(level, m_generatedProgressList.Count - 1);
				if (level <= 2)
				{
					level = 0;
				}
				if (level >= 0 && level < m_generatedProgressList.Count)
				{
					GameObject obj = m_generatedProgressList[level].gameObject;
					m_rectFocus.SetSelectedItem(obj, instant);
				}
			}
		}

		public void ClearDisplayItems()
		{
			for (int i = 0; i < m_generatedProgressList.Count; i++)
			{
				UnityEngine.Object.Destroy(m_generatedProgressList[i].gameObject);
			}
			m_generatedProgressList.Clear();
		}

		private GameObject GetBestPrefab(ProgressLadderItem progressLadderItem, DisplayEntryType prefabType, out float displaySlotSize)
		{
			int num = Mathf.Min(progressLadderItem.m_levelRewardList.Count, s_maxRewards);
			bool flag = false;
			for (int i = 0; i < progressLadderItem.m_levelRewardList.Count; i++)
			{
				if (progressLadderItem.m_levelRewardList[i].m_disabledByMigration)
				{
					num--;
				}
				if (progressLadderItem.m_levelRewardList[i].m_rewardType == ProgressLadderManager.RewardType.CharacterAvailability || progressLadderItem.m_levelRewardList[i].m_rewardType == ProgressLadderManager.RewardType.Feature)
				{
					flag = true;
				}
			}
			if (num < 0)
			{
				num = 0;
			}
			if (flag)
			{
				num = -1;
			}
			for (int j = 0; j < prefabList.Count; j++)
			{
				if (prefabType == DisplayEntryType.ItemDisplay && prefabType == prefabList[j].m_itemType && num == prefabList[j].m_itemCount)
				{
					displaySlotSize = prefabList[j].m_slotSize;
					return prefabList[j].m_prefab;
				}
			}
			for (int k = 0; k < prefabList.Count; k++)
			{
				if (prefabType == prefabList[k].m_itemType)
				{
					displaySlotSize = prefabList[k].m_slotSize;
					return prefabList[k].m_prefab;
				}
			}
			displaySlotSize = 1f;
			return null;
		}

		private void SetInfoOverlayInteractability(bool allow)
		{
			if (OverlaySystem.Instance.IsOpen(OverlayPageIdentifier.info))
			{
				OverlayPage guiPageIfLoaded = GuiPageRegistry.Instance.GetGuiPageIfLoaded<OverlayPage>(48440092);
				if (guiPageIfLoaded != null)
				{
					guiPageIfLoaded.SetInteractable(allow);
				}
			}
		}

		public void StartProgressAnimation(List<ProgressLadderItem> progressLadderItemList)
		{
			StartCoroutine(ProgressAnimation(progressLadderItemList));
		}

		private IEnumerator ProgressAnimation(List<ProgressLadderItem> progressLadderItemList)
		{
			int initialXpAmount = PlayerState.Instance.ProgressLadderAnimatedXPAmount;
			float currentXpAmount = PlayerState.Instance.ProgressLadderAnimatedXPAmount;
			int startAnimationLevel = MonoSingleton<ProgressLadderManager>.Instance.GetLevelForXp(PlayerState.Instance.ProgressLadderAnimatedXPAmount);
			int currentAnimationLevel = startAnimationLevel;
			int levelLastDialogWasShownFor = currentAnimationLevel;
			int endAnimationLevel = MonoSingleton<ProgressLadderManager>.Instance.GetLevelForXp(PlayerState.Instance.XP);
			if (endAnimationLevel > startAnimationLevel)
			{
				CenterOnLevel(currentAnimationLevel + 1, true);
			}
			else
			{
				CenterOnLevel(currentAnimationLevel, true);
			}
			if (currentXpAmount < (float)PlayerState.Instance.XP)
			{
				SetInfoOverlayInteractability(false);
			}
			for (int i = 0; i < m_generatedProgressList.Count; i++)
			{
				m_generatedProgressList[i].UpdateProgressSlider(currentXpAmount);
			}
			yield return new WaitForSeconds(1f);
			currentAnimationLevel = MonoSingleton<ProgressLadderManager>.Instance.GetLevelForXp((int)currentXpAmount);
			float mapXp = MonoSingleton<ProgressLadderManager>.Instance.ProgressLadderItemList[currentAnimationLevel].m_levelXpMax;
			float minXp = MonoSingleton<ProgressLadderManager>.Instance.ProgressLadderItemList[currentAnimationLevel].m_levelXpMin;
			float levelSegmentFillTimer = ((float)initialXpAmount - minXp) / (mapXp - minXp) * m_singleLevelFillSpeedSeconds;
			while (currentXpAmount < (float)PlayerState.Instance.XP)
			{
				if (m_levelUpAnimationInProgress)
				{
					yield return null;
				}
				if (m_scrollRect != null)
				{
					m_scrollRect.StopMovement();
				}
				PageStackSystem<DialogPage>.State state = DialogSystem.Instance.CurrentState;
				if (state != PageStackSystem<DialogPage>.State.ClosingPage && state != PageStackSystem<DialogPage>.State.OpeningPage && state != PageStackSystem<DialogPage>.State.Open)
				{
					currentAnimationLevel = MonoSingleton<ProgressLadderManager>.Instance.GetLevelForXp((int)currentXpAmount);
					float minXpForLevel = MonoSingleton<ProgressLadderManager>.Instance.ProgressLadderItemList[currentAnimationLevel].m_levelXpMin;
					float maxXpForLevel = MonoSingleton<ProgressLadderManager>.Instance.ProgressLadderItemList[currentAnimationLevel].m_levelXpMax;
					float targetXp = maxXpForLevel;
					float timeToFill = m_singleLevelFillSpeedSeconds;
					if ((float)PlayerState.Instance.XP < targetXp)
					{
						targetXp = PlayerState.Instance.XP;
						timeToFill = m_singleLevelFillSpeedSeconds * Mathf.Clamp01((targetXp - minXpForLevel) / (maxXpForLevel - minXpForLevel));
					}
					timeToFill *= m_generatedProgressList[currentAnimationLevel].DisplaySlotSize;
					levelSegmentFillTimer += Time.deltaTime;
					float currentNormalisedProgress = Mathf.Clamp01(levelSegmentFillTimer / timeToFill);
					currentXpAmount = Mathf.Lerp(minXpForLevel, targetXp, currentNormalisedProgress);
					int afterAnimationLevel = MonoSingleton<ProgressLadderManager>.Instance.GetLevelForXp((int)currentXpAmount);
					if (!m_audioTickerPlaying && m_audioEnabled)
					{
						m_progressTickerSound.Play();
						m_audioTickerPlaying = true;
					}
					for (int j = 0; j < m_generatedProgressList.Count; j++)
					{
						m_generatedProgressList[j].UpdateProgressSlider(currentXpAmount);
					}
					if (currentAnimationLevel != afterAnimationLevel && levelLastDialogWasShownFor != afterAnimationLevel)
					{
						levelSegmentFillTimer = 0f;
						levelLastDialogWasShownFor = afterAnimationLevel;
						m_progressTickerSound.Stop();
						m_audioTickerPlaying = false;
						yield return StartCoroutine(LevelAchievedFlow(initialXpAmount, (int)currentXpAmount));
						if (m_audioEnabled)
						{
							m_rewardSound.Play();
						}
						MonoSingleton<ProgressLadderManager>.Instance.ProgressLevelAchieved((int)currentXpAmount, startAnimationLevel, afterAnimationLevel);
						for (state = DialogSystem.Instance.CurrentState; state != PageStackSystem<DialogPage>.State.Empty; state = DialogSystem.Instance.CurrentState)
						{
							yield return null;
						}
						if (endAnimationLevel > afterAnimationLevel)
						{
							CenterOnLevel(afterAnimationLevel + 1, false);
						}
					}
				}
				else
				{
					m_progressTickerSound.Stop();
					m_audioTickerPlaying = false;
				}
				yield return null;
			}
			MonoSingleton<ProgressLadderManager>.Instance.UpdateLastProgressSeen((int)currentXpAmount);
			m_progressTickerSound.Stop();
			m_audioTickerPlaying = false;
			ProgressLadderFriendsListManager.UpdateFriendsList();
			SetInfoOverlayInteractability(true);
		}

		private IEnumerator LevelAchievedFlow(int previousXpAmount, int xpAmount)
		{
			yield return null;
			m_levelUpAnimationInProgress = true;
			m_onLevelUp_Started.Invoke();
			int levelOld = 0;
			int levelNew = 0;
			ProgressLadderDisplayItem oldLevel = GetDisplayItemForXP(previousXpAmount, out levelOld);
			ProgressLadderDisplayItem levelAchieved = GetDisplayItemForXP(xpAmount + 1, out levelNew);
			if (m_audioEnabled)
			{
				m_levelUpSound.Play();
			}
			CreateLevelAchievedFx(levelAchieved);
			if (oldLevel != null)
			{
				oldLevel.UpdateContent(levelNew, xpAmount + 1);
			}
			if (levelAchieved != null)
			{
				levelAchieved.UpdateContent(levelNew, xpAmount + 1);
			}
			yield return new WaitForSeconds(m_levelUpAnimationLength);
			m_levelUpAnimationInProgress = false;
			m_onLevelUp_Complete.Invoke();
		}

		public void CreateLevelAchievedFx(ProgressLadderDisplayItem levelDisplayItem)
		{
			if (m_levelAchievedFxPrefab != null && levelDisplayItem != null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(m_levelAchievedFxPrefab, levelDisplayItem.gameObject.transform.position, Quaternion.identity);
				gameObject.transform.SetParent(levelDisplayItem.transform, false);
				gameObject.SetActive(true);
			}
		}

		private IEnumerator OptimiseListDisplay(RectTransform scrollPanel)
		{
			while (true)
			{
				ListElementActivationOptimisation(scrollPanel);
				yield return null;
			}
		}

		private void ListElementActivationOptimisation(RectTransform scrollPanel)
		{
			if (!m_allowOptimisation || !(scrollPanel != null))
			{
				return;
			}
			scrollPanel.GetWorldCorners(panelCorners);
			float y = panelCorners[0].y;
			float y2 = panelCorners[1].y;
			for (int i = 0; i < m_generatedProgressList.Count; i++)
			{
				RectTransform rectTranform = m_generatedProgressList[i].m_rectTranform;
				if (!(rectTranform != null))
				{
					continue;
				}
				rectTranform.GetWorldCorners(elementCorners);
				float y3 = elementCorners[0].y;
				float y4 = elementCorners[1].y;
				bool flag = true;
				if (y3 > y2)
				{
					flag = false;
				}
				if (y4 < y)
				{
					flag = false;
				}
				if (flag != rectTranform.gameObject.activeSelf)
				{
					rectTranform.gameObject.SetActive(flag);
					if (flag)
					{
						int levelForXp = MonoSingleton<ProgressLadderManager>.Instance.GetLevelForXp(PlayerState.Instance.ProgressLadderAnimatedXPAmount);
						m_generatedProgressList[i].UpdateContent(levelForXp, PlayerState.Instance.ProgressLadderAnimatedXPAmount);
					}
				}
			}
		}

		public void ProgressLadderExiting()
		{
		}

		public ProgressLadderDisplayItem GetDisplayItemForXP(int XP, out int level)
		{
			level = 0;
			if (m_generatedProgressList != null && m_generatedProgressList.Count > 0)
			{
				for (int i = 0; i < m_generatedProgressList.Count; i++)
				{
					if (XP >= m_generatedProgressList[i].m_ladderDataEntry.m_levelXpMin && XP <= m_generatedProgressList[i].m_ladderDataEntry.m_levelXpMax)
					{
						level = i;
						return m_generatedProgressList[i];
					}
				}
			}
			return null;
		}

		public ProgressLadderDisplayItem GetDisplayItemForLevel(int level)
		{
			if (level >= 0 && level < m_generatedProgressList.Count)
			{
				return m_generatedProgressList[level];
			}
			return null;
		}
	}
}
