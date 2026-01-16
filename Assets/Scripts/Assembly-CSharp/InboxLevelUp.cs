using UnityEngine;

public class InboxLevelUp : MonoBehaviour
{
	[DefaultPropertyValue("99")]
	public string LevelString { get; set; }

	[DefaultPropertyValue("500%")]
	public string GlobalMultiplierString { get; set; }
}
