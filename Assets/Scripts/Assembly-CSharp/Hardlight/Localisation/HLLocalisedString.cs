using UnityEngine;
using UnityEngine.UI;

namespace Hardlight.Localisation
{
	[RequireComponent(typeof(Text))]
	public class HLLocalisedString : MonoBehaviour
	{
		protected enum State
		{
			Start = 0,
			Update = 1
		}

		[SerializeField]
		private LanguageStringIdentifier m_stringID;

		private LanguageStringIdentifier m_oldStringID;

		private object[] m_args;

		public LanguageStringIdentifier StringID
		{
			get
			{
				return m_stringID;
			}
			set
			{
				m_stringID = value;
			}
		}

		protected Text TargetLabel { get; private set; }

		public void UpdateString()
		{
			UpdateString(LanguageStringIdentifier.None);
		}

		public void UpdateString(LanguageStringIdentifier stringID)
		{
			m_stringID = stringID;
			UpdateTarget(State.Start);
		}

		public void FormatString(params object[] args)
		{
			if (TargetLabel != null)
			{
				string format = HLLanguage.Strings.GetString(m_stringID);
				TargetLabel.text = string.Format(format, args);
			}
		}

		public void FormatStringOnStart(params object[] args)
		{
			m_args = args;
		}

		protected virtual void UpdateTarget(State currentState)
		{
			if (currentState == State.Start || !Application.isPlaying || (currentState == State.Update && m_oldStringID != m_stringID))
			{
				string text = HLLanguage.Strings.GetString(m_stringID);
				if (m_args != null)
				{
					TargetLabel.text = string.Format(text, m_args);
				}
				else
				{
					TargetLabel.text = text;
				}
				m_oldStringID = m_stringID;
			}
		}

		protected void Awake()
		{
		}

		private void Start()
		{
			CacheTarget();
			UpdateTarget(State.Start);
		}

		private void Update()
		{
			UpdateTarget(State.Update);
		}

		private void CacheTarget()
		{
			TargetLabel = GetComponent<Text>();
		}
	}
}
