using System.Collections;
using System.Text;
using CTNetTypes;

internal class CTNetGetEvents
{
	public delegate void CTNetGetEventsCallback(int status, object value);

	public static IEnumerator send(CTNetGetEventsCallback callback)
	{
		if (CTNet.AuthenticationToken == null)
		{
			callback(268435464, null);
			yield break;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append(CTNet.BaseURL);
		sb.Append("GetEvents.hl");
		HLNetHTTPRequest request = CTNet.CreateGetRequest(sb.ToString());
		yield return request.Wait();
		if (request.exception != null)
		{
			CTNet.LogJSON("CTNetGetEvents : Exception", request.exception.Message);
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
		CTNet.LogJSON("CTNetGetEvents : response", responseText);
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
			EventsFetchResponse eventsFetchResponse = EventsFetchResponse.fromObject(serializedObject);
			if (eventsFetchResponse == null)
			{
				status = 268435463;
			}
			callback(status, eventsFetchResponse);
		}
		else
		{
			callback(status, null);
		}
	}
}
