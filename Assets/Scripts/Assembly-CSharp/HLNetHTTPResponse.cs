using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

public class HLNetHTTPResponse
{
	public int status = 200;

	public string message = "OK";

	public float progress;

	public bool chunked;

	public bool zipped;

	public bool cacheable;

	private MemoryStream output;

	private byte[] bytes;

	public HLNetHTTPHeaders headers = new HLNetHTTPHeaders();

	public string Text
	{
		get
		{
			return Encoding.Default.GetString(Bytes);
		}
	}

	public byte[] Bytes
	{
		get
		{
			if (bytes == null)
			{
				lock (output)
				{
					bytes = output.ToArray();
					output.SetLength(0L);
				}
			}
			return bytes;
		}
		set
		{
			output.SetLength(0L);
			output.Write(value, 0, value.Length);
		}
	}

	public AssetBundleCreateRequest Asset
	{
		get
		{
			return AssetBundle.LoadFromMemoryAsync(Bytes);
		}
	}

	public HLNetHTTPResponse(HLNetHTTPRequest request)
	{
		output = new MemoryStream();
	}

	[Obsolete("use headers.Add")]
	public void AddHeader(string name, string value)
	{
		headers.Add(name, value);
	}

	[Obsolete("use headers.Set")]
	public void SetHeader(string name, string value)
	{
		headers.Set(name, value);
	}

	[Obsolete("use headers.GetAll")]
	public List<string> GetHeaders(string name)
	{
		return headers.GetAll(name);
	}

	[Obsolete("use headers.Keys")]
	public List<string> AvailableHeaders()
	{
		return headers.Keys;
	}

	[Obsolete("use headers.Get")]
	public string GetHeader(string name)
	{
		return headers.Get(name);
	}

	private string ReadLine(Stream stream)
	{
		List<byte> list = new List<byte>();
		while (true)
		{
			int num = -1;
			try
			{
				num = stream.ReadByte();
			}
			catch (IOException)
			{
				throw new HLNetHTTPException("Terminated Stream");
			}
			if (num == -1)
			{
				throw new HLNetHTTPException("Unterminated Stream");
			}
			byte b = (byte)num;
			if (b == HLNetHTTPRequest.EOL[1])
			{
				break;
			}
			list.Add(b);
		}
		return Encoding.ASCII.GetString(list.ToArray()).Trim();
	}

	private string[] ReadKeyValue(Stream stream)
	{
		string text = ReadLine(stream);
		if (text == string.Empty)
		{
			return null;
		}
		int num = text.IndexOf(':');
		if (num == -1)
		{
			return null;
		}
		return new string[2]
		{
			text.Substring(0, num).Trim(),
			text.Substring(num + 1).Trim()
		};
	}

	public void ReadFromStream(Stream inputStream)
	{
		progress = 0f;
		cacheable = false;
		if (inputStream == null)
		{
			throw new HLNetHTTPException("Cannot read from server, server probably dropped the connection.");
		}
		string[] array = ReadLine(inputStream).Split(' ');
		lock (output)
		{
			output.SetLength(0L);
		}
		status = -1;
		if (array.Length <= 0 || !int.TryParse(array[1], out status))
		{
			throw new HLNetHTTPException("Bad Status Code, server probably dropped the connection.");
		}
		message = string.Join(" ", array, 2, array.Length - 2);
		headers.Clear();
		while (true)
		{
			string[] array2 = ReadKeyValue(inputStream);
			if (array2 == null)
			{
				break;
			}
			headers.Add(array2[0], array2[1]);
		}
		cacheable = string.Compare(headers.Get("Etag"), string.Empty, true) != 0;
		chunked = string.Compare(headers.Get("Transfer-Encoding"), "chunked", true) == 0;
		zipped = string.Compare(headers.Get("Content-Encoding"), "gzip", true) == 0;
		byte[] array3 = new byte[1024];
		if (chunked)
		{
			while (true)
			{
				string text = ReadLine(inputStream);
				if (text == "0")
				{
					break;
				}
				int num = int.Parse(text, NumberStyles.AllowHexSpecifier);
				progress = 0f;
				int num2 = num;
				while (num > 0)
				{
					int num3 = inputStream.Read(array3, 0, Mathf.Min(array3.Length, num));
					WriteOutput(array3, num3);
					progress = Mathf.Clamp01(1f - (float)num / (float)num2);
					num -= num3;
				}
				progress = 1f;
				inputStream.ReadByte();
				inputStream.ReadByte();
			}
			while (true)
			{
				string[] array4 = ReadKeyValue(inputStream);
				if (array4 == null)
				{
					break;
				}
				headers.Add(array4[0], array4[1]);
			}
			return;
		}
		int result = 0;
		if (!int.TryParse(headers.Get("Content-Length"), out result) || result <= 0)
		{
			return;
		}
		int num4 = result;
		while (num4 > 0)
		{
			int num5 = inputStream.Read(array3, 0, array3.Length);
			if (num5 == 0)
			{
				break;
			}
			num4 -= num5;
			WriteOutput(array3, num5);
			progress = Mathf.Clamp01(1f - (float)num4 / (float)result);
		}
	}

	private void WriteOutput(byte[] buffer, int count)
	{
		lock (output)
		{
			output.Write(buffer, 0, count);
		}
	}
}
