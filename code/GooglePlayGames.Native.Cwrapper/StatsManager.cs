// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 567278-567295

internal static class StatsManager // TypeDefIndex: 11402
{
	// Methods

	// RVA: 0x2207360 Offset: 0x2207360 VA: 0x2207360
	internal static extern void StatsManager_FetchForPlayer(HandleRef self, Types.DataSource data_source, StatsManager.FetchForPlayerCallback callback, IntPtr callback_arg) { }

	// RVA: 0x2207410 Offset: 0x2207410 VA: 0x2207410
	internal static extern void StatsManager_FetchForPlayerResponse_Dispose(HandleRef self) { }

	// RVA: 0x2207490 Offset: 0x2207490 VA: 0x2207490
	internal static extern CommonErrorStatus.ResponseStatus StatsManager_FetchForPlayerResponse_GetStatus(HandleRef self) { }

	// RVA: 0x2207510 Offset: 0x2207510 VA: 0x2207510
	internal static extern IntPtr StatsManager_FetchForPlayerResponse_GetData(HandleRef self) { }
}

// Namespace: 
