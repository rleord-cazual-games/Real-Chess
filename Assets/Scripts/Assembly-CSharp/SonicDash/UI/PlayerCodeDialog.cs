using System;
using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.UI
{
	public class PlayerCodeDialog : DialogPage
	{
		[SerializeField]
		private Text m_userCode;

		[SerializeField]
		private Text m_friendCodeText;

		[SerializeField]
		private InputField m_friendCodeInput;

		[SerializeField]
		private bool m_cancel;

		private string m_friendCode = string.Empty;

		public bool IsChangeNameAvailable
		{
			get
			{
				return ServerDispatch.IsChangeNameAvailable();
			}
			set
			{
			}
		}

		protected override void Awake()
		{
			base.Awake();
			InputField friendCodeInput = m_friendCodeInput;
			friendCodeInput.onValidateInput = (InputField.OnValidateInput)Delegate.Combine(friendCodeInput.onValidateInput, (InputField.OnValidateInput)((string input, int charIndex, char addedChar) => ValideToUpper(addedChar)));
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			if (m_userCode != null)
			{
				m_userCode.text = ServerDispatch.FriendCode;
			}
			m_cancel = false;
			m_friendCodeInput.ActivateInputField();
		}

		public void Cancel()
		{
			m_cancel = true;
			Close();
		}

		public void Update()
		{
		}

		public void AddFriendCode()
		{
			if (!string.IsNullOrEmpty(m_friendCode))
			{
				MonoSingleton<ServerDispatch>.Instance.RequestAddCustomFriend(m_friendCode);
				MonoSingleton<FriendRequestManager>.Instance.AddRequest(m_friendCode);
				Close();
			}
		}

		public void ForceToUppercase()
		{
			if (m_friendCodeInput != null)
			{
				string text = m_friendCodeInput.text;
				m_friendCode = text.ToUpper();
				if (m_friendCodeText != null)
				{
					m_friendCodeText.text = m_friendCode;
				}
				m_friendCodeInput.text = m_friendCode;
			}
		}

		public void EndEditing(string friendCode)
		{
			if (m_friendCodeInput != null && !m_cancel && !m_friendCodeInput.wasCanceled && !string.IsNullOrEmpty(friendCode))
			{
				m_friendCode = friendCode;
				if (m_friendCodeText != null)
				{
					m_friendCodeText.text = friendCode;
				}
			}
		}

		private char ValideToUpper(char charToValidate)
		{
			if (char.IsLetterOrDigit(charToValidate))
			{
				return char.ToUpper(charToValidate);
			}
			return '\0';
		}
	}
}
