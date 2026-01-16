using System.Collections;
using System.Text;
using CTNetTypes;
using UnityEngine;

internal class CTNetLogin
{
	public delegate void LoginCallback(int status, object value);

	private static long calculateCheck(long input)
	{
		input /= 10;
		long num = 0L;
		int num2 = 0;
		while (input != 0)
		{
			long num3 = input % 10;
			num += num3;
			num2++;
			input /= 10;
		}
		return num % 10;
	}

	public static IEnumerator send(LoginRequest loginRequest, LoginCallback callback)
	{
		long hshake = 0L;
		StringBuilder sbf = new StringBuilder();
		sbf.Append(CTNet.BaseURL);
		sbf.Append("First.hl?version=");
		sbf.Append(loginRequest.Version.ToString());
		sbf.Append("&deviceId=");
		sbf.Append(loginRequest.DeviceId);
		CTNet.LogJSON("CTNetLogin : request : first", sbf.ToString());
		HLNetHTTPRequest request = HLNetHTTPRequest.CreateGetRequest(sbf.ToString(), null);
		yield return request.Wait();
		if (request.exception != null)
		{
			CTNet.LogJSON("CTNetLogin : Exception", request.exception.Message);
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
		CTNet.LogJSON("CTNetLogin : response : first", request.response.Text);
		HLNetObjectMap serializedObject = HLNetJSONSerializer.Decode<HLNetObjectMap>(request.response.Bytes);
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
			FirstResponse firstResponse = FirstResponse.fromObject(serializedObject);
			if (firstResponse == null)
			{
				status = 268435463;
				callback(status, null);
				yield break;
			}
			hshake = firstResponse.Hshake;
			long val = hshake / 13;
			int salt = Random.Range(1, 4096);
			val ^= salt;
			long chk = calculateCheck(val);
			val /= 10;
			val = val * 10 + chk;
			hshake = val;
			loginRequest.Hshake = hshake;
			StringBuilder sb = new StringBuilder();
			sb.Append(CTNet.BaseURL);
			sb.Append("Login.hl");
			HLNetObjectMap loginRequestObject = loginRequest.toObject();
			if (loginRequestObject == null)
			{
				callback(268435462, null);
				yield break;
			}
			string jsonString = HLNetJSONSerializer.Encode(loginRequestObject);
			if (jsonString == null)
			{
				callback(268435462, null);
				yield break;
			}
			CTNet.LogJSON("CTNetLogin : request:", jsonString);
			HLNetHTTPRequest request2 = CTNet.CreatePostRequest(sb.ToString(), jsonString, false);
			request2.timeout = 5f;
			yield return request2.Wait();
			if (request2.exception != null)
			{
				CTNet.LogJSON("CTNetLogin : Exception", request2.exception.Message);
				callback(268435457, null);
				yield break;
			}
			if (request2.response == null)
			{
				callback(268435458, null);
				yield break;
			}
			if (request2.response.status != 200)
			{
				callback(536870912 + request2.response.status, null);
				yield break;
			}
			string responseText = HLNetCrypto.Decode(request2.response);
			CTNet.LogJSON("CTNetLogin : response", responseText);
			HLNetObjectMap serializedObject2 = HLNetJSONSerializer.Decode<HLNetObjectMap>(responseText);
			int status2;
			if (serializedObject2 == null)
			{
				callback(268435459, null);
			}
			else if (!serializedObject2.deserialize("status", out status2, false))
			{
				callback(268435460, null);
			}
			else if (status2 == 0)
			{
				LoginResponse loginResponse = LoginResponse.fromObject(serializedObject2);
				if (loginResponse == null)
				{
					status2 = 268435463;
				}
				else
				{
					CTNet.AuthenticationToken = loginResponse.AuthenticationToken;
					CTNet.LocalPlayerId = loginResponse.PlayerId;
				}
				callback(status2, loginResponse);
			}
			else
			{
				callback(status2, null);
			}
		}
		else
		{
			callback(status, null);
		}
	}
}
