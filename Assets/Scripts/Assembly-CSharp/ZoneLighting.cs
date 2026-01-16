using System;
using System.Collections;
using SonicDash;
using SonicDash.Cameras;
using SonicDash.Player;
using SonicDash.Utils;
using UnityEngine;

public class ZoneLighting : MonoBehaviour
{
	[Serializable]
	private class LightingData
	{
		[SerializeField]
		[BitMaskNonFlags(typeof(SupportedDevices.Type))]
		public BitFlags32 m_supportedDevices = BitFlags32.AllSelectedNonFlags<SupportedDevices.Type>();

		[SerializeField]
		public Color m_ambientLightColor = Color.white;

		[SerializeField]
		public Color m_fogLightColor = Color.white;

		[SerializeField]
		public float m_transitionLerpTime = 1f;

		[SerializeField]
		public float m_fogStartDistance = 60f;

		[SerializeField]
		public float m_fogFadeDistance = 140f;
	}

	private static GameObject s_currentEffectObject;

	private static GameObject s_currentCloudsObject;

	[SerializeField]
	private GameObject m_environmentalEffect;

	[SerializeField]
	private GameObject m_clouds;

	[SerializeField]
	private LightingData[] m_lightingData;

	private GameObject m_environmentalEffectObject;

	private bool m_areCloudsPlaced;

	public void Activate()
	{
		HLEventDispatch.RegisterInterest("StartRunning", this, HLEventDispatch.Priority.Lowest);
		LightingData lightingData = FindMostSuitableLighting();
		if (lightingData != null)
		{
			StartCoroutine(TransitionLighting(lightingData));
		}
		if (s_currentEffectObject != null)
		{
			s_currentEffectObject.SetActive(false);
			UnityEngine.Object.Destroy(s_currentEffectObject);
		}
		if (s_currentCloudsObject != null)
		{
			s_currentCloudsObject.SetActive(false);
			UnityEngine.Object.Destroy(s_currentCloudsObject);
		}
		if (m_environmentalEffect != null)
		{
			m_environmentalEffectObject = UnityEngine.Object.Instantiate(m_environmentalEffect);
			s_currentEffectObject = m_environmentalEffectObject;
			s_currentEffectObject.SetActive(true);
			m_environmentalEffectObject.transform.parent = CameraController.Instance.MainCamera.gameObject.transform;
			m_environmentalEffectObject.transform.localPosition = Vector3.zero;
			m_environmentalEffectObject.transform.localRotation = Quaternion.identity;
		}
		if (m_clouds != null)
		{
			s_currentCloudsObject = UnityEngine.Object.Instantiate(m_clouds);
			s_currentCloudsObject.SetActive(false);
			m_areCloudsPlaced = false;
		}
	}

	public void SetCloudsActive(bool active)
	{
		if (s_currentCloudsObject != null)
		{
			s_currentCloudsObject.SetActive(active);
		}
	}

	private LightingData FindMostSuitableLighting()
	{
		for (int i = 0; i < m_lightingData.Length; i++)
		{
			if (m_lightingData[i].m_supportedDevices.isIndexSet((int)SupportedDevices.getCurrentDeviceType()))
			{
				return m_lightingData[i];
			}
		}
		return null;
	}

	private void Update()
	{
		if (!m_areCloudsPlaced && MonoSingleton<Team>.Instance != null && MonoSingleton<Team>.Instance.CurrentCharacter != null && m_clouds != null)
		{
			s_currentCloudsObject.transform.parent = MonoSingleton<Team>.Instance.CurrentCharacter.transform;
			s_currentCloudsObject.transform.localPosition = Vector3.zero;
			s_currentCloudsObject.transform.localRotation = Quaternion.identity;
			m_areCloudsPlaced = true;
		}
	}

	private void Event_StartRunning()
	{
		if (s_currentCloudsObject == null)
		{
			m_areCloudsPlaced = false;
		}
	}

	private IEnumerator TransitionLighting(LightingData data)
	{
		Color previousAmbientLight = RenderSettings.ambientLight;
		Color previousFogColor = RenderSettings.fogColor;
		float previousFogStartDistance = GlobalBendShader.Instance.FogStartDistance;
		float previousFogFadeDistance = GlobalBendShader.Instance.FogFadeDistance;
		float lerpValue = 0f;
		float lerpTimeFactor = 1f / data.m_transitionLerpTime;
		while (lerpValue <= 1f)
		{
			yield return null;
			lerpValue += Time.deltaTime * lerpTimeFactor;
			RenderSettings.ambientLight = Color.Lerp(previousAmbientLight, data.m_ambientLightColor, lerpValue);
			RenderSettings.fogColor = Color.Lerp(previousFogColor, data.m_fogLightColor, lerpValue);
			Camera camera = CameraController.Instance.MainCamera;
			if (camera != null)
			{
				camera.backgroundColor = RenderSettings.fogColor;
			}
			GlobalBendShader.Instance.FogColour = RenderSettings.fogColor;
			GlobalBendShader.Instance.FogStartDistance = Mathf.Lerp(previousFogStartDistance, data.m_fogStartDistance, lerpValue);
			GlobalBendShader.Instance.FogFadeDistance = Mathf.Lerp(previousFogFadeDistance, data.m_fogFadeDistance, lerpValue);
		}
	}
}
