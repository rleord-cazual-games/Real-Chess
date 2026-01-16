using SonicDash.Player;
using UnityEngine;

public class CharacterShadow : MonoBehaviour
{
	public float m_shadowBias = 0.1f;

	[SerializeField]
	public Character m_character;

	private bool m_renderShadow;

	private Renderer[] m_renderers;

	private void Start()
	{
		m_renderers = base.gameObject.GetComponentsInChildren<Renderer>();
	}

	private void EnableRenderer(bool value)
	{
		if (value == m_renderShadow)
		{
			return;
		}
		if (m_renderers != null)
		{
			for (int i = 0; i < m_renderers.Length; i++)
			{
				m_renderers[i].enabled = value;
			}
		}
		m_renderShadow = value;
	}

	private void LateUpdate()
	{
		if (m_character.TrackRunner != null && !(null == Camera.main))
		{
			if (m_character.TrackRunner.isOverGap() || m_character.Hibernate)
			{
				EnableRenderer(false);
			}
			else
			{
				EnableRenderer(true);
			}
			Vector3 position = m_character.RenderableGameObject.transform.position;
			position.y = m_character.TrackRunner.Position.y;
			Vector3 vector = Camera.main.gameObject.transform.position - position;
			vector.Normalize();
			base.gameObject.transform.position = position + vector * m_shadowBias;
			base.gameObject.transform.rotation = m_character.TrackRunner.Orientation;
		}
	}
}
