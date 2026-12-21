using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class RealtimeManager
{
	internal class RealTimeRoomResponse : BaseReferenceHolder
	{
		internal RealTimeRoomResponse(IntPtr selfPointer)
		{
			throw null;
		}

		internal CommonErrorStatus.MultiplayerStatus ResponseStatus()
		{
			throw null;
		}

		internal bool RequestSucceeded()
		{
			throw null;
		}

		internal NativeRealTimeRoom Room()
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal static RealTimeRoomResponse FromPointer(IntPtr pointer)
		{
			throw null;
		}
	}

	internal class RoomInboxUIResponse : BaseReferenceHolder
	{
		internal RoomInboxUIResponse(IntPtr selfPointer)
		{
			throw null;
		}

		internal CommonErrorStatus.UIStatus ResponseStatus()
		{
			throw null;
		}

		internal MultiplayerInvitation Invitation()
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal static RoomInboxUIResponse FromPointer(IntPtr pointer)
		{
			throw null;
		}
	}

	internal class WaitingRoomUIResponse : BaseReferenceHolder
	{
		internal WaitingRoomUIResponse(IntPtr selfPointer)
		{
			throw null;
		}

		internal CommonErrorStatus.UIStatus ResponseStatus()
		{
			throw null;
		}

		internal NativeRealTimeRoom Room()
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal static WaitingRoomUIResponse FromPointer(IntPtr pointer)
		{
			throw null;
		}
	}

	internal class FetchInvitationsResponse : BaseReferenceHolder
	{
		internal FetchInvitationsResponse(IntPtr selfPointer)
		{
			throw null;
		}

		internal bool RequestSucceeded()
		{
			throw null;
		}

		internal CommonErrorStatus.ResponseStatus ResponseStatus()
		{
			throw null;
		}

		internal IEnumerable<MultiplayerInvitation> Invitations()
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal static FetchInvitationsResponse FromPointer(IntPtr pointer)
		{
			throw null;
		}

		private MultiplayerInvitation _003CInvitations_003Eb__3_0(UIntPtr index)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<MultiplayerParticipant, IntPtr> _003C_003E9__19_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal IntPtr _003CSendUnreliableMessageToSpecificParticipants_003Eb__19_0(MultiplayerParticipant r)
		{
			throw null;
		}
	}

	private readonly GameServices mGameServices;

	internal RealtimeManager(GameServices gameServices)
	{
		throw null;
	}

	internal void CreateRoom(RealtimeRoomConfig config, RealTimeEventListenerHelper helper, Action<RealTimeRoomResponse> callback)
	{
		throw null;
	}

	internal void ShowPlayerSelectUI(uint minimumPlayers, uint maxiumPlayers, bool allowAutomatching, Action<PlayerSelectUIResponse> callback)
	{
		throw null;
	}

	internal static void InternalPlayerSelectUIcallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal static void InternalRealTimeRoomCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal static void InternalRoomInboxUICallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void ShowRoomInboxUI(Action<RoomInboxUIResponse> callback)
	{
		throw null;
	}

	internal void ShowWaitingRoomUI(NativeRealTimeRoom room, uint minimumParticipantsBeforeStarting, Action<WaitingRoomUIResponse> callback)
	{
		throw null;
	}

	internal static void InternalWaitingRoomUICallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal static void InternalFetchInvitationsCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void FetchInvitations(Action<FetchInvitationsResponse> callback)
	{
		throw null;
	}

	internal static void InternalLeaveRoomCallback(CommonErrorStatus.ResponseStatus response, IntPtr data)
	{
		throw null;
	}

	internal void LeaveRoom(NativeRealTimeRoom room, Action<CommonErrorStatus.ResponseStatus> callback)
	{
		throw null;
	}

	internal void AcceptInvitation(MultiplayerInvitation invitation, RealTimeEventListenerHelper listener, Action<RealTimeRoomResponse> callback)
	{
		throw null;
	}

	internal void DeclineInvitation(MultiplayerInvitation invitation)
	{
		throw null;
	}

	internal void SendReliableMessage(NativeRealTimeRoom room, MultiplayerParticipant participant, byte[] data, Action<CommonErrorStatus.MultiplayerStatus> callback)
	{
		throw null;
	}

	internal static void InternalSendReliableMessageCallback(CommonErrorStatus.MultiplayerStatus response, IntPtr data)
	{
		throw null;
	}

	internal void SendUnreliableMessageToAll(NativeRealTimeRoom room, byte[] data)
	{
		throw null;
	}

	internal void SendUnreliableMessageToSpecificParticipants(NativeRealTimeRoom room, List<MultiplayerParticipant> recipients, byte[] data)
	{
		throw null;
	}

	private static IntPtr ToCallbackPointer(Action<RealTimeRoomResponse> callback)
	{
		throw null;
	}
}
