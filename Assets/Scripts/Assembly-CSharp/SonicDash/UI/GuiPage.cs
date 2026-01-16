using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SonicDash.UI
{
	[RequireComponent(typeof(Canvas))]
	[RequireComponent(typeof(GraphicRaycaster))]
	[RequireComponent(typeof(CanvasScaler))]
	public abstract class GuiPage : GuiGroup
	{
		public delegate void OnPageTransitionDelayElapsedDelegate(GuiPage page);

		[SerializeField]
		protected bool m_enableDisableBaseCanvas;

		[SerializeField]
		protected string m_identifier;

		[SerializeField]
		[Tooltip("How long subsequent pages should wait before starting their show animations")]
		protected float m_pageTransitionDelay;

		[SerializeField]
		protected List<NamedReference> m_namedReferences = new List<NamedReference>();

		[SerializeField]
		protected UnityEvent m_onEditorLoad = new UnityEvent();

		[SerializeField]
		protected UnityEvent m_onEditorSave = new UnityEvent();

		private Canvas m_canvas;

		protected GraphicRaycaster[] m_raycasters;

		public string Identifier
		{
			get
			{
				return m_identifier;
			}
			set
			{
				m_identifier = value;
			}
		}

		public float PageTransitionDelay
		{
			get
			{
				return m_pageTransitionDelay;
			}
		}

		public event OnPageTransitionDelayElapsedDelegate OnPageTransitionDelayElapsed = delegate
		{
		};

		public override void Hide()
		{
			base.Hide();
			if (m_raycasters != null)
			{
				for (int i = 0; i < m_raycasters.Length; i++)
				{
					m_raycasters[i].enabled = false;
				}
			}
			if (m_enableDisableBaseCanvas && m_canvas != null)
			{
				m_canvas.enabled = false;
			}
		}

		protected override void HideComplete()
		{
			base.HideComplete();
			StartCoroutine(DoPageTransition());
		}

		public override void Show(object parameters)
		{
			base.Show(parameters);
			if (m_enableDisableBaseCanvas && m_canvas != null)
			{
				m_canvas.enabled = true;
			}
		}

		protected override void ShowComplete()
		{
			base.ShowComplete();
			if (m_raycasters != null)
			{
				for (int i = 0; i < m_raycasters.Length; i++)
				{
					m_raycasters[i].enabled = true;
				}
			}
		}

		public virtual bool CanLeavePage()
		{
			return true;
		}

		public GameObject GetNamedReference(string referenceName)
		{
			if (string.IsNullOrEmpty(referenceName))
			{
				return null;
			}
			for (int i = 0; i < m_namedReferences.Count; i++)
			{
				if (m_namedReferences[i].m_referenceName == referenceName)
				{
					return m_namedReferences[i].m_referenceValue;
				}
			}
			return null;
		}

		protected override void Awake()
		{
			base.Awake();
			m_canvas = GetComponent<Canvas>();
			if (GetComponent<AndroidBackButtonTrigger>() == null)
			{
				base.gameObject.AddComponent<AndroidBackButtonTrigger>();
			}
			m_raycasters = GetComponentsInChildren<GraphicRaycaster>(true);
			if (m_raycasters != null)
			{
				for (int i = 0; i < m_raycasters.Length; i++)
				{
					m_raycasters[i].enabled = false;
				}
			}
		}

		protected virtual void Start()
		{
			GuiPageRegistry.Instance.RegisterGuiPage(this);
			if (m_canvas != null)
			{
				StartCoroutine(FindUICameraForCanvas());
			}
		}

		protected virtual void OnDestroy()
		{
			GuiPageRegistry.Instance.UnregisterGuiPage(this);
			HLEventDispatch.UnregisterAllInterests(this);
		}

		protected IEnumerator FindUICameraForCanvas()
		{
			string cameraTag = CameraTagForCanvas();
			Camera camera = GuiPageCamera.GetCameraFromTag(cameraTag);
			while (camera == null)
			{
				yield return null;
				camera = GuiPageCamera.GetCameraFromTag(cameraTag);
			}
			m_canvas.worldCamera = camera;
		}

		protected abstract string CameraTagForCanvas();

		private IEnumerator DoPageTransition()
		{
			if (m_pageTransitionDelay != 0f)
			{
				yield return StartCoroutine(Utilities.WaitForRealSeconds(m_pageTransitionDelay));
			}
			this.OnPageTransitionDelayElapsed(this);
		}
	}
}
