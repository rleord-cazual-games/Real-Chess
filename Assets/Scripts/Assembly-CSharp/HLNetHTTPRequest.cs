using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using UnityEngine;

public class HLNetHTTPRequest
{
	public string method = "GET";

	public string protocol = "HTTP/1.1";

	public byte[] bytes;

	public Uri uri;

	public static byte[] EOL = new byte[2] { 13, 10 };

	public HLNetHTTPResponse response;

	public bool isDone;

	public int maximumRedirects = 8;

	public bool acceptGzip = true;

	public bool useCache;

	public Exception exception;

	public HLNetHTTPRequestState state;

	public Action<Uri> OnRedirect;

	public HLNetHTTPHeaders headers = new HLNetHTTPHeaders();

	private static Dictionary<string, string> etags = new Dictionary<string, string>();

	public bool enableCookies = true;

	public float timeout = 15f;

	private bool sent;

	public ActiveConnection upgradedConnection;

	public float Progress
	{
		get
		{
			if (response == null)
			{
				return 0f;
			}
			return response.progress;
		}
	}

	public string Text
	{
		set
		{
			bytes = ((value != null) ? Encoding.UTF8.GetBytes(value) : null);
		}
	}

	public HLNetHTTPRequest(string method, string uri)
	{
		this.method = method;
		this.uri = new Uri(uri);
	}

	public HLNetHTTPRequest(string method, string uri, bool useCache)
	{
		this.method = method;
		this.uri = new Uri(uri);
		this.useCache = useCache;
		if (useCache)
		{
			LoadEtags();
		}
	}

	public HLNetHTTPRequest(string uri, WWWForm form)
	{
		method = "POST";
		this.uri = new Uri(uri);
		bytes = form.data;
		foreach (string key in form.headers.Keys)
		{
			headers.Set(key, form.headers[key]);
		}
	}

	public HLNetHTTPRequest(string method, string uri, byte[] bytes)
	{
		this.method = method;
		this.uri = new Uri(uri);
		this.bytes = bytes;
	}

	public Coroutine Wait()
	{
		if (!sent)
		{
			Send();
		}
		return HLNetSimpleWWW.Instance.StartCoroutine(_Wait());
	}

	private IEnumerator _Wait()
	{
		while (!isDone)
		{
			yield return null;
		}
	}

	public static HLNetHTTPRequest CreateGetRequest(string uri, Dictionary<string, string> headers)
	{
		HLNetHTTPRequest hLNetHTTPRequest = new HLNetHTTPRequest("GET", uri);
		if (headers != null)
		{
			foreach (string key in headers.Keys)
			{
				hLNetHTTPRequest.headers.Set(key, headers[key]);
			}
		}
		return hLNetHTTPRequest;
	}

	public static HLNetHTTPRequest CreatePostRequest(string uri, byte[] body, Dictionary<string, string> headers)
	{
		HLNetHTTPRequest hLNetHTTPRequest = new HLNetHTTPRequest("POST", uri, body);
		if (headers != null)
		{
			foreach (string key in headers.Keys)
			{
				hLNetHTTPRequest.headers.Set(key, headers[key]);
			}
		}
		return hLNetHTTPRequest;
	}

	public static HLNetHTTPRequest CreatePostRequest(string uri, string body, Dictionary<string, string> headers)
	{
		HLNetHTTPRequest hLNetHTTPRequest = new HLNetHTTPRequest("POST", uri, Encoding.UTF8.GetBytes(body));
		if (headers != null)
		{
			foreach (string key in headers.Keys)
			{
				hLNetHTTPRequest.headers.Set(key, headers[key]);
			}
		}
		return hLNetHTTPRequest;
	}

	private void LoadEtags()
	{
	}

	private void SaveEtags()
	{
	}

	[Obsolete("use headers.Add")]
	public void AddHeader(string name, string value)
	{
		headers.Add(name, value);
	}

	[Obsolete("use headers.Get")]
	public string GetHeader(string name)
	{
		return headers.Get(name);
	}

	[Obsolete("use headers.Contains")]
	public bool HasHeader(string name)
	{
		return headers.Contains(name);
	}

	[Obsolete("use headers.GetAll")]
	public List<string> GetHeaders(string name)
	{
		return headers.GetAll(name);
	}

	[Obsolete("use headers.Set")]
	public void SetHeader(string name, string value)
	{
		headers.Set(name, value);
	}

	[Obsolete("use headers.Pop")]
	public void PopHeader(string name)
	{
		headers.Pop(name);
	}

	private ActiveConnection GetClient(string host, int port, bool useSsl)
	{
		ActiveConnection activeConnection = null;
		if (activeConnection == null)
		{
			ActiveConnection activeConnection2 = new ActiveConnection();
			activeConnection2.host = host;
			activeConnection2.port = port;
			activeConnection = activeConnection2;
			activeConnection.client = new TcpClient();
			activeConnection.client.Connect(uri.Host, uri.Port);
			if (useSsl)
			{
				activeConnection.stream = new SslStream(activeConnection.client.GetStream(), false, ValidateServerCertificate);
				SslStream sslStream = activeConnection.stream as SslStream;
				sslStream.AuthenticateAsClient(uri.Host);
			}
			else
			{
				activeConnection.stream = activeConnection.client.GetStream();
			}
		}
		return activeConnection;
	}

