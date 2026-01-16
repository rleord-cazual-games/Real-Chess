using UnityEngine;

public class PTXPromoTexture
{
	public string URL { get; private set; }

	public Vector2 Resolution { get; private set; }

	public string LocalFileName { get; private set; }

	public PTXPromoTexture(string url, Vector2 resolution)
	{
		URL = url;
		Resolution = resolution;
		LocalFileName = string.Format("{0:X}", url.GetHashCode());
	}
}
