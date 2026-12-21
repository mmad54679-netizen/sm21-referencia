// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 566858-566890

internal static class RealTimeRoomConfigBuilder // TypeDefIndex: 11388
{
	// Methods

	// RVA: 0x288D924 Offset: 0x288D924 VA: 0x288D924
	internal static extern void RealTimeRoomConfig_Builder_PopulateFromPlayerSelectUIResponse(HandleRef self, IntPtr response) { }

	// RVA: 0x288D9B4 Offset: 0x288D9B4 VA: 0x288D9B4
	internal static extern void RealTimeRoomConfig_Builder_SetVariant(HandleRef self, uint variant) { }

	// RVA: 0x288DA44 Offset: 0x288DA44 VA: 0x288DA44
	internal static extern void RealTimeRoomConfig_Builder_AddPlayerToInvite(HandleRef self, string player_id) { }

	// RVA: 0x288DAE8 Offset: 0x288DAE8 VA: 0x288DAE8
	internal static extern IntPtr RealTimeRoomConfig_Builder_Construct() { }

	// RVA: 0x288DB5C Offset: 0x288DB5C VA: 0x288DB5C
	internal static extern void RealTimeRoomConfig_Builder_SetExclusiveBitMask(HandleRef self, ulong exclusive_bit_mask) { }

	// RVA: 0x288DBEC Offset: 0x288DBEC VA: 0x288DBEC
	internal static extern void RealTimeRoomConfig_Builder_SetMaximumAutomatchingPlayers(HandleRef self, uint maximum_automatching_players) { }

	// RVA: 0x288DC7C Offset: 0x288DC7C VA: 0x288DC7C
	internal static extern IntPtr RealTimeRoomConfig_Builder_Create(HandleRef self) { }

	// RVA: 0x288DCFC Offset: 0x288DCFC VA: 0x288DCFC
	internal static extern void RealTimeRoomConfig_Builder_SetMinimumAutomatchingPlayers(HandleRef self, uint minimum_automatching_players) { }

	// RVA: 0x288DD8C Offset: 0x288DD8C VA: 0x288DD8C
	internal static extern void RealTimeRoomConfig_Builder_Dispose(HandleRef self) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
