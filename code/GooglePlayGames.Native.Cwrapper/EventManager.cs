// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 565490-565522

internal static class EventManager // TypeDefIndex: 11333
{
	// Methods

	// RVA: 0x287EF34 Offset: 0x287EF34 VA: 0x287EF34
	internal static extern void EventManager_FetchAll(HandleRef self, Types.DataSource data_source, EventManager.FetchAllCallback callback, IntPtr callback_arg) { }

	// RVA: 0x287EFE4 Offset: 0x287EFE4 VA: 0x287EFE4
	internal static extern void EventManager_Fetch(HandleRef self, Types.DataSource data_source, string event_id, EventManager.FetchCallback callback, IntPtr callback_arg) { }

	// RVA: 0x287F0B0 Offset: 0x287F0B0 VA: 0x287F0B0
	internal static extern void EventManager_Increment(HandleRef self, string event_id, uint steps) { }

	// RVA: 0x287F15C Offset: 0x287F15C VA: 0x287F15C
	internal static extern void EventManager_FetchAllResponse_Dispose(HandleRef self) { }

	// RVA: 0x287F1DC Offset: 0x287F1DC VA: 0x287F1DC
	internal static extern CommonErrorStatus.ResponseStatus EventManager_FetchAllResponse_GetStatus(HandleRef self) { }

	// RVA: 0x287F25C Offset: 0x287F25C VA: 0x287F25C
	internal static extern UIntPtr EventManager_FetchAllResponse_GetData(HandleRef self, IntPtr[] out_arg, UIntPtr out_size) { }

	// RVA: 0x287F2FC Offset: 0x287F2FC VA: 0x287F2FC
	internal static extern void EventManager_FetchResponse_Dispose(HandleRef self) { }

	// RVA: 0x287F37C Offset: 0x287F37C VA: 0x287F37C
	internal static extern CommonErrorStatus.ResponseStatus EventManager_FetchResponse_GetStatus(HandleRef self) { }

	// RVA: 0x287F3FC Offset: 0x287F3FC VA: 0x287F3FC
	internal static extern IntPtr EventManager_FetchResponse_GetData(HandleRef self) { }
}

// Namespace: 
