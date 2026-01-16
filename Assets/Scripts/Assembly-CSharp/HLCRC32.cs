public class HLCRC32
{
	public enum Case
	{
		Upper = 0,
		Lower = 1,
		AsIs = 2
	}

	private const uint Polynomial = 3988292384u;

	private const uint CRCSeed = uint.MaxValue;

	private const uint TableSize = 256u;

	private static uint[] s_table;

	static HLCRC32()
	{
		InitialiseTable();
	}

	public static int GenerateInt(string crcSource)
	{
		return GenerateInt(crcSource, Case.Upper);
	}

	public static int GenerateInt(string crcSource, Case stringCase)
	{
		return (int)Generate(crcSource, stringCase);
	}

	public static uint Generate(string crcSource)
	{
		return Generate(crcSource, Case.Upper);
	}

	public static uint Generate(string crcSource, Case stringCase)
	{
		if (crcSource == null)
		{
			return 0u;
		}
		if (crcSource.Length == 0)
		{
			return 0u;
		}
		string text = crcSource;
		switch (stringCase)
		{
		case Case.Lower:
			text = text.ToLower();
			break;
		case Case.Upper:
			text = text.ToUpper();
			break;
		}
		uint num = uint.MaxValue;
		string text2 = text;
		foreach (char c in text2)
		{
			num = (num >> 8) ^ s_table[(c ^ num) & 0xFF];
		}
		return num;
	}

	public static uint Generate(byte[] crcSource)
	{
		if (crcSource == null)
		{
			return 0u;
		}
		if (crcSource.Length == 0)
		{
			return 0u;
		}
		uint num = uint.MaxValue;
		foreach (byte b in crcSource)
		{
			num = (num >> 8) ^ s_table[b ^ (num & 0xFF)];
		}
		return num;
	}

	private static void InitialiseTable()
	{
		s_table = new uint[256];
		for (int i = 0; (long)i < 256L; i++)
		{
			uint num = (uint)i;
			for (int j = 0; j < 8; j++)
			{
				num = (((num & 1) != 0) ? ((num >> 1) ^ 0xEDB88320u) : (num >> 1));
			}
			s_table[i] = num;
		}
	}
}
