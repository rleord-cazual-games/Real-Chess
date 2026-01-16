using System.Collections;
using System.Text;
using CTNetTypes;

internal class CTNetPostNotification
{
	public delegate void PostNotificationCallback(int status, object value);

	public static IEnumerator send(PostNotificationRequest postRequest, PostNotificationCallback callback)
	{
		if (CTNet.AuthenticationToken == null)
		{
			callback(268435464, null);
			yield break;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append(CTNet.BaseURL);
		sb.Append("PostNotification.hl");
		HLNetObjectMap postRequestObject = postRequest.toObject();
		if (postRequestObject == null)
		{
			callback(268435462, null);
			yield break;
		}
		string jsonString = HLNetJSONSerializer.Encode(postRequestObject);
		if (jsonString == null)
		{
			callback(268435462, null);
			yield break;
		}
		CTNet.LogJSON("CTNetPostNotificaiton : request", jsonString);
		HLNetHTTPRequest request = CTNet.CreatePostRequest(sb.ToString(), jsonString, true);
		yield return request.Wait();
		if (request.exception != null)
		{
			CTNet.LogJSON("CTNetPostNotificaiton : Exception", request.exception.Message);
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
		CTNet.LogJSON("CTNetPostNotificaiton : response", responseText);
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
			PostNotificationResponse postNotificationResponse = PostNotificationResponse.fromObject(serializedObject);
			if (postNotificationResponse == null)
			{
				status = 268435463;
			}
			else
			{
				CTNet.AuthenticationToken = postNotificationResponse.AuthenticationToken;
			}
			callback(status, postNotificationResponse);
		}
		else
		{
			callback(status, null);
		}
	}
}
