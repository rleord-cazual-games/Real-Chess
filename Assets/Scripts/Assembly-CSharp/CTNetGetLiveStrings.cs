using System.Collections;
using System.Text;
using CTNetTypes;
using HLPlugin;

internal class CTNetGetLiveStrings
{
	public delegate void GetLiveStringsCallback(int status, object value);

	public static IEnumerator send(GetLiveStringsCallback callback)
	{
		if (CTNet.AuthenticationToken == null)
		{
			callback(268435464, null);
			yield break;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append(CTNet.BaseURL);
		sb.Append("GetLiveStrings.hl?locale=");
		sb.Append(Utils.GetDeviceLocale());
		HLNetHTTPRequest request = CTNet.CreateGetRequest(sb.ToString());
		yield return request.Wait();
		if (request.exception != null)
		{
			CTNet.LogJSON("CTNetGetLiveStrings : Exception", request.exception.Message);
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
		CTNet.LogJSON("CTNetGetLiveStrings : response", responseText);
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
			GetLiveStringsResponse getLiveStringsResponse = GetLiveStringsResponse.fromObject(serializedObject);
			if (getLiveStringsResponse == null)
			{
				status = 268435463;
			}
			callback(status, getLiveStringsResponse);
		}
		else
		{
			callback(status, null);
		}
	}
}
