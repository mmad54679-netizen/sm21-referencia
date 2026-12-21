// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 566282-566332

internal static class PlayerManager // TypeDefIndex: 11366
{
	// Methods

	// RVA: 0x2887380 Offset: 0x2887380 VA: 0x2887380
	internal static extern void PlayerManager_FetchInvitable(HandleRef self, Types.DataSource data_source, PlayerManager.FetchListCallback callback, IntPtr callback_arg) { }

	// RVA: 0x288742C Offset: 0x288742C VA: 0x288742C
	internal static extern void PlayerManager_FetchConnected(HandleRef self, Types.DataSource data_source, PlayerManager.FetchListCallback callback, IntPtr callback_arg) { }

	// RVA: 0x28874D8 Offset: 0x28874D8 VA: 0x28874D8
	internal static extern void PlayerManager_Fetch(HandleRef self, Types.DataSource data_source, string player_id, PlayerManager.FetchCallback callback, IntPtr callback_arg) { }

	// RVA: 0x28875A4 Offset: 0x28875A4 VA: 0x28875A4
	internal static extern void PlayerManager_FetchRecentlyPlayed(HandleRef self, Types.DataSource data_source, PlayerManager.FetchListCallback callback, IntPtr callback_arg) { }

	// RVA: 0x2887654 Offset: 0x2887654 VA: 0x2887654
	internal static extern void PlayerManager_FetchSelf(HandleRef self, Types.DataSource data_source, PlayerManager.FetchSelfCallback callback, IntPtr callback_arg) { }

	// RVA: 0x2887704 Offset: 0x2887704 VA: 0x2887704
	internal static extern void PlayerManager_FetchSelfResponse_Dispose(HandleRef self) { }

	// RVA: 0x2887784 Offset: 0x2887784 VA: 0x2887784
	internal static extern CommonErrorStatus.ResponseStatus PlayerManager_FetchSelfResponse_GetStatus(HandleRef self) { }

	// RVA: 0x2887804 Offset: 0x2887804 VA: 0x2887804
	internal static extern IntPtr PlayerManager_FetchSelfResponse_GetData(HandleRef self) { }

	// RVA: 0x2887884 Offset: 0x2887884 VA: 0x2887884
	internal static extern void PlayerManager_FetchResponse_Dispose(HandleRef self) { }

	// RVA: 0x2887904 Offset: 0x2887904 VA: 0x2887904
	internal static extern CommonErrorStatus.ResponseStatus PlayerManager_FetchResponse_GetStatus(HandleRef self) { }

	// RVA: 0x2887984 Offset: 0x2887984 VA: 0x2887984
	internal static extern IntPtr PlayerManager_FetchResponse_GetData(HandleRef self) { }

	// RVA: 0x2887A04 Offset: 0x2887A04 VA: 0x2887A04
	internal static extern void PlayerManager_FetchListResponse_Dispose(HandleRef self) { }

	// RVA: 0x2887A84 Offset: 0x2887A84 VA: 0x2887A84
	internal static extern CommonErrorStatus.ResponseStatus PlayerManager_FetchListResponse_GetStatus(HandleRef self) { }

	// RVA: 0x2887B04 Offset: 0x2887B04 VA: 0x2887B04
	internal static extern UIntPtr PlayerManager_FetchListResponse_GetData_Length(HandleRef self) { }

	// RVA: 0x2887B84 Offset: 0x2887B84 VA: 0x2887B84
	internal static extern IntPtr PlayerManager_FetchListResponse_GetData_GetElement(HandleRef self, UIntPtr index) { }
}

// Namespace: 
