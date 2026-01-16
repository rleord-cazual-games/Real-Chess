using UnityEngine;

public class DEV_ABTestingFileDecrypt : MonoBehaviour
{
	public string Decrypt(byte[] dataToDecrypt)
	{
		return ABFileParser.DecryptABTest(dataToDecrypt);
	}
}
