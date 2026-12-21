// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 565634-565717

internal static class LeaderboardManager // TypeDefIndex: 11340
{
	// Methods

	// RVA: 0x2880578 Offset: 0x2880578 VA: 0x2880578
	internal static extern void LeaderboardManager_FetchAll(HandleRef self, Types.DataSource data_source, LeaderboardManager.FetchAllCallback callback, IntPtr callback_arg) { }

	// RVA: 0x2880628 Offset: 0x2880628 VA: 0x2880628
	internal static extern void LeaderboardManager_FetchScoreSummary(HandleRef self, Types.DataSource data_source, string leaderboard_id, Types.LeaderboardTimeSpan time_span, Types.LeaderboardCollection collection, LeaderboardManager.FetchScoreSummaryCallback callback, IntPtr callback_arg) { }

	// RVA: 0x288070C Offset: 0x288070C VA: 0x288070C
	internal static extern IntPtr LeaderboardManager_ScorePageToken(HandleRef self, string leaderboard_id, Types.LeaderboardStart start, Types.LeaderboardTimeSpan time_span, Types.LeaderboardCollection collection) { }

	// RVA: 0x28807D8 Offset: 0x28807D8 VA: 0x28807D8
	internal static extern void LeaderboardManager_ShowAllUI(HandleRef self, LeaderboardManager.ShowAllUICallback callback, IntPtr callback_arg) { }

	// RVA: 0x2880878 Offset: 0x2880878 VA: 0x2880878
	internal static extern void LeaderboardManager_FetchScorePage(HandleRef self, Types.DataSource data_source, IntPtr token, uint max_results, LeaderboardManager.FetchScorePageCallback callback, IntPtr callback_arg) { }

	// RVA: 0x2880940 Offset: 0x2880940 VA: 0x2880940
	internal static extern void LeaderboardManager_FetchAllScoreSummaries(HandleRef self, Types.DataSource data_source, string leaderboard_id, LeaderboardManager.FetchAllScoreSummariesCallback callback, IntPtr callback_arg) { }

	// RVA: 0x2880A0C Offset: 0x2880A0C VA: 0x2880A0C
	internal static extern void LeaderboardManager_ShowUI(HandleRef self, string leaderboard_id, Types.LeaderboardTimeSpan time_span, LeaderboardManager.ShowUICallback callback, IntPtr callback_arg) { }

	// RVA: 0x2880AD8 Offset: 0x2880AD8 VA: 0x2880AD8
	internal static extern void LeaderboardManager_Fetch(HandleRef self, Types.DataSource data_source, string leaderboard_id, LeaderboardManager.FetchCallback callback, IntPtr callback_arg) { }

	// RVA: 0x2880BA4 Offset: 0x2880BA4 VA: 0x2880BA4
	internal static extern void LeaderboardManager_SubmitScore(HandleRef self, string leaderboard_id, ulong score, string metadata) { }

	// RVA: 0x2880C74 Offset: 0x2880C74 VA: 0x2880C74
	internal static extern void LeaderboardManager_FetchResponse_Dispose(HandleRef self) { }

	// RVA: 0x2880CF4 Offset: 0x2880CF4 VA: 0x2880CF4
	internal static extern CommonErrorStatus.ResponseStatus LeaderboardManager_FetchResponse_GetStatus(HandleRef self) { }

	// RVA: 0x2880D74 Offset: 0x2880D74 VA: 0x2880D74
	internal static extern IntPtr LeaderboardManager_FetchResponse_GetData(HandleRef self) { }

	// RVA: 0x2880DF4 Offset: 0x2880DF4 VA: 0x2880DF4
	internal static extern void LeaderboardManager_FetchAllResponse_Dispose(HandleRef self) { }

	// RVA: 0x2880E74 Offset: 0x2880E74 VA: 0x2880E74
	internal static extern CommonErrorStatus.ResponseStatus LeaderboardManager_FetchAllResponse_GetStatus(HandleRef self) { }

	// RVA: 0x2880EF4 Offset: 0x2880EF4 VA: 0x2880EF4
	internal static extern UIntPtr LeaderboardManager_FetchAllResponse_GetData_Length(HandleRef self) { }

	// RVA: 0x2880F74 Offset: 0x2880F74 VA: 0x2880F74
	internal static extern IntPtr LeaderboardManager_FetchAllResponse_GetData_GetElement(HandleRef self, UIntPtr index) { }

	// RVA: 0x2881004 Offset: 0x2881004 VA: 0x2881004
	internal static extern void LeaderboardManager_FetchScorePageResponse_Dispose(HandleRef self) { }

	// RVA: 0x2881084 Offset: 0x2881084 VA: 0x2881084
	internal static extern CommonErrorStatus.ResponseStatus LeaderboardManager_FetchScorePageResponse_GetStatus(HandleRef self) { }

	// RVA: 0x2881104 Offset: 0x2881104 VA: 0x2881104
	internal static extern IntPtr LeaderboardManager_FetchScorePageResponse_GetData(HandleRef self) { }

	// RVA: 0x2881184 Offset: 0x2881184 VA: 0x2881184
	internal static extern void LeaderboardManager_FetchScoreSummaryResponse_Dispose(HandleRef self) { }

	// RVA: 0x2881204 Offset: 0x2881204 VA: 0x2881204
	internal static extern CommonErrorStatus.ResponseStatus LeaderboardManager_FetchScoreSummaryResponse_GetStatus(HandleRef self) { }

	// RVA: 0x2881284 Offset: 0x2881284 VA: 0x2881284
	internal static extern IntPtr LeaderboardManager_FetchScoreSummaryResponse_GetData(HandleRef self) { }

	// RVA: 0x2881304 Offset: 0x2881304 VA: 0x2881304
	internal static extern void LeaderboardManager_FetchAllScoreSummariesResponse_Dispose(HandleRef self) { }

	// RVA: 0x2881384 Offset: 0x2881384 VA: 0x2881384
	internal static extern CommonErrorStatus.ResponseStatus LeaderboardManager_FetchAllScoreSummariesResponse_GetStatus(HandleRef self) { }

	// RVA: 0x2881404 Offset: 0x2881404 VA: 0x2881404
	internal static extern UIntPtr LeaderboardManager_FetchAllScoreSummariesResponse_GetData_Length(HandleRef self) { }

	// RVA: 0x2881484 Offset: 0x2881484 VA: 0x2881484
	internal static extern IntPtr LeaderboardManager_FetchAllScoreSummariesResponse_GetData_GetElement(HandleRef self, UIntPtr index) { }
}

// Namespace: 
