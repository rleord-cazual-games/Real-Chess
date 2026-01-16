using System.Collections;
using SonicDash.Loaders;
using UnityEngine;

namespace SonicDash.Flow
{
	public class BootFlow : MonoSingleton<BootFlow>
	{
		[SerializeField]
		private Canvas m_canvas;

		[SerializeField]
		private GameObject[] m_objectsToDestroy;

		[SerializeField]
		private GameObject m_progressAnimatedObject;

		public string LoadingText { get; set; }

		public float TimeWhenLoaded { get; private set; }

		public float LoadingProgress
		{
			get
			{
				return EntryPoint.LoadingProgress;
			}
		}

		public static void HideCanvas()
		{
			if (!(MonoSingleton<BootFlow>.Instance == null))
			{
				MonoSingleton<BootFlow>.Instance.m_canvas.enabled = false;
				for (int i = 0; i < MonoSingleton<BootFlow>.Instance.m_objectsToDestroy.Length; i++)
				{
					MonoSingleton<BootFlow>.Instance.m_objectsToDestroy[i].SetActive(false);
					Object.Destroy(MonoSingleton<BootFlow>.Instance.m_objectsToDestroy[i]);
				}
			}
		}

		protected override void Awake()
		{
			base.Awake();
			StartCoroutine(ShowProgress());
		}

		private void Start()
		{
			TimeWhenLoaded = Time.realtimeSinceStartup;
		}

		private IEnumerator ShowProgress()
		{
			LoadingText = "[Placeholder] Loading!";
			Animation anim = null;
			ParticleSystem particle = null;
			if (m_progressAnimatedObject != null)
			{
				anim = m_progressAnimatedObject.GetComponent<Animation>();
				if (anim != null)
				{
					anim.Play();
				}
				particle = m_progressAnimatedObject.GetComponentInChildren<ParticleSystem>();
				if (particle != null)
				{
					particle.Play();
				}
			}
			while (!EntryPoint.LoadingComplete)
			{
				yield return new WaitForEndOfFrame();
			}
			yield return null;
		}
	}
}
