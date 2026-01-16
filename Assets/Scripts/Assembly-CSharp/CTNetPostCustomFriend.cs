using System.Collections;
using System.Text;
using CTNetTypes;

internal class CTNetPostCustomFriend
{
	public delegate void PostCustomFriendCallback(int status, object value);

	public static IEnumerator send(CustomFriendRequest customFriendRequest, PostCustomFriendCallback callback)
	{
		if (CTNet.AuthenticationToken == null)
		{
			callback(268435464, null);
			yield break;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append(CTNet.BaseURL);
		sb.Append("PostCustomFriend.hl");
		HLNetObjectMap customFriendRequestObject = customFriendRequest.toObject();
		if (customFriendRequestObject == null)
		{
			callback(268435462, null);
			yield break;
		}
		string jsonString = HLNetJSONSerializer.Encode(customFriendRequestObject);
		if (jsonString == null)
		{
			callback(268435462, null);
			yield break;
		}
		CTNet.LogJSON("CTNetPostCustomFriend : request", jsonString);
		CTNet.RecordJSON("PostCustomFriend", jsonString);
		HLNetHTTPRequest request = CTNet.CreatePostRequest(sb.ToString(), jsonString, true);
		yield return request.Wait();
		if (request.exception != null)
		{
			CTNet.LogJSON("CTNetPostCustomFriend : Exception", request.exception.Message);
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
		CTNet.LogJSON("CTNetPostCustomFriend : response", responseText);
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
			CustomFriendResponse customFriendResponse = CustomFriendResponse.fromObject(serializedObject);
			if (customFriendResponse == null)
			{
				status = 268435463;
			}
			callback(status, customFriendResponse);
		}
		else
		{
			callback(status, null);
		}
	}
}
