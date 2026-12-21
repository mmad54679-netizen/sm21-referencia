// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 565934-565975

internal static class MultiplayerParticipant // TypeDefIndex: 11352
{
	// Methods

	// RVA: 0x2883AC8 Offset: 0x2883AC8 VA: 0x2883AC8
	internal static extern Types.ParticipantStatus MultiplayerParticipant_Status(HandleRef self) { }

	// RVA: 0x2883B48 Offset: 0x2883B48 VA: 0x2883B48
	internal static extern uint MultiplayerParticipant_MatchRank(HandleRef self) { }

	// RVA: 0x2883BC8 Offset: 0x2883BC8 VA: 0x2883BC8
	internal static extern bool MultiplayerParticipant_IsConnectedToRoom(HandleRef self) { }

	// RVA: 0x2883C50 Offset: 0x2883C50 VA: 0x2883C50
	internal static extern UIntPtr MultiplayerParticipant_DisplayName(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2883CF0 Offset: 0x2883CF0 VA: 0x2883CF0
	internal static extern bool MultiplayerParticipant_HasPlayer(HandleRef self) { }

	// RVA: 0x2883D78 Offset: 0x2883D78 VA: 0x2883D78
	internal static extern UIntPtr MultiplayerParticipant_AvatarUrl(HandleRef self, Types.ImageResolution resolution, [In] [Out] char[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2883EE4 Offset: 0x2883EE4 VA: 0x2883EE4
	internal static extern Types.MatchResult MultiplayerParticipant_MatchResult(HandleRef self) { }

	// RVA: 0x2883F64 Offset: 0x2883F64 VA: 0x2883F64
	internal static extern IntPtr MultiplayerParticipant_Player(HandleRef self) { }

	// RVA: 0x2883FE4 Offset: 0x2883FE4 VA: 0x2883FE4
	internal static extern void MultiplayerParticipant_Dispose(HandleRef self) { }

	// RVA: 0x2884064 Offset: 0x2884064 VA: 0x2884064
	internal static extern bool MultiplayerParticipant_Valid(HandleRef self) { }

	// RVA: 0x28840EC Offset: 0x28840EC VA: 0x28840EC
	internal static extern bool MultiplayerParticipant_HasMatchResult(HandleRef self) { }

	// RVA: 0x2884174 Offset: 0x2884174 VA: 0x2884174
	internal static extern UIntPtr MultiplayerParticipant_Id(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
