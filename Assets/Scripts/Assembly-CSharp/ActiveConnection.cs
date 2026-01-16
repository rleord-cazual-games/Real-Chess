using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;

public class ActiveConnection
{
	public string host;

	public int port;

	public TcpClient client;

	public Stream stream;

	public bool Connected
	{
		get
		{
			client.ReceiveTimeout = 100;
			byte[] buffer = new byte[1];
			try
			{
				Thread.Sleep(1);
				client.Client.Receive(buffer, 0, SocketFlags.None);
			}
			catch (Exception)
			{
				return false;
			}
			try
			{
				if (client.Client.Poll(1000, SelectMode.SelectRead) & (client.Client.Available == 0))
				{
					return false;
				}
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}
	}
}
