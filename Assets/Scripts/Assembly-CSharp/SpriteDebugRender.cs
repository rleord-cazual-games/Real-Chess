using UnityEngine;

public class SpriteDebugRender : MonoBehaviour
{
	private Material m_debugMaterial;

	private void Awake()
	{
		m_debugMaterial = new Material(Shader.Find("Sonic Dash 2/SolidColour"));
	}

	public void SetMaterialColour(Color color)
	{
		m_debugMaterial.color = color;
		GetComponent<Renderer>().material = m_debugMaterial;
	}
}
