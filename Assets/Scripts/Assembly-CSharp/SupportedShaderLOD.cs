using System.Collections;
using SonicDash;
using UnityEngine;

public class SupportedShaderLOD : MonoBehaviour
{
	[SerializeField]
	private int[] m_shaderLods;

	protected void Awake()
	{
		StartCoroutine(StartUp());
	}

	private IEnumerator StartUp()
	{
		yield return StartCoroutine(MonoSingleton<SupportedDevices>.WaitOnInstance());
		int gen = (int)SupportedDevices.getCurrentDeviceType();
		if (gen < m_shaderLods.Length)
		{
			Shader.globalMaximumLOD = m_shaderLods[gen];
		}
	}
}
