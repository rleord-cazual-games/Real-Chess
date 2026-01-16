using System;
using System.Security.Cryptography;
using System.Text;
using Ionic.Zlib;

public class HLNetCrypto
{
	private static byte[] keyCrypto = Convert.FromBase64String("NWB/tBUE6684ABp0ygPRNw==");

	public static string Encode(string input, out bool isCompressed)
	{
		isCompressed = false;
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		byte[] array = bytes;
		array = GZipStream.CompressBuffer(bytes);
		byte[] array2 = null;
		if (!CTNet.UseClientCompression || array.Length > bytes.Length * 80 / 100 || bytes.Length < 32)
		{
			array2 = EncryptStringToBytes_Aes(bytes, keyCrypto);
		}
		else
		{
			isCompressed = true;
			array2 = EncryptStringToBytes_Aes(array, keyCrypto);
		}
		return Convert.ToBase64String(array2);
	}

	public static string Decode(HLNetHTTPResponse response)
	{
		string text = response.headers.Get("HL-Ctrl");
		string text2 = response.Text;
		byte[] array = Convert.FromBase64String(text2);
		AesManaged aesManaged = new AesManaged();
		aesManaged.Key = keyCrypto;
		aesManaged.Mode = CipherMode.ECB;
		aesManaged.Padding = PaddingMode.PKCS7;
		ICryptoTransform cryptoTransform = aesManaged.CreateDecryptor();
		byte[] array2 = cryptoTransform.TransformFinalBlock(array, 0, array.Length);
		if (text != null && text.Length > 0)
		{
			byte[] bytes = GZipStream.UncompressBuffer(array2);
			return Encoding.UTF8.GetString(bytes);
		}
		return Encoding.UTF8.GetString(array2);
	}

	private static byte[] EncryptStringToBytes_Aes(byte[] plain, byte[] Key)
	{
		AesManaged aesManaged = new AesManaged();
		aesManaged.Key = Key;
		aesManaged.Mode = CipherMode.ECB;
		aesManaged.Padding = PaddingMode.PKCS7;
		ICryptoTransform cryptoTransform = aesManaged.CreateEncryptor();
		return cryptoTransform.TransformFinalBlock(plain, 0, plain.Length);
	}
}