	public string CalculateHash(string input)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider())
		{
			byte[] buffer = Encoding.ASCII.GetBytes(input);
			byte[] array = mD5CryptoServiceProvider.ComputeHash(buffer);
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append(array[i].ToString("X2"));
			}
		}
		return stringBuilder.ToString();
	}

	public void Send(Action<HLNetHTTPResponse> responseHandler)
	{
		HLNetSimpleWWW.Instance.Send(this, responseHandler);
	}

	public void Send(Action<HLNetHTTPRequest> requestHandler)
	{
		HLNetSimpleWWW.Instance.Send(this, requestHandler);
	}

	private IEnumerator Timeout()
	{
		yield return new WaitForSeconds(timeout);
		if (!isDone)
		{
			state = HLNetHTTPRequestState.Timeout;
			exception = new TimeoutException("Web request timed out");
			isDone = true;
		}
	}

	public void Send()
	{
		if (sent)
		{
			throw new InvalidOperationException("HLNetHTTPRequest has already completed.");
		}
		sent = true;
		isDone = false;
		state = HLNetHTTPRequestState.Waiting;
		if (timeout > 0f)
		{
			HLNetSimpleWWW.Instance.StartCoroutine(Timeout());
		}
		ThreadPool.QueueUserWorkItem(delegate
		{
			try
			{
				int num = 0;
				while (++num < maximumRedirects)
				{
					if (useCache)
					{
						string value = string.Empty;
						if (etags.TryGetValue(uri.AbsoluteUri, out value))
						{
							headers.Set("If-None-Match", value);
						}
					}
					string text = uri.Host;
					if (uri.Port != 80 && uri.Port != 443)
					{
						text = text + ":" + uri.Port;
					}
					headers.Set("Host", text);
					ActiveConnection activeConnection = null;
					while (true)
					{
						try
						{
							activeConnection = GetClient(uri.Host, uri.Port, uri.Scheme.ToLower() == "https");
						}
						catch (Exception ex)
						{
							exception = ex;
							response = null;
							break;
						}
						try
						{
							WriteToStream(activeConnection.stream);
						}
						catch (IOException ex2)
						{
							exception = new IOException("Server closed the connection:" + ex2.ToString());
							response = null;
							break;
						}
						response = new HLNetHTTPResponse(this);
						state = HLNetHTTPRequestState.Reading;
						try
						{
							response.ReadFromStream(activeConnection.stream);
						}
						catch (IOException ex3)
						{
							exception = new IOException("Server closed the connection:" + ex3.ToString());
							response = null;
						}
						catch (HLNetHTTPException)
						{
							continue;
						}
						break;
					}
					if (response != null)
					{
						switch (response.status)
						{
						case 101:
							upgradedConnection = activeConnection;
							num = maximumRedirects;
							break;
						case 304:
							num = maximumRedirects;
							break;
						case 301:
						case 302:
						case 307:
							uri = new Uri(response.headers.Get("Location"));
							if (OnRedirect != null)
							{
								OnRedirect(uri);
								num = maximumRedirects;
							}
							break;
						default:
							num = maximumRedirects;
							break;
						}
						if (upgradedConnection == null)
						{
							activeConnection.stream.Close();
							activeConnection.client.Close();
						}
					}
				}
				if (useCache && response != null)
				{
					string text2 = response.headers.Get("etag");
					if (text2.Length > 0)
					{
						etags[uri.AbsoluteUri] = text2;
						SaveEtags();
					}
				}
			}
			catch (Exception ex5)
			{
				exception = ex5;
				response = null;
			}
			state = HLNetHTTPRequestState.Done;
			isDone = true;
		});
	}

	public static bool ValidateServerCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
	{
		return true;
	}

	private void WriteToStream(Stream outputStream)
	{
		BinaryWriter binaryWriter = new BinaryWriter(outputStream);
		bool flag = false;
		binaryWriter.Write(Encoding.ASCII.GetBytes(method.ToUpper() + " " + uri.PathAndQuery + " " + protocol));
		binaryWriter.Write(EOL);
		if (uri.UserInfo != null && !headers.Contains("Authorization"))
		{
			headers.Set("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(uri.UserInfo)));
		}
		if (bytes != null && bytes.Length > 0)
		{
			headers.Set("Content-Length", bytes.Length.ToString());
			flag = true;
		}
		else
		{
			headers.Pop("Content-Length");
		}
		headers.Write(binaryWriter);
		binaryWriter.Write(EOL);
		if (flag)
		{
			binaryWriter.Write(bytes);
		}
	}

	private static void AOTStrippingReferences()
	{
		new RijndaelManaged();
	}
}
