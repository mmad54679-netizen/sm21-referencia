// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 566912-566977

internal static class ScorePage // TypeDefIndex: 11390
{
	// Methods

	// RVA: 0x288E0B4 Offset: 0x288E0B4 VA: 0x288E0B4
	internal static extern void ScorePage_Dispose(HandleRef self) { }

	// RVA: 0x288E134 Offset: 0x288E134 VA: 0x288E134
	internal static extern Types.LeaderboardTimeSpan ScorePage_TimeSpan(HandleRef self) { }

	// RVA: 0x288E1B4 Offset: 0x288E1B4 VA: 0x288E1B4
	internal static extern UIntPtr ScorePage_LeaderboardId(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x288E254 Offset: 0x288E254 VA: 0x288E254
	internal static extern Types.LeaderboardCollection ScorePage_Collection(HandleRef self) { }

	// RVA: 0x288E2D4 Offset: 0x288E2D4 VA: 0x288E2D4
	internal static extern Types.LeaderboardStart ScorePage_Start(HandleRef self) { }

	// RVA: 0x288E354 Offset: 0x288E354 VA: 0x288E354
	internal static extern bool ScorePage_Valid(HandleRef self) { }

	// RVA: 0x288E3DC Offset: 0x288E3DC VA: 0x288E3DC
	internal static extern bool ScorePage_HasPreviousScorePage(HandleRef self) { }

	// RVA: 0x288E464 Offset: 0x288E464 VA: 0x288E464
	internal static extern bool ScorePage_HasNextScorePage(HandleRef self) { }

	// RVA: 0x288E4EC Offset: 0x288E4EC VA: 0x288E4EC
	internal static extern IntPtr ScorePage_PreviousScorePageToken(HandleRef self) { }

	// RVA: 0x288E56C Offset: 0x288E56C VA: 0x288E56C
	internal static extern IntPtr ScorePage_NextScorePageToken(HandleRef self) { }

	// RVA: 0x288E5EC Offset: 0x288E5EC VA: 0x288E5EC
	internal static extern UIntPtr ScorePage_Entries_Length(HandleRef self) { }

	// RVA: 0x288E66C Offset: 0x288E66C VA: 0x288E66C
	internal static extern IntPtr ScorePage_Entries_GetElement(HandleRef self, UIntPtr index) { }

	// RVA: 0x288E6FC Offset: 0x288E6FC VA: 0x288E6FC
	internal static extern void ScorePage_Entry_Dispose(HandleRef self) { }

	// RVA: 0x288E77C Offset: 0x288E77C VA: 0x288E77C
	internal static extern UIntPtr ScorePage_Entry_PlayerId(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x288E818 Offset: 0x288E818 VA: 0x288E818
	internal static extern ulong ScorePage_Entry_LastModified(HandleRef self) { }

	// RVA: 0x288E898 Offset: 0x288E898 VA: 0x288E898
	internal static extern IntPtr ScorePage_Entry_Score(HandleRef self) { }

	// RVA: 0x288E918 Offset: 0x288E918 VA: 0x288E918
	internal static extern bool ScorePage_Entry_Valid(HandleRef self) { }

	// RVA: 0x288E9A0 Offset: 0x288E9A0 VA: 0x288E9A0
	internal static extern ulong ScorePage_Entry_LastModifiedTime(HandleRef self) { }

	// RVA: 0x288EA20 Offset: 0x288EA20 VA: 0x288EA20
	internal static extern bool ScorePage_ScorePageToken_Valid(HandleRef self) { }

	// RVA: 0x288EAA8 Offset: 0x288EAA8 VA: 0x288EAA8
	internal static extern void ScorePage_ScorePageToken_Dispose(HandleRef self) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
