using System.Collections;
using System.Text;
using CTNetTypes;

internal class CTNetRedeemPromoCode
{
	public delegate void RedeemPromoCodeCallback(int status, object value);

	public static IEnumerator send(string promoCode, RedeemPromoCodeCallback callback)
	{
		if (CTNet.AuthenticationToken == null)
		{
			callback(268435464, null);
			yield break;
		}
		int checksum = 1;
		StringBuilder sb = new StringBuilder();
		sb.Append(CTNet.BaseURL);
		sb.Append("RedeemPromoCode.hl?guid=");
		sb.Append(checksum.ToString());
		sb.Append("&code=");
		sb.Append(promoCode);
		CTNet.LogJSON("CTNetRedeemPromoCode : request", sb.ToString());
		HLNetHTTPRequest request = CTNet.CreateGetRequest(sb.ToString());
		yield return request.Wait();
		if (request.exception != null)
		{
			CTNet.LogJSON("CTNetRedeemPromoCode : Exception", request.exception.Message);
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
		CTNet.LogJSON("CTNetRedeemPromoCode : response", responseText);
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
			RedeemPromocodeResponse redeemPromocodeResponse = RedeemPromocodeResponse.fromObject(serializedObject);
			if (redeemPromocodeResponse == null)
			{
				status = 268435463;
			}
			else
			{
				CTNet.AuthenticationToken = redeemPromocodeResponse.AuthenticationToken;
			}
			callback(status, redeemPromocodeResponse);
		}
		else
		{
			callback(status, null);
		}
	}
}
