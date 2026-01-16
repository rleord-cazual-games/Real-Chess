using System.Collections;
using System.Text;
using CTNetTypes;

internal class CTNetKeepAlive
{
	public delegate void KeepAliveCallback(int status, object value);

	public static IEnumerator send(KeepAliveRequest keepAliveRequest, KeepAliveCallback callback)
	{
		if (CTNet.AuthenticationToken == null)
		{
			callback(268435464, null);
			yield break;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append(CTNet.BaseURL);
		sb.Append("KeepAlive.hl");
		HLNetObjectMap keepAliveRequestObject = keepAliveRequest.toObject();
		if (keepAliveRequestObject == null)
		{
			callback(268435462, null);
			yield break;
		}
		string jsonString = HLNetJSONSerializer.Encode(keepAliveRequestObject);
		if (jsonString == null)
		{
			callback(268435462, null);
			yield break;
		}
		CTNet.LogJSON("CTNetKeepAlive : request", jsonString);
		CTNet.RecordJSON("KeepAlive", jsonString);
		HLNetHTTPRequest request = CTNet.CreatePostRequest(sb.ToString(), jsonString, true);
		yield return request.Wait();
		if (request.exception != null)
		{
			callback(268435457, null);
			yield break;
		}
		if (request.response == null)
		{
			callback(268435458, null);
			yield break;
		}
		if (request.response.status != 200)
		{
			callback(536870912 + request.response.status, null);
			yield break;
		}
		string responseText = HLNetCrypto.Decode(request.response);
		CTNet.LogJSON("CTNetKeepAlive : response", responseText);
		HLNetObjectMap serializedObject = HLNetJSONSerializer.Decode<HLNetObjectMap>(responseText);
		int status;
		if (serializedObject == null)
		{
			callback(268435459, null);
		}
		else if (!serializedObject.deserialize("status", out status, false))
		{
			callback(268435460, null);
		}
		else if (status == 0)
		{
			KeepAliveResponse keepAliveResponse = KeepAliveResponse.fromObject(serializedObject);
			if (keepAliveResponse == null)
			{
				status = 268435463;
			}
			else
			{
				CTNet.AuthenticationToken = keepAliveResponse.AuthenticationToken;
			}
			callback(status, keepAliveResponse);
		}
		else
		{
			callback(status, null);
		}
	}
}
