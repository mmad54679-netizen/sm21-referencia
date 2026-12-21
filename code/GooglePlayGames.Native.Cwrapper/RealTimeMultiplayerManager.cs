// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 566579-566659

internal static class RealTimeMultiplayerManager // TypeDefIndex: 11378
{
	// Methods

	// RVA: 0x288A778 Offset: 0x288A778 VA: 0x288A778
	internal static extern void RealTimeMultiplayerManager_CreateRealTimeRoom(HandleRef self, IntPtr config, IntPtr helper, RealTimeMultiplayerManager.RealTimeRoomCallback callback, IntPtr callback_arg) { }

	// RVA: 0x288A830 Offset: 0x288A830 VA: 0x288A830
	internal static extern void RealTimeMultiplayerManager_LeaveRoom(HandleRef self, IntPtr room, RealTimeMultiplayerManager.LeaveRoomCallback callback, IntPtr callback_arg) { }

	// RVA: 0x288A8E0 Offset: 0x288A8E0 VA: 0x288A8E0
	internal static extern void RealTimeMultiplayerManager_SendUnreliableMessage(HandleRef self, IntPtr room, IntPtr[] participants, UIntPtr participants_size, byte[] data, UIntPtr data_size) { }

	// RVA: 0x288A9AC Offset: 0x288A9AC VA: 0x288A9AC
	internal static extern void RealTimeMultiplayerManager_ShowWaitingRoomUI(HandleRef self, IntPtr room, uint min_participants_to_start, RealTimeMultiplayerManager.WaitingRoomUICallback callback, IntPtr callback_arg) { }

	// RVA: 0x288AA64 Offset: 0x288AA64 VA: 0x288AA64
	internal static extern void RealTimeMultiplayerManager_ShowPlayerSelectUI(HandleRef self, uint minimum_players, uint maximum_players, bool allow_automatch, RealTimeMultiplayerManager.PlayerSelectUICallback callback, IntPtr callback_arg) { }

	// RVA: 0x288AB2C Offset: 0x288AB2C VA: 0x288AB2C
	internal static extern void RealTimeMultiplayerManager_DismissInvitation(HandleRef self, IntPtr invitation) { }

	// RVA: 0x288ABBC Offset: 0x288ABBC VA: 0x288ABBC
	internal static extern void RealTimeMultiplayerManager_DeclineInvitation(HandleRef self, IntPtr invitation) { }

	// RVA: 0x288AC4C Offset: 0x288AC4C VA: 0x288AC4C
	internal static extern void RealTimeMultiplayerManager_SendReliableMessage(HandleRef self, IntPtr room, IntPtr participant, byte[] data, UIntPtr data_size, RealTimeMultiplayerManager.SendReliableMessageCallback callback, IntPtr callback_arg) { }

	// RVA: 0x288AD28 Offset: 0x288AD28 VA: 0x288AD28
	internal static extern void RealTimeMultiplayerManager_AcceptInvitation(HandleRef self, IntPtr invitation, IntPtr helper, RealTimeMultiplayerManager.RealTimeRoomCallback callback, IntPtr callback_arg) { }

	// RVA: 0x288ADE0 Offset: 0x288ADE0 VA: 0x288ADE0
	internal static extern void RealTimeMultiplayerManager_FetchInvitations(HandleRef self, RealTimeMultiplayerManager.FetchInvitationsCallback callback, IntPtr callback_arg) { }

	// RVA: 0x288AE80 Offset: 0x288AE80 VA: 0x288AE80
	internal static extern void RealTimeMultiplayerManager_SendUnreliableMessageToOthers(HandleRef self, IntPtr room, byte[] data, UIntPtr data_size) { }

	// RVA: 0x288AF30 Offset: 0x288AF30 VA: 0x288AF30
	internal static extern void RealTimeMultiplayerManager_ShowRoomInboxUI(HandleRef self, RealTimeMultiplayerManager.RoomInboxUICallback callback, IntPtr callback_arg) { }

	// RVA: 0x288AFD0 Offset: 0x288AFD0 VA: 0x288AFD0
	internal static extern void RealTimeMultiplayerManager_RealTimeRoomResponse_Dispose(HandleRef self) { }

	// RVA: 0x288B050 Offset: 0x288B050 VA: 0x288B050
	internal static extern CommonErrorStatus.MultiplayerStatus RealTimeMultiplayerManager_RealTimeRoomResponse_GetStatus(HandleRef self) { }

	// RVA: 0x288B0D0 Offset: 0x288B0D0 VA: 0x288B0D0
	internal static extern IntPtr RealTimeMultiplayerManager_RealTimeRoomResponse_GetRoom(HandleRef self) { }

	// RVA: 0x288B150 Offset: 0x288B150 VA: 0x288B150
	internal static extern void RealTimeMultiplayerManager_RoomInboxUIResponse_Dispose(HandleRef self) { }

	// RVA: 0x288B1D0 Offset: 0x288B1D0 VA: 0x288B1D0
	internal static extern CommonErrorStatus.UIStatus RealTimeMultiplayerManager_RoomInboxUIResponse_GetStatus(HandleRef self) { }

	// RVA: 0x288B250 Offset: 0x288B250 VA: 0x288B250
	internal static extern IntPtr RealTimeMultiplayerManager_RoomInboxUIResponse_GetInvitation(HandleRef self) { }

	// RVA: 0x288B2D0 Offset: 0x288B2D0 VA: 0x288B2D0
	internal static extern void RealTimeMultiplayerManager_WaitingRoomUIResponse_Dispose(HandleRef self) { }

	// RVA: 0x288B350 Offset: 0x288B350 VA: 0x288B350
	internal static extern CommonErrorStatus.UIStatus RealTimeMultiplayerManager_WaitingRoomUIResponse_GetStatus(HandleRef self) { }

	// RVA: 0x288B3D0 Offset: 0x288B3D0 VA: 0x288B3D0
	internal static extern IntPtr RealTimeMultiplayerManager_WaitingRoomUIResponse_GetRoom(HandleRef self) { }

	// RVA: 0x288B450 Offset: 0x288B450 VA: 0x288B450
	internal static extern void RealTimeMultiplayerManager_FetchInvitationsResponse_Dispose(HandleRef self) { }

	// RVA: 0x288B4D0 Offset: 0x288B4D0 VA: 0x288B4D0
	internal static extern CommonErrorStatus.ResponseStatus RealTimeMultiplayerManager_FetchInvitationsResponse_GetStatus(HandleRef self) { }

	// RVA: 0x288B550 Offset: 0x288B550 VA: 0x288B550
	internal static extern UIntPtr RealTimeMultiplayerManager_FetchInvitationsResponse_GetInvitations_Length(HandleRef self) { }

	// RVA: 0x288B5D0 Offset: 0x288B5D0 VA: 0x288B5D0
	internal static extern IntPtr RealTimeMultiplayerManager_FetchInvitationsResponse_GetInvitations_GetElement(HandleRef self, UIntPtr index) { }
}

// Namespace: 
