using Hardlight.Localisation;

namespace SonicDash.UI
{
	public class AgeGateDialog : DialogPage
	{
		private bool m_fromOptionsMenu;

		public string AgeEntryDisplay { get; private set; }

		public bool AgeEntryValid { get; private set; }

		public bool NumericButtonsEnabled { get; private set; }

		public bool ConfirmButtonEnabled { get; private set; }

		public bool ClearButtonEnables { get; private set; }

		public override void Show(object parameters)
		{
			m_fromOptionsMenu = (bool)parameters;
			OnClearButtonPressed();
			base.Show(parameters);
		}

		public void OnNumericalButtonPressed(string input)
		{
			if ((!input.Equals("0") || AgeEntryDisplay.Length != 0) && AgeEntryDisplay.Length < 2)
			{
				AgeEntryDisplay += input;
				AgeEntryValid = true;
				NumericButtonsEnabled = AgeEntryDisplay.Length < 2;
				ConfirmButtonEnabled = true;
				ClearButtonEnables = true;
			}
		}

		public void OnClearButtonPressed()
		{
			AgeEntryDisplay = string.Empty;
			AgeEntryValid = false;
			NumericButtonsEnabled = true;
			ConfirmButtonEnabled = false;
			ClearButtonEnables = false;
		}

		public void OnConfirmPressed()
		{
			if (AgeEntryValid)
			{
				Close();
				int age = int.Parse(AgeEntryDisplay);
				StoreCurrentAge(age);
				if (m_fromOptionsMenu)
				{
					DialogGeneralInformation.DisplayProperties displayProperties = new DialogGeneralInformation.DisplayProperties();
					displayProperties.m_informationLabelID = LanguageStringIdentifier.LABEL_AGE_CHANGE_RESTART;
					displayProperties.m_confirmationLabelID = LanguageStringIdentifier.None;
					displayProperties.m_positiveButtonLabelID = LanguageStringIdentifier.ACTION_OK;
					displayProperties.m_negativeButtonEnabled = false;
					displayProperties.m_closeButtonEnabled = false;
					DialogGeneralInformationHelper.OpenDialogGeneralInformation(displayProperties, true);
				}
			}
		}

		public void StoreCurrentAge(int age)
		{
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("setting players age"))
			{
				playerStateWriter.PlayerState.SetPlayersAge(age);
				HLEventDispatch.GenerateEvent("PlayersAgeSet", playerStateWriter);
			}
		}
	}
}
