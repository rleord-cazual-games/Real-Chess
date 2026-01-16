using System;

namespace Hardlight
{
	public interface ILegalPlugin
	{
		void RequestPlayerAge(Action<int> callback);

		void RequestConsent(bool underAge, Action callback);

		void OnDataChange(LegalModule.RequestAccessData newDataToSave);

		void OnAccessGranted(bool restrictedMode);

		void OnAccessRevoked(bool dueToOptOut);

		string GetLegalDocumentsFileURL();
	}
}
