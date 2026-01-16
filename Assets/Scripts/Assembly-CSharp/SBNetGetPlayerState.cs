using System.Collections;
using System.Text;
using CTNetTypes;

internal class SBNetGetPlayerState
{
	public delegate void GetPlayerStateCallback(int status, GetPlayerStateResponse value);

	public static IEnumerator send(PostPlayerStateRequest postPlayerStateRequest, GetPlayerStateCallback callback)
	{
		StringBuilder sbf = new StringBuilder();
		sbf.Append(CTNet.BaseURL);
		sbf.Append("GetPlayerState.hl");
		CTNet.LogJSON("SBNetGetPlayerState : request", null);
		HLNetHTTPRequest request = CTNet.CreateGetRequest(sbf.ToString());
		yield return request.Wait();
		if (request.exception != null)
		{
			CTNet.LogJSON("SBNetGetPlayerState : Exception", request.exception.Message);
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
		CTNet.LogJSON("SBNetGetPlayerState : response", responseText);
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
			GetPlayerStateResponse getPlayerStateResponse = GetPlayerStateResponse.fromObject(serializedObject);
			if (getPlayerStateResponse == null)
			{
				status = 268435463;
			}
			callback(status, getPlayerStateResponse);
		}
		else
		{
			callback(status, null);
		}
	}
}
