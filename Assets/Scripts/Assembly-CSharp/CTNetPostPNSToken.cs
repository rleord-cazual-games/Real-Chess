using System.Collections;
using System.Text;
using CTNetTypes;

internal class CTNetPostPNSToken
{
	public delegate void PostPNSTokenCallback(int status, object value);

	public static IEnumerator send(PostPnsTokenRequest postPnsRequest, PostPNSTokenCallback callback)
	{
		if (CTNet.AuthenticationToken == null)
		{
			callback(268435464, null);
			yield break;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append(CTNet.BaseURL);
		sb.Append("PostPNSToken.hl");
		HLNetObjectMap postPnsRequestObject = postPnsRequest.toObject();
		if (postPnsRequestObject == null)
		{
			callback(268435462, null);
			yield break;
		}
		string jsonString = HLNetJSONSerializer.Encode(postPnsRequestObject);
		if (jsonString == null)
		{
			callback(268435462, null);
			yield break;
		}
		CTNet.LogJSON("CTNetPostPNSToken : request", jsonString);
		HLNetHTTPRequest request = CTNet.CreatePostRequest(sb.ToString(), jsonString, true);
		yield return request.Wait();
		if (request.exception != null)
		{
			CTNet.LogJSON("CTNetPostPNSToken : Exception", request.exception.Message);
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
		CTNet.LogJSON("CTNetPostPNSToken : response", responseText);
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
			PostPnsTokenResponse postPnsTokenResponse = PostPnsTokenResponse.fromObject(serializedObject);
			if (postPnsTokenResponse == null)
			{
				status = 268435463;
			}
			else
			{
				CTNet.AuthenticationToken = postPnsTokenResponse.AuthenticationToken;
			}
			callback(status, postPnsTokenResponse);
		}
		else
		{
			callback(status, null);
		}
	}
}
