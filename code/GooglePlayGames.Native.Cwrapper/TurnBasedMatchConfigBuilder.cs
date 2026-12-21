// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 567527-567559

internal static class TurnBasedMatchConfigBuilder // TypeDefIndex: 11415
{
	// Methods

	// RVA: 0x22089CC Offset: 0x22089CC VA: 0x22089CC
	internal static extern void TurnBasedMatchConfig_Builder_PopulateFromPlayerSelectUIResponse(HandleRef self, IntPtr response) { }

	// RVA: 0x2208A5C Offset: 0x2208A5C VA: 0x2208A5C
	internal static extern void TurnBasedMatchConfig_Builder_SetVariant(HandleRef self, uint variant) { }

	// RVA: 0x2208AEC Offset: 0x2208AEC VA: 0x2208AEC
	internal static extern void TurnBasedMatchConfig_Builder_AddPlayerToInvite(HandleRef self, string player_id) { }

	// RVA: 0x2208B90 Offset: 0x2208B90 VA: 0x2208B90
	internal static extern IntPtr TurnBasedMatchConfig_Builder_Construct() { }

	// RVA: 0x2208C04 Offset: 0x2208C04 VA: 0x2208C04
	internal static extern void TurnBasedMatchConfig_Builder_SetExclusiveBitMask(HandleRef self, ulong exclusive_bit_mask) { }

	// RVA: 0x2208C94 Offset: 0x2208C94 VA: 0x2208C94
	internal static extern void TurnBasedMatchConfig_Builder_SetMaximumAutomatchingPlayers(HandleRef self, uint maximum_automatching_players) { }

	// RVA: 0x2208D24 Offset: 0x2208D24 VA: 0x2208D24
	internal static extern IntPtr TurnBasedMatchConfig_Builder_Create(HandleRef self) { }

	// RVA: 0x2208DA4 Offset: 0x2208DA4 VA: 0x2208DA4
	internal static extern void TurnBasedMatchConfig_Builder_SetMinimumAutomatchingPlayers(HandleRef self, uint minimum_automatching_players) { }

	// RVA: 0x2208E34 Offset: 0x2208E34 VA: 0x2208E34
	internal static extern void TurnBasedMatchConfig_Builder_Dispose(HandleRef self) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
