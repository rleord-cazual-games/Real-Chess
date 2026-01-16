using SonicDash.AgeRangeLimit;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class AgeRangeGateDialog : DialogPage
	{
		private ToggleGroup m_ButtonsToggleGroup;

		private int m_ageRangeMin;

		private int m_ageRangeMax;

		private int m_currentRangeSelected;

		private bool m_ageRangeValid;

		public bool ConfirmButtonEnabled { get; private set; }

		protected override void Awake()
		{
			base.Awake();
			GameObject namedReference = GetNamedReference("Buttons");
			if (namedReference != null)
			{
				m_ButtonsToggleGroup = namedReference.GetComponent<ToggleGroup>();
			}
		}

		public override void Show(object parameters)
		{
			ResetDialog();
			base.Show(parameters);
		}

		public void OnRangeButtonPressed(int rangeType)
		{
			if (m_currentRangeSelected != rangeType)
			{
				if (!m_ButtonsToggleGroup.AnyTogglesOn())
				{
					ResetAgeRange();
					return;
				}
				if (!MonoSingleton<AgeLimitManager>.Instance.GetAgeRange(rangeType, out m_ageRangeMin, out m_ageRangeMax))
				{
					ResetDialog();
					return;
				}
				m_currentRangeSelected = rangeType;
				m_ageRangeValid = true;
				ConfirmButtonEnabled = true;
			}
		}

		public void OnConfirmPressed()
		{
			if (m_ageRangeValid)
			{
				Close();
				StoreCurrentAgeRange();
			}
		}

		private void StoreCurrentAgeRange()
		{
			using (PlayerStateWriter playerStateWriter = new PlayerStateWriter("setting players age range"))
			{
				playerStateWriter.PlayerState.SetPlayersAgeRange(m_ageRangeMin, m_ageRangeMax);
				HLEventDispatch.GenerateEvent("PlayersAgeRangeSet", playerStateWriter);
			}
		}

		private void ResetDialog()
		{
			ResetAgeRange();
			ResetToggleGroup();
		}

		private void ResetToggleGroup()
		{
			m_ButtonsToggleGroup.SetAllTogglesOff();
			m_currentRangeSelected = -1;
		}

		private void ResetAgeRange()
		{
			m_ageRangeMin = -1;
			m_ageRangeMax = -1;
			m_ageRangeValid = false;
			ConfirmButtonEnabled = false;
		}
	}
}
