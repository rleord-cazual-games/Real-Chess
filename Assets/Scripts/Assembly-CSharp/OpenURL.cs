using UnityEngine;

public class OpenURL : MonoBehaviour
{
	[SerializeField]
	private string url = string.Empty;

	public void LaunchLink()
	{
		Application.OpenURL(url);
	}
}
