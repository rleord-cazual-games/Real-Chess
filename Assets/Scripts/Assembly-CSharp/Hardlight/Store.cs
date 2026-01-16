using UnityEngine;

namespace Hardlight
{
	public class Store
	{
		public const string UnknownResponseString = "??";

		private static AndroidJavaClass s_storeInterface;

		public static void Initalise()
		{
			try
			{
				s_storeInterface = new AndroidJavaClass("com.sega.sonicboomandroid.plugin.store.HLStoreInterface");
				s_storeInterface.CallStatic("Initialise", false);
			}
			catch (AndroidJavaException)
			{
				s_storeInterface = null;
			}
		}

		public static void Start()
		{
		}

		public static void Update()
		{
			if (s_storeInterface != null)
			{
				s_storeInterface.CallStatic("Update");
			}
		}

		public static ProductStateCode GetProductState(string ProductID)
		{
			if (s_storeInterface != null)
			{
				return (ProductStateCode)s_storeInterface.CallStatic<int>("GetProductInfo", new object[1] { ProductID });
			}
			return ProductStateCode.None;
		}

		public static string GetProductCost(string ProductID)
		{
			ProductStateCode productState = GetProductState(ProductID);
			if (s_storeInterface != null && productState == ProductStateCode.Done)
			{
				return s_storeInterface.CallStatic<string>("GetProductInfoPrice", new object[0]);
			}
			return "??";
		}

		public static string GetProductCostClean(string ProductID)
		{
			ProductStateCode productState = GetProductState(ProductID);
			if (s_storeInterface != null && productState == ProductStateCode.Done)
			{
				return s_storeInterface.CallStatic<string>("GetProductInfoPriceClean", new object[0]);
			}
			return "??";
		}

		public static string GetProductCurrencyCode(string ProductID)
		{
			ProductStateCode productState = GetProductState(ProductID);
			if (s_storeInterface != null && productState == ProductStateCode.Done)
			{
				return s_storeInterface.CallStatic<string>("GetProductInfoCurrencyCode", new object[0]);
			}
			return "??";
		}

		public static string GetProductName(string ProductID)
		{
			ProductStateCode productState = GetProductState(ProductID);
			if (s_storeInterface != null && productState == ProductStateCode.Done)
			{
				return s_storeInterface.CallStatic<string>("GetProductInfoName", new object[0]);
			}
			return "??";
		}

		public static string GetProductDesc(string ProductID)
		{
			ProductStateCode productState = GetProductState(ProductID);
			if (s_storeInterface != null && productState == ProductStateCode.Done)
			{
				return s_storeInterface.CallStatic<string>("GetProductInfoDesc", new object[0]);
			}
			return "??";
		}

		public static bool RequestPayment(string productID, int quantity, string callbackData)
		{
			if (s_storeInterface != null)
			{
				return s_storeInterface.CallStatic<bool>("RequestPayment", new object[3] { productID, quantity, callbackData });
			}
			return false;
		}

		public static void ResetProductInfo()
		{
			if (s_storeInterface != null)
			{
				s_storeInterface.CallStatic("StoreReset");
			}
		}

		public static void DirectPurchaseRequestedResult(string productID, bool Approved)
		{
			if (s_storeInterface != null)
			{
				s_storeInterface.CallStatic("DirectPaymentResult", productID, Approved);
			}
		}

		public static void RestorePurchases()
		{
			if (s_storeInterface != null)
			{
				s_storeInterface.CallStatic("RestorePurchases");
			}
		}

		public static void SetReceiptVerification(bool Flag)
		{
		}

		public static void RetryUnverifiedReceipts()
		{
		}

		public static void SetUserProperty(string key, string value)
		{
		}
	}
}
