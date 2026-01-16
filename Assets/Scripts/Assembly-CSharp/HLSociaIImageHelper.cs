using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class HLSociaIImageHelper
{
	private const int ImageWidth = 128;

	private const int ImageHeight = 128;

	public static Texture2D getImage(string addressToken, Texture2D defaultImage)
	{
		long num = Convert.ToInt64(addressToken);
		if (num != 0)
		{
			int num2 = 16384;
			IntPtr source = new IntPtr(num);
			byte[] array = new byte[num2 * 4];
			Marshal.Copy(source, array, 0, num2 * 4);
			Color32[] array2 = new Color32[num2];
			for (int i = 0; i < num2; i++)
			{
				array2[i].r = array[i * 4];
				array2[i].g = array[i * 4 + 1];
				array2[i].b = array[i * 4 + 2];
				array2[i].a = array[i * 4 + 3];
			}
			Texture2D texture2D = new Texture2D(128, 128);
			texture2D.SetPixels32(array2);
			texture2D.Apply();
			return texture2D;
		}
		return defaultImage;
	}
}
