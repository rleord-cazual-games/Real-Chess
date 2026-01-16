using System.Collections.Generic;
using SonicDash.Constants;
using SonicDash.FTUE;
using SonicDash.Inventory;
using SonicDash.Player;
using SonicDash.Sprites;
using UnityEngine;

namespace SonicDash.UI.Content
{
	public class LandingPage : MenuPage
	{
		private List<SpriteSlotImageSelector> m_spriteSlots;

		[SerializeField]
		private CharacterSlotSpecificContent[] m_characterSlots = new CharacterSlotSpecificContent[3];

		[SerializeField]
		private bool m_useAlternateStartButtons;

		[SerializeField]
		private GameObject m_standardStartButtons;

		[SerializeField]
		private GameObject m_alternateStartButtons;

		public void StartGame()
		{
			MonoSingleton<CharacterLoader>.Instance.SetRegularCharacterLineUp();
			MonoSingleton<GameFlow>.Instance.GameStartSelected(RunType.FreeRun);
		}

		public void StartMission()
		{
			MonoSingleton<CharacterLoader>.Instance.SetRegularCharacterLineUp();
			MonoSingleton<GameFlow>.Instance.GameStartSelected(RunType.Mission);
		}

		public void ShowDailyLoginBonus()
		{
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			MonoSingleton<CharacterLoader>.Instance.SetupDefault();
			RefreshCharacters();
			SetupSpriteSlots();
			if (m_standardStartButtons != null)
			{
				m_standardStartButtons.SetActive(!m_useAlternateStartButtons);
			}
			if (m_alternateStartButtons != null)
			{
				m_alternateStartButtons.SetActive(m_useAlternateStartButtons);
			}
			MonoSingleton<InterstitialAdsManager>.Instance.TryShowDialogs();
		}

		public override void Hide()
		{
			base.Hide();
			if (MenuSystem.Instance.NextPageID == -1254151031)
			{
				OverlaySystem.Instance.HidePage(OverlayPageIdentifier.info);
			}
		}

		protected override void Awake()
		{
			base.Awake();
			m_spriteSlots = new List<SpriteSlotImageSelector>(3);
			Event_PlayerStateLoadComplete(null);
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			if (m_spriteSlots.Count == 0)
			{
				m_spriteSlots.AddRange(GetComponentsInChildren<SpriteSlotImageSelector>(true));
				int num = 0;
				while (num != -1)
				{
					num = m_spriteSlots.FindIndex(num, (SpriteSlotImageSelector imageSelector) => imageSelector.gameObject.GetComponent<FTUEHelper>() != null);
					if (num >= 0)
					{
						m_spriteSlots.RemoveAt(num);
					}
				}
			}
			RefreshCharacters();
		}

		private void SetupSpriteSlots()
		{
			SetupSprite(m_spriteSlots[0], m_spriteSlots[0].Slot);
			SetupSprite(m_spriteSlots[1], m_spriteSlots[1].Slot);
			SetupSprite(m_spriteSlots[2], m_spriteSlots[2].Slot);
		}

		private void RefreshCharacters()
		{
			for (int i = 0; i < 3; i++)
			{
				CharacterDefines.Type characterSlot = PlayerState.Instance.GetCharacterSlot(i);
				TeamSwapInformation.UpdateTeam(i, characterSlot);
				m_characterSlots[i].SetCharacter(characterSlot);
			}
			BroadcastMessage("OnCharacterChange", SendMessageOptions.DontRequireReceiver);
		}

		private void SetupSprite(SpriteSlotImageSelector spriteSlot, int slotNum)
		{
			int spriteInventoryIndexInSlot = PlayerState.Instance.GetSpriteInventoryIndexInSlot(slotNum);
			SpriteInstance sprite = MonoSingleton<SpriteInventory>.Instance.GetSprite(spriteInventoryIndexInSlot);
			if (sprite != null)
			{
				spriteSlot.SetSprite(sprite);
			}
		}
	}
}
