using System.Collections;
using System.Text;
using CTNetTypes;
using UnityEngine;

public class CTNetPostMessage : MonoBehaviour
{
	public delegate void PostMessageCallback(int status, object value);

	public static IEnumerator send(PostMessageRequest postMessageRequest, PostMessageCallback callback)
	{
		if (CTNet.AuthenticationToken == null)
		{
			callback(268435464, null);
			yield break;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append(CTNet.BaseURL);
		sb.Append("PostMessage.hl");
		HLNetObjectMap postMessageRequestObject = postMessageRequest.toObject();
		if (postMessageRequestObject == null)
		{
			callback(268435462, null);
			yield break;
		}
		string jsonString = HLNetJSONSerializer.Encode(postMessageRequestObject);
		if (jsonString == null)
		{
			callback(268435462, null);
			yield break;
		}
		CTNet.LogJSON("CTNetPostMessage : request", jsonString);
		HLNetHTTPRequest request = CTNet.CreatePostRequest(sb.ToString(), jsonString, true);
		yield return request.Wait();
		if (request.exception != null)
		{
			CTNet.LogJSON("CTNetPostMessage : Exception", request.exception.Message);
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
		CTNet.LogJSON("CTNetPostMessage : response", responseText);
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
			PostMessageResponse postMessageResponse = PostMessageResponse.fromObject(serializedObject);
			if (postMessageResponse == null)
			{
				status = 268435463;
			}
			else
			{
				CTNet.AuthenticationToken = postMessageResponse.AuthenticationToken;
			}
			callback(status, postMessageResponse);
		}
		else
		{
			callback(status, null);
		}
	}
}
