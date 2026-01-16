using System;
using System.Collections.Generic;
using SonicDash.Player.Components;
using SonicDash.Progress;
using SonicDash.UI.Content;
using UnityEngine;
using UnityEngine.UI;

public class ProgressLadderDisplayItem : MonoBehaviour
{
	public enum ElementState
	{
		Complete = 0,
		Active = 1,
		NotStarted = 2
	}

	[SerializeField]
	private List<GameObject> m_rewardSlot_prefabs;

	[SerializeField]
	private List<ProgressLadderDisplayRewardSlot> m_rewardSlots;

	[SerializeField]
	private Transform m_rewardContainer;

	[SerializeField]
	private List<GameObject> m_LevelAchievedAssets;

	[SerializeField]
	private List<GameObject> m_LevelNotAchievedAssets;

	[SerializeField]
	private Slider m_experienceSlider;

	[SerializeField]
	private Text m_levelNumberText;

	[SerializeField]
	private Text m_xpRequiredText;

	[SerializeField]
	public Image m_keyImage_Character;

	[SerializeField]
	public Image m_keyImage_Feature;

	[SerializeField]
	private GameObject m_friendsContainerPrefab;

	private List<ProgressLadderTextStyle> m_textList;

	private List<RewardColours> m_rewardsListColours;

	private ProgressLadderColours m_itemColours;

	private int levelToDisplayOffset = 1;

	[SerializeField]
	private GameObject m_friendsContainer;

	[SerializeField]
	private GameObject m_friendsContainerTop;

	[SerializeField]
	private GameObject m_friendsContainerBottom;

	private float m_displaySlotSize = 1f;

	[NonSerialized]
	public RectTransform m_rectTranform;

	public ElementState m_displayState = ElementState.NotStarted;

	public ProgressLadderItem m_ladderDataEntry;

	public float DisplaySlotSize
	{
		get
		{
			return m_displaySlotSize;
		}
		set
		{
			m_displaySlotSize = value;
		}
	}

	private void SetDisplayState(float currentXpLevel)
	{
		m_displayState = ElementState.NotStarted;
		if (currentXpLevel >= (float)m_ladderDataEntry.m_levelXpMin && currentXpLevel < (float)m_ladderDataEntry.m_levelXpMax)
		{
			m_displayState = ElementState.Active;
		}
		else if (currentXpLevel >= (float)m_ladderDataEntry.m_levelXpMax)
		{
			m_displayState = ElementState.Complete;
		}
		else if (currentXpLevel < (float)m_ladderDataEntry.m_levelXpMin)
		{
			m_displayState = ElementState.NotStarted;
		}
	}

	public void Setup(int level, ProgressLadderItem ladderEntry, int currentXpLevel, float slotSize)
	{
		m_ladderDataEntry = ladderEntry;
		m_rectTranform = GetComponent<RectTransform>();
		UpdateRewardSlots();
		UpdateTextReferences();
		UpdateColourReferences();
		UpdateXpAndLevelInformation(level);
		UpdateContent(level, currentXpLevel);
		DisplaySlotSize = slotSize;
	}

	public void UpdateContent(int level, int currentXpLevel)
	{
		SetDisplayState(currentXpLevel);
		UpdateProgressSlider(currentXpLevel);
		UpdateLevelAchievedAssets();
		UpdateColours();
		UpdateImages();
	}

