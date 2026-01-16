using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SonicDash.UI
{
	[AddComponentMenu("Boom UI/Other/GUI Group")]
	[RequireComponent(typeof(CanvasGroup))]
	public class GuiGroup : MonoBehaviour
	{
		private enum State
		{
			Hidden = 0,
			Opening = 1,
			Showing = 2,
			Closing = 3
		}

		[SerializeField]
		public UnityEvent m_onShow = new UnityEvent();

		[SerializeField]
		public UnityEvent m_onShowComplete = new UnityEvent();

		[SerializeField]
		public UnityEvent m_onHide = new UnityEvent();

		[SerializeField]
		public UnityEvent m_onHideComplete = new UnityEvent();

		[SerializeField]
		public List<GameObject> m_objectsToActivate = new List<GameObject>();

		[SerializeField]
		protected float m_showDuration;

		[Tooltip("The time after which it is safe to hide all group objects")]
		[SerializeField]
		protected float m_hideDuration;

		[Tooltip("Whether group elements should be interactable as soon as the show animation starts playing")]
		[SerializeField]
		protected bool m_immediatelyInteractable;

		private CanvasGroup m_canvasGroup;

		private State m_state;

		public CanvasGroup PageCanvasGroup
		{
			get
			{
				return m_canvasGroup;
			}
		}

		public float ShowDuration
		{
			get
			{
				return m_showDuration;
			}
		}

		public float HideDuration
		{
			get
			{
				return m_hideDuration;
			}
		}

		public bool IsTranstioning
		{
			get
			{
				return m_state == State.Closing || m_state == State.Opening;
			}
		}

		public bool IsShowing
		{
			get
			{
				return m_state == State.Showing;
			}
		}

		public bool IsHidden
		{
			get
			{
				return m_state == State.Hidden;
			}
		}

		public bool IsClosing
		{
			get
			{
				return m_state == State.Closing;
			}
		}

		protected virtual void Awake()
		{
			m_canvasGroup = GetComponent<CanvasGroup>();
		}

		[HideInInspector]
		public virtual void Show(object parameters)
		{
			m_state = State.Opening;
			StopAllCoroutines();
			if (m_immediatelyInteractable)
			{
				SetInteractable(true);
			}
			SetObjectsActive(true);
			m_onShow.Invoke();
			MonoSingleton<MenuBloomTransition>.Instance.FinishTransition();
			if (GetTransition() != null)
			{
				GetTransition().StartTransitionIn(this, delegate
				{
					ShowComplete();
				});
			}
			else
			{
				StartCoroutine(DoShowComplete());
			}
		}

		[HideInInspector]
		public virtual void Hide()
		{
			m_state = State.Closing;
			StopAllCoroutines();
			m_onHide.Invoke();
			SetInteractable(false);
			if (GetTransition() != null)
			{
				GetTransition().StartTransitionOut(this, delegate
				{
					HideComplete();
				});
			}
			else
			{
				StartCoroutine(DoHideComplete());
			}
		}

		public void SetInteractable(bool interactable)
		{
			m_canvasGroup.interactable = interactable;
		}

		public virtual void Close()
		{
			Hide();
		}

		protected virtual void ShowComplete()
		{
			m_state = State.Showing;
			if (!m_immediatelyInteractable)
			{
				SetInteractable(true);
			}
			m_onShowComplete.Invoke();
		}

		protected IEnumerator DoShowComplete()
		{
			if (m_showDuration > 0f)
			{
				yield return StartCoroutine(Utilities.WaitForRealSeconds(m_showDuration));
			}
			ShowComplete();
		}

		protected virtual void HideComplete()
		{
			SetObjectsActive(false);
			m_onHideComplete.Invoke();
			m_state = State.Hidden;
		}

		protected IEnumerator DoHideComplete()
		{
			if (m_hideDuration > 0f)
			{
				yield return StartCoroutine(Utilities.WaitForRealSeconds(m_hideDuration));
			}
			HideComplete();
		}

		protected void SetObjectsActive(bool active)
		{
			for (int i = 0; i < m_objectsToActivate.Count; i++)
			{
				if (m_objectsToActivate[i] != null)
				{
					m_objectsToActivate[i].SetActive(active);
				}
			}
		}

		protected virtual GuiPageTransition GetTransition()
		{
			return null;
		}
	}
}
