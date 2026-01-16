namespace Hardlight
{
	public enum PaymentErrorCode
	{
		Unknown = 0,
		ClientInvalid = 1,
		PaymentCancelled = 2,
		PaymentInvalid = 3,
		PaymentNotAllowed = 4,
		InvalidReceipt = 5,
		UnverifiedReceipt = 6,
		HaveReachedSpendingLimit = 7
	}
}
