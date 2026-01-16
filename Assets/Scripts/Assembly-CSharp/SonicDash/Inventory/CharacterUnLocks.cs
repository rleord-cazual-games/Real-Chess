using SonicDash.Constants;
using SonicDash.FTUE;
using SonicDash.UI.Content;

namespace SonicDash.Inventory
{
	public class CharacterUnLocks : MonoSingleton<CharacterUnLocks>
	{
		private const string CharacterUnLocksProperty = "CharacterUnLocks";

		private CharacterDefines.Type m_currentPurchaseCharacter;

		private int m_currentPurchaseCost;

		public CharacterDefines.Type CurrentPurchaseCharacter
		{
			get
			{
				return m_currentPurchaseCharacter;
			}
			set
			{
				m_currentPurchaseCharacter = value;
			}
		}

		public int CurrentCharacterCost
		{
			get
			{
				return m_currentPurchaseCost;
			}
			set
			{
				m_currentPurchaseCost = value;
			}
		}

		public void ResetCharacterUnlocks(PlayerStateWriter writer)
		{
			OnCharacterUnLockChange(1 << CharacterDefines.GetCharacterID(CharacterDefines.Type.Sonic), writer);
		}

		public int GetCharacterCost(CharacterDefines.Type character)
		{
			if (character != CharacterDefines.Type.None)
			{
				string productName = CharacterDefines.GetProductName(character);
				VendorProduct product = MonoSingleton<Vendor>.Instance.GetProduct(productName);
				if ((bool)product)
				{
					int cost;
					VendorProduct.ProductCost.Type type;
					product.CalculateCost(0, out cost, out type);
					return cost;
				}
			}
			return -1;
		}

		public bool CanAffordCharacter(CharacterDefines.Type character)
		{
			if (PlayerState.Instance.RedStarRings < GetCharacterCost(character))
			{
				return false;
			}
			return true;
		}

		public void UnpurchasedCharacter(CharacterDefines.Type character)
		{
		}

		public void PurchaseCharacter(CharacterDefines.Type character, bool enqueuePage)
		{
			if (!GetIsUnlocked(character))
			{
				string productName = CharacterDefines.GetProductName(character);
				Vendor.PurchaseContext purchaseContext = new Vendor.PurchaseContext(productName);
				purchaseContext.PromptWhenShortOfFunds = true;
				MonoSingleton<Vendor>.Instance.AttemptPurchase(purchaseContext, ConfirmPurchaseCharacter);
			}
		}

		public bool GetIsUnlocked(CharacterDefines.Type character)
		{
			bool result = true;
			int characterID = CharacterDefines.GetCharacterID(character);
			if (characterID >= 0)
			{
				result = (PlayerState.Instance.CharacterUnlocks & (1 << characterID)) != 0;
			}
			return result;
		}

		public void UnLock(CharacterDefines.Type character, PlayerStateWriter writer = null)
		{
			int characterID = CharacterDefines.GetCharacterID(character);
			if (characterID >= 0)
			{
				int characterUnlocks = PlayerState.Instance.CharacterUnlocks;
				characterUnlocks |= 1 << characterID;
				MonoSingleton<PlayerStats>.Instance.IncreaseStatBy(PlayerStats.GenericStat.CharactersUnlocked, 1L);
				HLEventDispatch.GenerateEvent("OnUnlockCharacter", writer);
				OnCharacterUnLockChange(characterUnlocks, writer);
			}
		}

		public void Lock(CharacterDefines.Type character)
		{
			int characterID = CharacterDefines.GetCharacterID(character);
			if (characterID >= 0)
			{
				int characterUnlocks = PlayerState.Instance.CharacterUnlocks;
				characterUnlocks &= ~(1 << characterID);
				OnCharacterUnLockChange(characterUnlocks);
			}
		}

		protected virtual void Start()
		{
			HLEventDispatch.RegisterInterest("PlayerStateCreated", this);
		}

		public bool ConfirmPurchaseCharacter(bool success, PlayerStateWriter writer, Vendor.VendorContext context)
		{
			if (success)
			{
				CharacterDefines.Type character = (CharacterDefines.Type)context.Metadata;
				CharacterSelectPage.Instance.UpdatePurchaseState(character);
				if (MonoSingleton<FTUEManager>.Instance.IsFTUEActive())
				{
					CharacterSelectPage.Instance.SaveTeam(writer);
				}
				if (MonoSingleton<FTUEManager>.Instance.IsPhaseActive(FTUEManager.Phase.FTUE_Character_Purchase))
				{
					MonoSingleton<FTUEManager>.Instance.CompletePhaseImmediately(FTUEManager.Phase.FTUE_Character_Purchase, writer);
				}
			}
			return true;
		}

		public void CancelPurchaseCharacter()
		{
			m_currentPurchaseCharacter = CharacterDefines.Type.None;
		}

		private void Event_PlayerStateCreated(PlayerStateWriter writer)
		{
			writer.PlayerState.SetCharacterUnlocks(1 << CharacterDefines.GetCharacterID(CharacterDefines.Type.Sonic));
			TeamSwapInformation.UpdateTeam(1, CharacterDefines.Type.Sonic);
			CharacterDefines.Type[] characterSlots = new CharacterDefines.Type[3]
			{
				CharacterDefines.Type.None,
				CharacterDefines.Type.Sonic,
				CharacterDefines.Type.None
			};
			writer.PlayerState.SetCharacterSlots(characterSlots);
		}

		private void OnCharacterUnLockChange(int characterUnlock, PlayerStateWriter existingWriter = null)
		{
			if (existingWriter != null)
			{
				existingWriter.PlayerState.SetCharacterUnlocks(characterUnlock);
				return;
			}
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("CharacterUnlocks"))
			{
				playerStateWriter.PlayerState.SetCharacterUnlocks(characterUnlock);
			}
		}
	}
}
