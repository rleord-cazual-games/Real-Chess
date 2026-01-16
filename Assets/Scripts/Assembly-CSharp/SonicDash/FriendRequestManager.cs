using System.Collections.Generic;
using System.Runtime.InteropServices;
using CTNetTypes;
using SonicDash.Events;

namespace SonicDash
{
	public class FriendRequestManager : MonoSingleton<FriendRequestManager>
	{
		public enum RequestStatus
		{
			Pending = 0,
			Sent = 1,
			Accepted = 2,
			Error_Limit = 3,
			Error_NotFound = 4,
			Deleted = 5
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		[PlayerStateStruct]
		public struct PendingFriendRequest
		{
			public long RequestId { get; set; }

			public string FriendCode { get; set; }

			public RequestStatus RequestCurrentStatus { get; set; }
		}

		private List<EventLeaderboardScore> m_requestsScoresList = new List<EventLeaderboardScore>();

		private long idCounter = -10000L;

		public int NumPendingRequests { get; private set; }

		public ActiveFriend LastAddedFriend { get; private set; }

		public void AddRequest(string friendCode)
		{
			if (!ChangeRequestStatus(friendCode, RequestStatus.Pending))
			{
				PendingFriendRequest request = new PendingFriendRequest
				{
					RequestId = idCounter--,
					FriendCode = friendCode,
					RequestCurrentStatus = RequestStatus.Pending
				};
				NumPendingRequests++;
				using (NonCriticalPlayerStateWriter nonCriticalPlayerStateWriter = new NonCriticalPlayerStateWriter())
				{
					nonCriticalPlayerStateWriter.PlayerState.AddFriendRequest(request);
				}
			}
			HLEventDispatch.GenerateEvent("LeaderboardFriendRequestChanged", friendCode, false);
		}

		public string GetFirstPendingRequestCode()
		{
			if (NumPendingRequests > 0)
			{
				for (int i = 0; i < PlayerState.Instance.FriendsRequests.Count; i++)
				{
					if (PlayerState.Instance.FriendsRequests[i].RequestCurrentStatus == RequestStatus.Pending)
					{
						return PlayerState.Instance.FriendsRequests[i].FriendCode;
					}
				}
			}
			return null;
		}

		public bool ChangeRequestStatus(string friendCode, RequestStatus newStatus)
		{
			for (int i = 0; i < PlayerState.Instance.FriendsRequests.Count; i++)
			{
				if (PlayerState.Instance.FriendsRequests[i].FriendCode.Equals(friendCode))
				{
					PendingFriendRequest pendingFriendRequest = new PendingFriendRequest
					{
						FriendCode = friendCode,
						RequestCurrentStatus = newStatus
					};
					using (NonCriticalPlayerStateWriter nonCriticalPlayerStateWriter = new NonCriticalPlayerStateWriter())
					{
						nonCriticalPlayerStateWriter.PlayerState.ChangeFriendRequestStatus(friendCode, newStatus);
					}
					UpdateNumberPendingRequests();
					return true;
				}
			}
			return false;
		}

		public List<EventLeaderboardScore> GetRequestsScoresForLeaderboard()
		{
			m_requestsScoresList.Clear();
			for (int i = 0; i < PlayerState.Instance.FriendsRequests.Count; i++)
			{
				if (PlayerState.Instance.FriendsRequests[i].RequestCurrentStatus != RequestStatus.Accepted && PlayerState.Instance.FriendsRequests[i].RequestCurrentStatus != RequestStatus.Deleted)
				{
					m_requestsScoresList.Add(new EventLeaderboardScore(PlayerState.Instance.FriendsRequests[i]));
				}
			}
			return m_requestsScoresList;
		}

		protected override void Awake()
		{
			base.Awake();
			HLEventDispatch.RegisterInterest("AddCustomFriendResponse", this);
			HLEventDispatch.RegisterInterest("PlayerStateLoadComplete", this);
			if (PlayerState.Instance != null)
			{
				UpdateNumberPendingRequests();
			}
		}

		private void UpdateNumberPendingRequests()
		{
			NumPendingRequests = 0;
			for (int i = 0; i < PlayerState.Instance.FriendsRequests.Count; i++)
			{
				if (PlayerState.Instance.FriendsRequests[i].RequestCurrentStatus == RequestStatus.Pending)
				{
					NumPendingRequests++;
				}
			}
		}

		private void Event_AddCustomFriendResponse(CustomFriendResponse response, string friendCode)
		{
			if (response != null)
			{
				if (response.Result == 1 || response.Result == 4)
				{
					ChangeRequestStatus(friendCode, RequestStatus.Accepted);
				}
				else if (response.Result == 3)
				{
					ChangeRequestStatus(friendCode, RequestStatus.Error_Limit);
				}
				else
				{
					ChangeRequestStatus(friendCode, RequestStatus.Error_NotFound);
				}
			}
		}

		private void Event_PlayerStateLoadComplete(PlayerState state)
		{
			UpdateNumberPendingRequests();
		}
	}
}
