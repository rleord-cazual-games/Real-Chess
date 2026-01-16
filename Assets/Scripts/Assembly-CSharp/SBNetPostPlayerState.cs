using System.Collections;
using System.Text;
using CTNetTypes;

internal class SBNetPostPlayerState
{
	public delegate void PostPlayerStateCallback(int status, PostPlayerStateResponse value, PostPlayerStateRequest originalRequest);

	public static IEnumerator send(PostPlayerStateRequest postPlayerStateRequest, PostPlayerStateCallback callback)
	{
		StringBuilder sbf = new StringBuilder();
		sbf.Append(CTNet.BaseURL);
		sbf.Append("PostPlayerState.hl");
		HLNetObjectMap postStateObject = postPlayerStateRequest.toObject();
		if (postStateObject == null)
		{
			callback(268435462, null, postPlayerStateRequest);
			yield break;
		}
		string jsonString = HLNetJSONSerializer.Encode(postStateObject);
		if (jsonString == null)
		{
			callback(268435462, null, postPlayerStateRequest);
			yield break;
		}
		CTNet.LogJSON("SBNetPostPlayerState : request", jsonString);
		CTNet.RecordJSON("PostPlayerState", jsonString);
		HLNetHTTPRequest request = CTNet.CreatePostRequest(sbf.ToString(), jsonString, true);
		yield return request.Wait();
		if (request.exception != null)
		{
			CTNet.LogJSON("SBNetPostPlayerState : Exception", request.exception.Message);
			callback(268435457, null, postPlayerStateRequest);
			yield break;
		}
		if (request.response == null)
		{
			callback(268435458, null, postPlayerStateRequest);
			yield break;
		}
		if (request.response.status != 200)
		{
			callback(536870912 + request.response.status, null, postPlayerStateRequest);
			yield break;
		}
		string responseText = HLNetCrypto.Decode(request.response);
		CTNet.LogJSON("SBNetPostPlayerState : response", responseText);
		HLNetObjectMap serializedObject = HLNetJSONSerializer.Decode<HLNetObjectMap>(responseText);
		if (serializedObject == null)
		{
			callback(268435459, null, postPlayerStateRequest);
			yield break;
		}
		int status;
		if (!serializedObject.deserialize("status", out status, false))
		{
			callback(268435460, null, postPlayerStateRequest);
			yield break;
		}
		PostPlayerStateResponse postResponse = PostPlayerStateResponse.fromObject(serializedObject);
		if (status == 0)
		{
			if (postResponse == null)
			{
				status = 268435463;
			}
			callback(status, postResponse, postPlayerStateRequest);
		}
		else
		{
			if (postResponse == null)
			{
				status = 268435463;
			}
			callback(status, postResponse, postPlayerStateRequest);
		}
	}
}
