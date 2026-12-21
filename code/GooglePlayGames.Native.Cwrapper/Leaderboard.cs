// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 565610-565633

internal static class Leaderboard // TypeDefIndex: 11339
{
	// Methods

	// RVA: 0x2880210 Offset: 0x2880210 VA: 0x2880210
	internal static extern UIntPtr Leaderboard_Name(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x28802B0 Offset: 0x28802B0 VA: 0x28802B0
	internal static extern UIntPtr Leaderboard_Id(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x2880350 Offset: 0x2880350 VA: 0x2880350
	internal static extern UIntPtr Leaderboard_IconUrl(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x28803F0 Offset: 0x28803F0 VA: 0x28803F0
	internal static extern void Leaderboard_Dispose(HandleRef self) { }

	// RVA: 0x2880470 Offset: 0x2880470 VA: 0x2880470
	internal static extern bool Leaderboard_Valid(HandleRef self) { }

	// RVA: 0x28804F8 Offset: 0x28804F8 VA: 0x28804F8
	internal static extern Types.LeaderboardOrder Leaderboard_Order(HandleRef self) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
