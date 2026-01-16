using UnityEngine;

public class LightingManager : MonoBehaviour
{
	public static LightingManager Instance;

	[SerializeField]
	private ZoneLighting m_tunnelLight;

	private ZoneLighting m_zoneLight;

	private ZoneLighting m_currentLight;

	public void LoadZoneLighting(ZoneLighting zoneLight)
	{
		if (m_zoneLight != null)
		{
			Object.Destroy(m_zoneLight.gameObject.gameObject);
		}
		m_zoneLight = Object.Instantiate(zoneLight.gameObject).GetComponent<ZoneLighting>();
		m_zoneLight.transform.parent = base.transform;
		m_zoneLight.gameObject.SetActive(false);
	}

	public void SetCloudsActive(bool active)
	{
		if (m_currentLight != null)
		{
			m_currentLight.SetCloudsActive(active);
		}
	}

	private void Start()
	{
		Instance = this;
		HLEventDispatch.RegisterInterest("StartRunning", this);
		HLEventDispatch.RegisterInterest("EnterTunnel", this);
		HLEventDispatch.RegisterInterest("TeamSwapCharacterSelected", this);
		InstantiateTunnelLighting();
	}

	private void InstantiateTunnelLighting()
	{
		m_tunnelLight = Object.Instantiate(m_tunnelLight.gameObject).GetComponent<ZoneLighting>();
		m_tunnelLight.transform.parent = base.transform;
		m_tunnelLight.gameObject.SetActive(false);
	}

	private void UnloadZoneLighting()
	{
		if (m_zoneLight != null)
		{
			m_zoneLight.gameObject.SetActive(false);
		}
	}

	private void UnloadTunnelLighting()
	{
		m_tunnelLight.gameObject.SetActive(false);
	}

	private void ChangeLighting(bool toZone)
	{
		if (toZone)
		{
			UnloadTunnelLighting();
			m_currentLight = m_zoneLight;
		}
		else
		{
			UnloadZoneLighting();
			m_currentLight = m_tunnelLight;
		}
		m_currentLight.gameObject.SetActive(true);
		m_currentLight.Activate();
	}

	private void Event_StartRunning()
	{
		ChangeLighting(true);
	}

	private void Event_EnterTunnel()
	{
		ChangeLighting(false);
	}

	private void Event_TeamSwapCharacterSelected()
	{
		ChangeLighting(true);
	}
}
