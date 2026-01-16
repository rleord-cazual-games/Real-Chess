using System.Collections;
using System.Text;
using CTNetTypes;

internal class CTNetEventEnter
{
	public delegate void EventEnterCallback(int status, object value);

	public static IEnumerator send(EventEnterRequest eventRequest, EventEnterCallback callback)
	{
		if (CTNet.AuthenticationToken == null)
		{
			callback(268435464, null);
			yield break;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append(CTNet.BaseURL);
		sb.Append("EventEnter.hl");
		HLNetObjectMap eventDataRequestObject = eventRequest.toObject();
		if (eventDataRequestObject == null)
		{
			callback(268435462, null);
			yield break;
		}
		string jsonString = HLNetJSONSerializer.Encode(eventDataRequestObject);
		if (jsonString == null)
		{
			callback(268435462, null);
			yield break;
		}
		CTNet.LogJSON("CTNetEventEnter : request", jsonString);
		CTNet.RecordJSON("EventEnter", jsonString);
		HLNetHTTPRequest request = CTNet.CreatePostRequest(sb.ToString(), jsonString, true);
		yield return request.Wait();
		if (request.exception != null)
		{
			CTNet.LogJSON("CTNetEventEnter : Exception", request.exception.Message);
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
		CTNet.LogJSON("CTNetEventEnter : response", responseText);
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
			EventEnterResponse eventEnterResponse = EventEnterResponse.fromObject(serializedObject);
			if (eventEnterResponse == null)
			{
				status = 268435463;
			}
			callback(status, eventEnterResponse);
		}
		else
		{
			callback(status, null);
		}
	}
}
