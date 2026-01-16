using UnityEngine;

public class HLCRC32_Test : MonoBehaviour
{
	private const string TestString = "StringWithVariableCase";

	private const uint NullContentCRC = 0u;

	private const uint EmptyContentCRC = 2u;

	private const uint AsIsStringCRC = 456953603u;

	private const uint UpperCaseStringCRC = 411514475u;

	private const uint LowerCaseStringCRC = 1017057915u;

	private const uint ByteArrayCRC = 3403398717u;

	private void Start()
	{
		uint num = HLCRC32.Generate((byte[])null);
		uint num2 = HLCRC32.Generate(null, HLCRC32.Case.AsIs);
		if (num != 0)
		{
			Debug.Log(string.Format("Fail: nullByteContentCRC incorrect.  Caclulated {0}, Expected {1}", num, 0u));
		}
		if (num2 != 0)
		{
			Debug.Log(string.Format("Fail: nullStringContentCRC incorrect.  Caclulated {0}, Expected {1}", num2, 0u));
		}
		uint num3 = HLCRC32.Generate(new byte[0]);
		uint num4 = HLCRC32.Generate(string.Empty, HLCRC32.Case.AsIs);
		if (num3 != 2)
		{
			Debug.Log(string.Format("Fail: emptyByteContentCRC incorrect.  Caclulated {0}, Expected {1}", num3, 2u));
		}
		if (num4 != 2)
		{
			Debug.Log(string.Format("Fail: emptyStringContentCRC incorrect.  Caclulated {0}, Expected {1}", num4, 2u));
		}
		uint num5 = HLCRC32.Generate("StringWithVariableCase", HLCRC32.Case.AsIs);
		uint num6 = HLCRC32.Generate("StringWithVariableCase", HLCRC32.Case.Upper);
		uint num7 = HLCRC32.Generate("StringWithVariableCase", HLCRC32.Case.Lower);
		if (num5 != 456953603)
		{
			Debug.Log(string.Format("Fail: asIsStringCRC incorrect.  Caclulated {0}, Expected {1}", num5, 456953603u));
		}
		if (num6 != 411514475)
		{
			Debug.Log(string.Format("Fail: upperCaseStringCRC incorrect.  Caclulated {0}, Expected {1}", num6, 411514475u));
		}
		if (num7 != 1017057915)
		{
			Debug.Log(string.Format("Fail: lowerCaseStringCRC incorrect.  Caclulated {0}, Expected {1}", num5, 1017057915u));
		}
		if (num5 == num6 || num5 == num7 || num6 == num7)
		{
			Debug.Log("Fail: The CRCs generated for asis, upper case and lower case strings have generated the same CRCs");
		}
		byte[] crcSource = new byte[3] { 97, 98, 99 };
		uint num8 = HLCRC32.Generate(crcSource);
		if (num8 != 3403398717u)
		{
			Debug.Log(string.Format("Fail: byteArrayCRC incorrect.  Caclulated {0}, Expected {1}", num8, 3403398717u));
		}
	}
}
