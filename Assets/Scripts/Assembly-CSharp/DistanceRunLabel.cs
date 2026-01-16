public class DistanceRunLabel : MonoSingleton<DistanceRunLabel>
{
	[DefaultPropertyValue("9999km")]
	public string Distance { get; set; }

	public void Deactivate()
	{
		base.gameObject.SetActive(false);
	}
}
