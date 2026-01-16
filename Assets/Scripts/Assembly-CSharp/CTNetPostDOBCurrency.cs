using System.Collections;
using System.Text;
using CTNetTypes;

internal class CTNetPostDOBCurrency
{
	public delegate void PostDOBCurrencyCallback(int status, object value);

	public static IEnumerator send(PostDOBCurrencyRequest postDOBRequest, PostDOBCurrencyCallback callback)
	{
		if (CTNet.AuthenticationToken == null)
		{
			callback(268435464, null);
			yield break;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append(CTNet.BaseURL);
		sb.Append("PostDOBCurrency.hl");
		HLNetObjectMap postDOBRequestObject = postDOBRequest.toObject();
		if (postDOBRequestObject == null)
		{
			callback(268435462, null);
			yield break;
		}
		string jsonString = HLNetJSONSerializer.Encode(postDOBRequestObject);
		if (jsonString == null)
		{
			callback(268435462, null);
			yield break;
		}
		CTNet.LogJSON("CTNetPostDOBRequest : request", jsonString);
		HLNetHTTPRequest request = CTNet.CreatePostRequest(sb.ToString(), jsonString, true);
		yield return request.Wait();
		if (request.exception != null)
		{
			CTNet.LogJSON("CTNetPostDOBRequest : Exception", request.exception.Message);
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
		CTNet.LogJSON("CTNetPostDOBCurrency : response", responseText);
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
			PostDOBCurrencyResponse postDOBCurrencyResponse = PostDOBCurrencyResponse.fromObject(serializedObject);
			if (postDOBCurrencyResponse == null)
			{
				status = 268435463;
			}
			else
			{
				CTNet.AuthenticationToken = postDOBCurrencyResponse.AuthenticationToken;
			}
			callback(status, postDOBCurrencyResponse);
		}
		else
		{
			callback(status, null);
		}
	}
}
