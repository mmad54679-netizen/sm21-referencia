// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 566978-567004

internal static class ScoreSummary // TypeDefIndex: 11391
{
	// Methods

	// RVA: 0x288EB28 Offset: 0x288EB28 VA: 0x288EB28
	internal static extern ulong ScoreSummary_ApproximateNumberOfScores(HandleRef self) { }

	// RVA: 0x288EBA8 Offset: 0x288EBA8 VA: 0x288EBA8
	internal static extern Types.LeaderboardTimeSpan ScoreSummary_TimeSpan(HandleRef self) { }

	// RVA: 0x288EC28 Offset: 0x288EC28 VA: 0x288EC28
	internal static extern UIntPtr ScoreSummary_LeaderboardId(HandleRef self, [In] [Out] char[] out_arg, UIntPtr out_size) { }

	// RVA: 0x288ED7C Offset: 0x288ED7C VA: 0x288ED7C
	internal static extern Types.LeaderboardCollection ScoreSummary_Collection(HandleRef self) { }

	// RVA: 0x288EDFC Offset: 0x288EDFC VA: 0x288EDFC
	internal static extern bool ScoreSummary_Valid(HandleRef self) { }

	// RVA: 0x288EE84 Offset: 0x288EE84 VA: 0x288EE84
	internal static extern IntPtr ScoreSummary_CurrentPlayerScore(HandleRef self) { }

	// RVA: 0x288EF04 Offset: 0x288EF04 VA: 0x288EF04
	internal static extern void ScoreSummary_Dispose(HandleRef self) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
