// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 566142-566168

internal static class NearbyConnectionsBuilder // TypeDefIndex: 11359
{
	// Methods

	// RVA: 0x2885EC0 Offset: 0x2885EC0 VA: 0x2885EC0
	internal static extern void NearbyConnections_Builder_SetOnInitializationFinished(HandleRef self, NearbyConnectionsBuilder.OnInitializationFinishedCallback callback, IntPtr callback_arg) { }

	// RVA: 0x2885F60 Offset: 0x2885F60 VA: 0x2885F60
	internal static extern IntPtr NearbyConnections_Builder_Construct() { }

	// RVA: 0x2885FD4 Offset: 0x2885FD4 VA: 0x2885FD4
	internal static extern void NearbyConnections_Builder_SetClientId(HandleRef self, long client_id) { }

	// RVA: 0x2886064 Offset: 0x2886064 VA: 0x2886064
	internal static extern void NearbyConnections_Builder_SetOnLog(HandleRef self, NearbyConnectionsBuilder.OnLogCallback callback, IntPtr callback_arg, Types.LogLevel min_level) { }

	// RVA: 0x2886114 Offset: 0x2886114 VA: 0x2886114
	internal static extern void NearbyConnections_Builder_SetDefaultOnLog(HandleRef self, Types.LogLevel min_level) { }

	// RVA: 0x28861A4 Offset: 0x28861A4 VA: 0x28861A4
	internal static extern IntPtr NearbyConnections_Builder_Create(HandleRef self, IntPtr platform) { }

	// RVA: 0x2886234 Offset: 0x2886234 VA: 0x2886234
	internal static extern void NearbyConnections_Builder_Dispose(HandleRef self) { }
}

// Namespace: 
