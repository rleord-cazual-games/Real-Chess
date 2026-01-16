using System.Collections;
using System.Collections.Generic;
using Hardlight.Localisation;
using SonicDash.UI;
using UnityEngine;

namespace SonicDash.Inventory
{
	[ExecuteInEditMode]
	public class PrizeBoxManager : MonoSingleton<PrizeBoxManager>
	{
		private Stack<Reward> m_prizeStack = new Stack<Reward>();

		private bool m_showPopup;

		private Dictionary<string, PrizeBox> m_PrizeBoxes = new Dictionary<string, PrizeBox>();

		public void SetupPrizeBoxes()
		{
			PrizeBox[] componentsInChildren = GetComponentsInChildren<PrizeBox>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				m_PrizeBoxes.Add(componentsInChildren[i].ProductId.ToLower(), componentsInChildren[i]);
				componentsInChildren[i].SetupBox();
			}
		}

		public void AwardPrizeBox(string name, PlayerStateWriter writer, int quantity, bool show_popup)
		{
			PrizeBox prizeBoxByName = GetPrizeBoxByName(name);
			if (!(prizeBoxByName != null))
			{
				return;
			}
			if (show_popup)
			{
				MakePrizeStack(prizeBoxByName, quantity);
				AwardNextPrizeInBox(writer, show_popup);
				return;
			}
			for (int i = 0; i < quantity; i++)
			{
				Reward[] randomPrizeSet = prizeBoxByName.GetRandomPrizeSet(MonoSingleton<FeatureUnlockManager>.Instance.CheckFeatureUnlockStatus(PlayerState.Instance.GetXPLevel, LanguageStringIdentifier.FEATURE_UNLOCK_SPRITES));
				if (randomPrizeSet != null)
				{
					for (int j = 0; j < randomPrizeSet.Length; j++)
					{
						randomPrizeSet[j].Award(false, writer);
					}
				}
			}
		}

		private void MakePrizeStack(PrizeBox box, int prizes)
		{
			if (!(box != null))
			{
				return;
			}
			m_prizeStack.Clear();
			for (int i = 0; i < prizes; i++)
			{
				Reward[] randomPrizeSet = box.GetRandomPrizeSet(MonoSingleton<FeatureUnlockManager>.Instance.CheckFeatureUnlockStatus(PlayerState.Instance.GetXPLevel, LanguageStringIdentifier.FEATURE_UNLOCK_SPRITES));
				if (randomPrizeSet != null)
				{
					for (int j = 0; j < randomPrizeSet.Length; j++)
					{
						m_prizeStack.Push(randomPrizeSet[j]);
					}
				}
			}
		}

		public void AwardNextPrizeInBox()
		{
			StartCoroutine(AwardNextPrizeInBoxCoroutine());
		}

		public IEnumerator AwardNextPrizeInBoxCoroutine()
		{
			if (DialogSystem.Instance.IsPageOpen(DialogPageIdentifier.sprite_drop_dialog))
			{
				yield return null;
			}
			if (m_prizeStack.Count > 0)
			{
				using (PlayerStateWriter writer = new PlayerStateWriter("Redeeming next prize in box"))
				{
					AwardNextPrizeInBox(writer, m_showPopup);
				}
			}
		}

		public void AwardNextPrizeInBox(PlayerStateWriter writer, bool showPopup)
		{
			if (m_prizeStack.Count > 0)
			{
				m_showPopup = showPopup;
				Reward reward = m_prizeStack.Pop();
				reward.Award(showPopup, writer);
			}
		}

		public string GetPrizeBoxName(string productID)
		{
			PrizeBox prizeBoxByName = GetPrizeBoxByName(productID);
			if (prizeBoxByName == null)
			{
				return HLLanguage.Strings.GetString(LanguageStringIdentifier.None);
			}
			return HLLanguage.Strings.GetString(prizeBoxByName.StringID);
		}

		public LanguageStringIdentifier GetPrizeBoxNameIdentifier(string productID)
		{
			PrizeBox prizeBoxByName = GetPrizeBoxByName(productID);
			if (prizeBoxByName == null)
			{
				return LanguageStringIdentifier.None;
			}
			return prizeBoxByName.StringID;
		}

		public Sprite GetPrizeBoxSprite(string productID)
		{
			PrizeBox prizeBoxByName = GetPrizeBoxByName(productID);
			if (prizeBoxByName == null)
			{
				return null;
			}
			return prizeBoxByName.BoxSprite;
		}

		public PrizeBox GetPrizeBoxByName(string productID)
		{
			string key = productID.ToLower();
			PrizeBox value = null;
			if (!m_PrizeBoxes.TryGetValue(key, out value))
			{
				return null;
			}
			if (!value.IsRewardable())
			{
				return value.BackupBox;
			}
			return value;
		}
	}
}
