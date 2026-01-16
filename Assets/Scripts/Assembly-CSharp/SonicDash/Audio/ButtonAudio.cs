using UnityEngine;
using UnityEngine.UI;

namespace SonicDash.Audio
{
	[RequireComponent(typeof(Button))]
	public class ButtonAudio : MonoBehaviour
	{
		[SerializeField]
		private CommonAudio.AudioType m_audioType;

		private Button m_button;

		protected void Awake()
		{
			m_button = GetComponent<Button>();
		}

		protected void OnEnable()
		{
			m_button.onClick.AddListener(PlayAudio);
		}

		protected void OnDisable()
		{
			m_button.onClick.RemoveListener(PlayAudio);
		}

		private void PlayAudio()
		{
			MonoSingleton<CommonAudio>.Instance.PlayClip(m_audioType);
		}
	}
}
