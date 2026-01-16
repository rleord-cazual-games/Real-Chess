using Hardlight.Localisation;
using SonicDash.Constants;
using SonicDash.Inventory;
using SonicDash.Sprites;
using SonicDash.UI.Content;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI
{
	public class SpriteDropDialog : DialogPage
	{
		[SerializeField]
		private UnityEvent m_onConsumableAwarded;

		[SerializeField]
		private UnityEvent m_onDurableAwarded;

		[SerializeField]
		private PropertyReference m_title;

		[SerializeField]
		private PropertyReference m_level;

		[SerializeField]
		private PropertyReference m_ability;

		[SerializeField]
		private PropertyReference m_image;

		public static SpriteInstance SpriteWon { get; set; }

		public static bool AwardingFTUESprite { get; set; }

		protected override void Awake()
		{
			base.Awake();
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			SpriteUIData component = SpriteWon.Parent.GetComponent<SpriteUIData>();
			string arg = string.Empty;
			string arg2 = HLLanguage.Strings.GetString(SpriteWon.Parent.NameStringIdentifier);
			m_title.Set(string.Format(HLLanguage.Strings.GetString(LanguageStringIdentifier.LABEL_SPRITE_WON), arg2));
			if ((bool)component)
			{
				if (SpriteWon.Parent.Type == SpriteDefines.SpriteType.Durable)
				{
					DurableSpriteInstance durableSpriteInstance = (DurableSpriteInstance)SpriteWon;
					arg = component.GetDurableEffectString(durableSpriteInstance.GetLevel());
				}
				else
				{
					arg = component.GetConsumableEffectString();
				}
			}
			if (SpriteWon.Parent.Type == SpriteDefines.SpriteType.Durable)
			{
				m_onDurableAwarded.Invoke();
				DurableSpriteInstance durableSpriteInstance2 = (DurableSpriteInstance)SpriteWon;
				m_level.Set(((int)(durableSpriteInstance2.GetLevel() + 1)/*cast due to .constrained prefix*/).ToString());
			}
			else
			{
				m_onConsumableAwarded.Invoke();
			}
			m_ability.Set(string.Format(HLLanguage.Strings.GetString(SpriteWon.Parent.AbilityStringIdentifier), arg));
			m_image.Set(SpriteWon.DisplayImage);
		}

		protected override void HideComplete()
		{
			MonoSingleton<PrizeBoxManager>.Instance.AwardNextPrizeInBox();
			base.HideComplete();
		}

		public void OnDoneButton()
		{
			Close();
			if (MenuSystem.Instance.CurrentPage == null)
			{
				MenuSystem.Instance.MoveToPage(MenuPageIdentifier.landing);
				return;
			}
			SpriteSelectPage spriteSelectPage = Object.FindObjectOfType<SpriteSelectPage>();
			if (MenuSystem.Instance.CurrentPageID == -204539229)
			{
				MenuSystem.Instance.MoveToPreviousPage();
			}
			if ((bool)spriteSelectPage && MenuSystem.Instance.CurrentPage == spriteSelectPage)
			{
				spriteSelectPage.AutoSelectSprite(SpriteWon);
			}
		}
	}
}
