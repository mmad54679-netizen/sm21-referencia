// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 563976-564051

internal class RealtimeManager // TypeDefIndex: 11274
{
	// Fields
	private readonly GameServices mGameServices; // 0x10

	// Methods

	// RVA: 0x1CDD2C4 Offset: 0x1CDD2C4 VA: 0x1CDD2C4
	internal void .ctor(GameServices gameServices) { }

	// RVA: 0x1CDD334 Offset: 0x1CDD334 VA: 0x1CDD334
	internal void CreateRoom(RealtimeRoomConfig config, RealTimeEventListenerHelper helper, Action<RealtimeManager.RealTimeRoomResponse> callback) { }

	// RVA: 0x1CDD4D0 Offset: 0x1CDD4D0 VA: 0x1CDD4D0
	internal void ShowPlayerSelectUI(uint minimumPlayers, uint maxiumPlayers, bool allowAutomatching, Action<PlayerSelectUIResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE640E4 Offset: 0xE640E4 VA: 0xE640E4
	// RVA: 0x1CDCCE8 Offset: 0x1CDCCE8 VA: 0x1CDCCE8
	internal static void InternalPlayerSelectUIcallback(IntPtr response, IntPtr data) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE64148 Offset: 0xE64148 VA: 0xE64148
	// RVA: 0x1CDCD70 Offset: 0x1CDCD70 VA: 0x1CDCD70
	internal static void InternalRealTimeRoomCallback(IntPtr response, IntPtr data) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE641AC Offset: 0xE641AC VA: 0xE641AC
	// RVA: 0x1CDCDF8 Offset: 0x1CDCDF8 VA: 0x1CDCDF8
	internal static void InternalRoomInboxUICallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CDD60C Offset: 0x1CDD60C VA: 0x1CDD60C
	internal void ShowRoomInboxUI(Action<RealtimeManager.RoomInboxUIResponse> callback) { }

	// RVA: 0x1CDD728 Offset: 0x1CDD728 VA: 0x1CDD728
	internal void ShowWaitingRoomUI(NativeRealTimeRoom room, uint minimumParticipantsBeforeStarting, Action<RealtimeManager.WaitingRoomUIResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE64210 Offset: 0xE64210 VA: 0xE64210
	// RVA: 0x1CDCE80 Offset: 0x1CDCE80 VA: 0x1CDCE80
	internal static void InternalWaitingRoomUICallback(IntPtr response, IntPtr data) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE64274 Offset: 0xE64274 VA: 0xE64274
	// RVA: 0x1CDCF08 Offset: 0x1CDCF08 VA: 0x1CDCF08
	internal static void InternalFetchInvitationsCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CDD888 Offset: 0x1CDD888 VA: 0x1CDD888
	internal void FetchInvitations(Action<RealtimeManager.FetchInvitationsResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE642D8 Offset: 0xE642D8 VA: 0xE642D8
	// RVA: 0x1CDCF90 Offset: 0x1CDCF90 VA: 0x1CDCF90
	internal static void InternalLeaveRoomCallback(CommonErrorStatus.ResponseStatus response, IntPtr data) { }

	// RVA: 0x1CDD9A4 Offset: 0x1CDD9A4 VA: 0x1CDD9A4
	internal void LeaveRoom(NativeRealTimeRoom room, Action<CommonErrorStatus.ResponseStatus> callback) { }

	// RVA: 0x1CDDAA0 Offset: 0x1CDDAA0 VA: 0x1CDDAA0
	internal void AcceptInvitation(MultiplayerInvitation invitation, RealTimeEventListenerHelper listener, Action<RealtimeManager.RealTimeRoomResponse> callback) { }

	// RVA: 0x1CDDB94 Offset: 0x1CDDB94 VA: 0x1CDDB94
	internal void DeclineInvitation(MultiplayerInvitation invitation) { }

	// RVA: 0x1CDDBF4 Offset: 0x1CDDBF4 VA: 0x1CDDBF4
	internal void SendReliableMessage(NativeRealTimeRoom room, MultiplayerParticipant participant, byte[] data, Action<CommonErrorStatus.MultiplayerStatus> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE6433C Offset: 0xE6433C VA: 0xE6433C
	// RVA: 0x1CDD110 Offset: 0x1CDD110 VA: 0x1CDD110
	internal static void InternalSendReliableMessageCallback(CommonErrorStatus.MultiplayerStatus response, IntPtr data) { }

	// RVA: 0x1CDDD68 Offset: 0x1CDDD68 VA: 0x1CDDD68
	internal void SendUnreliableMessageToAll(NativeRealTimeRoom room, byte[] data) { }

	// RVA: 0x1CDDE38 Offset: 0x1CDDE38 VA: 0x1CDDE38
	internal void SendUnreliableMessageToSpecificParticipants(NativeRealTimeRoom room, List<MultiplayerParticipant> recipients, byte[] data) { }

	// RVA: 0x1CDD428 Offset: 0x1CDD428 VA: 0x1CDD428
	private static IntPtr ToCallbackPointer(Action<RealtimeManager.RealTimeRoomResponse> callback) { }
}

// Namespace: 
