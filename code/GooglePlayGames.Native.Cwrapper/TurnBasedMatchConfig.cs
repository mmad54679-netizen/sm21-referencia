// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 567497-567526

internal static class TurnBasedMatchConfig // TypeDefIndex: 11414
{
	// Methods

	// RVA: 0x2208594 Offset: 0x2208594 VA: 0x2208594
	internal static extern UIntPtr TurnBasedMatchConfig_PlayerIdsToInvite_Length(HandleRef self) { }

	// RVA: 0x2208614 Offset: 0x2208614 VA: 0x2208614
	internal static extern UIntPtr TurnBasedMatchConfig_PlayerIdsToInvite_GetElement(HandleRef self, UIntPtr index, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x22086C4 Offset: 0x22086C4 VA: 0x22086C4
	internal static extern uint TurnBasedMatchConfig_Variant(HandleRef self) { }

	// RVA: 0x2208744 Offset: 0x2208744 VA: 0x2208744
	internal static extern long TurnBasedMatchConfig_ExclusiveBitMask(HandleRef self) { }

	// RVA: 0x22087C4 Offset: 0x22087C4 VA: 0x22087C4
	internal static extern bool TurnBasedMatchConfig_Valid(HandleRef self) { }

	// RVA: 0x220884C Offset: 0x220884C VA: 0x220884C
	internal static extern uint TurnBasedMatchConfig_MaximumAutomatchingPlayers(HandleRef self) { }

	// RVA: 0x22088CC Offset: 0x22088CC VA: 0x22088CC
	internal static extern uint TurnBasedMatchConfig_MinimumAutomatchingPlayers(HandleRef self) { }

	// RVA: 0x220894C Offset: 0x220894C VA: 0x220894C
	internal static extern void TurnBasedMatchConfig_Dispose(HandleRef self) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