	private void UpdateImages()
	{
		if (m_ladderDataEntry == null)
		{
			return;
		}
		int num = Mathf.Min(ProgressLadder.s_maxRewards, m_ladderDataEntry.m_levelRewardList.Count);
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			if (!m_ladderDataEntry.m_levelRewardList[i].m_disabledByMigration)
			{
				if (m_ladderDataEntry.m_levelRewardList[i].m_rewardType == ProgressLadderManager.RewardType.PrizeBox)
				{
					m_rewardSlots[num2].SetImage(m_ladderDataEntry.m_levelRewardList[i].m_rewardImage);
				}
				num2++;
			}
		}
	}

	public ProgressLadderDisplayRewardSlot InstanceRewardSlot(ProgressLadderManager.RewardType rewardType)
	{
		if (m_rewardSlot_prefabs != null)
		{
			for (int i = 0; i < m_rewardSlot_prefabs.Count; i++)
			{
				if (m_rewardSlot_prefabs[i] != null)
				{
					ProgressLadderDisplayRewardSlot component = m_rewardSlot_prefabs[i].GetComponent<ProgressLadderDisplayRewardSlot>();
					if (component.m_rewardType == rewardType)
					{
						GameObject gameObject = UnityEngine.Object.Instantiate(m_rewardSlot_prefabs[i]);
						ProgressLadderDisplayRewardSlot component2 = gameObject.GetComponent<ProgressLadderDisplayRewardSlot>();
						gameObject.transform.SetParent(m_rewardContainer, false);
						return component2;
					}
				}
			}
		}
		return null;
	}

	public void UpdateRewardSlots()
	{
		int num = Mathf.Min(ProgressLadder.s_maxRewards, m_ladderDataEntry.m_levelRewardList.Count);
		m_rewardSlots = new List<ProgressLadderDisplayRewardSlot>();
		if (m_rewardSlot_prefabs == null || m_rewardSlot_prefabs.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			if (m_ladderDataEntry.m_levelRewardList[i].m_disabledByMigration)
			{
				continue;
			}
			m_rewardSlots.Add(InstanceRewardSlot(m_ladderDataEntry.m_levelRewardList[i].m_rewardType));
			m_rewardSlots[m_rewardSlots.Count - 1].SetText(m_ladderDataEntry.m_levelRewardList[i].m_text);
			if (m_ladderDataEntry.m_levelRewardList[i].m_rewardType == ProgressLadderManager.RewardType.Feature)
			{
				if (m_keyImage_Feature != null)
				{
					m_keyImage_Feature.gameObject.SetActive(true);
					m_keyImage_Feature.sprite = m_ladderDataEntry.m_levelRewardList[i].m_rewardImage;
				}
				if (m_keyImage_Character != null)
				{
					m_keyImage_Character.gameObject.SetActive(false);
				}
			}
			else if (m_ladderDataEntry.m_levelRewardList[i].m_rewardType == ProgressLadderManager.RewardType.CharacterAvailability)
			{
				if (m_keyImage_Character != null)
				{
					m_keyImage_Character.gameObject.SetActive(true);
					m_keyImage_Character.sprite = m_ladderDataEntry.m_levelRewardList[i].m_rewardImage;
				}
				if (m_keyImage_Feature != null)
				{
					m_keyImage_Feature.gameObject.SetActive(false);
				}
			}
			else
			{
				m_rewardSlots[m_rewardSlots.Count - 1].SetImage(m_ladderDataEntry.m_levelRewardList[i].m_rewardImage);
			}
		}
	}

	private void UpdateTextReferences()
	{
		m_textList = new List<ProgressLadderTextStyle>();
		ProgressLadderTextStyle[] componentsInChildren = GetComponentsInChildren<ProgressLadderTextStyle>(true);
		if (componentsInChildren != null && componentsInChildren.Length > 0)
		{
			m_textList.AddRange(componentsInChildren);
		}
		for (int i = 0; i < m_rewardSlots.Count; i++)
		{
			ProgressLadderTextStyle[] componentsInChildren2 = m_rewardSlots[i].GetComponentsInChildren<ProgressLadderTextStyle>(true);
			if (componentsInChildren2 != null && componentsInChildren2.Length > 0)
			{
				m_textList.AddRange(componentsInChildren2);
			}
		}
	}

	private void UpdateColourReferences()
	{
		m_itemColours = GetComponent<ProgressLadderColours>();
		m_rewardsListColours = new List<RewardColours>();
		for (int i = 0; i < m_rewardSlots.Count; i++)
		{
			RewardColours[] componentsInChildren = m_rewardSlots[i].GetComponentsInChildren<RewardColours>(true);
			if (componentsInChildren != null && componentsInChildren.Length > 0)
			{
				m_rewardsListColours.AddRange(componentsInChildren);
			}
		}
	}

	public void UpdateColours()
	{
		bool flag = false;
		bool flag2 = false;
		UnlockableFeature coloursFromFeature = null;
		TeamSwapCharacterInformation coloursFromCharacter = null;
		if ((bool)m_itemColours)
		{
			for (int i = 0; i < m_ladderDataEntry.m_levelRewardList.Count; i++)
			{
				if (m_ladderDataEntry.m_levelRewardList[i].m_rewardType == ProgressLadderManager.RewardType.CharacterAvailability)
				{
					flag = true;
					coloursFromCharacter = m_ladderDataEntry.m_levelRewardList[i].m_characterInfo;
				}
				if (m_ladderDataEntry.m_levelRewardList[i].m_rewardType == ProgressLadderManager.RewardType.Feature)
				{
					flag2 = true;
					coloursFromFeature = m_ladderDataEntry.m_levelRewardList[i].m_featureInfo;
				}
			}
			if (flag)
			{
				m_itemColours.SetColoursFromCharacter(coloursFromCharacter);
			}
			else if (flag2)
			{
				m_itemColours.SetColoursFromFeature(coloursFromFeature);
			}
			else
			{
				m_itemColours.SetDefaultColours();
			}
			m_itemColours.SetColourMode(m_displayState, m_keyImage_Character, m_keyImage_Feature);
		}
		for (int j = 0; j < m_rewardsListColours.Count; j++)
		{
			if (flag)
			{
				m_rewardsListColours[j].SetColoursFromCharacter(coloursFromCharacter);
			}
			else
			{
				m_rewardsListColours[j].SetDefaultColours();
			}
			m_rewardsListColours[j].SetColourMode(m_displayState);
		}
		for (int k = 0; k < m_textList.Count; k++)
		{
			if (m_textList[k] != null)
			{
				m_textList[k].UpdateFontSettings(m_displayState);
			}
		}
	}

	public void UpdateXpAndLevelInformation(int level)
	{
		if (m_levelNumberText != null)
		{
			int num = level + levelToDisplayOffset;
			m_levelNumberText.text = num.ToString();
		}
		if (m_xpRequiredText != null)
		{
			m_xpRequiredText.text = m_ladderDataEntry.m_levelXpMin.ToString();
		}
	}

	public void UpdateProgressSlider(float currentXpLevel)
	{
		SetDisplayState(currentXpLevel);
		if (m_displayState == ElementState.Active)
		{
			float num = currentXpLevel - (float)m_ladderDataEntry.m_levelXpMin;
			float num2 = m_ladderDataEntry.m_levelXpMax - m_ladderDataEntry.m_levelXpMin;
			float value = Mathf.Clamp01(num / num2);
			m_experienceSlider.value = value;
		}
		else if (m_displayState == ElementState.Complete)
		{
			m_experienceSlider.value = 1f;
		}
		else if (m_displayState == ElementState.NotStarted)
		{
			m_experienceSlider.value = 0f;
		}
	}

	private void UpdateLevelAchievedAssets()
	{
		bool flag = false;
		if (m_displayState == ElementState.Active || m_displayState == ElementState.Complete)
		{
			flag = true;
		}
		if (m_LevelAchievedAssets != null)
		{
			for (int i = 0; i < m_LevelAchievedAssets.Count; i++)
			{
				if (m_LevelAchievedAssets[i] != null)
				{
					m_LevelAchievedAssets[i].SetActive(flag);
				}
			}
		}
		flag = !flag;
		if (m_LevelNotAchievedAssets == null)
		{
			return;
		}
		for (int j = 0; j < m_LevelNotAchievedAssets.Count; j++)
		{
			if (m_LevelNotAchievedAssets[j] != null)
			{
				m_LevelNotAchievedAssets[j].SetActive(flag);
			}
		}
	}

	public void AddFriendsListContainer()
	{
		if (m_friendsContainer == null && m_friendsContainerPrefab != null)
		{
			m_friendsContainer = UnityEngine.Object.Instantiate(m_friendsContainerPrefab);
			RectTransform rectTransform = (RectTransform)m_friendsContainer.transform;
			rectTransform.SetParent(base.transform, false);
			rectTransform.localPosition = Vector3.zero;
			rectTransform.localScale = Vector3.one;
			rectTransform.anchoredPosition = Vector2.zero;
			m_friendsContainerTop = m_friendsContainer.transform.GetChild(0).gameObject;
			m_friendsContainerBottom = m_friendsContainer.transform.GetChild(1).gameObject;
		}
	}

	public void AddFriendsListContainerLast()
	{
		if (m_friendsContainer == null && m_friendsContainerPrefab != null)
		{
			m_friendsContainer = UnityEngine.Object.Instantiate(m_friendsContainerPrefab);
			RectTransform rectTransform = (RectTransform)m_friendsContainer.transform;
			rectTransform.SetParent(base.transform, false);
			rectTransform.localPosition = Vector3.zero;
			rectTransform.localScale = Vector3.one;
			rectTransform.anchoredPosition = Vector2.zero;
		}
	}

	public GameObject GetFriendsContainer()
	{
		if (m_friendsContainer != null)
		{
			return m_friendsContainer;
		}
		return null;
	}

	public Vector3 GetPositionOnDisplayItemForXP(int XP)
	{
		float num = Mathf.Clamp01(((float)XP - (float)m_ladderDataEntry.m_levelXpMin) / (float)(m_ladderDataEntry.m_levelXpMax - m_ladderDataEntry.m_levelXpMin));
		Vector3 vector = m_friendsContainerTop.transform.localPosition - m_friendsContainerBottom.transform.localPosition;
		vector = num * vector;
		return m_friendsContainerBottom.transform.localPosition + vector;
	}
}
