// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 562070-562124

internal class LeaderboardManager // TypeDefIndex: 11220
{
	// Fields
	private readonly GameServices mServices; // 0x10

	// Properties
	internal int LeaderboardMaxResults { get; }

	// Methods

	// RVA: 0x1DD507C Offset: 0x1DD507C VA: 0x1DD507C
	internal void .ctor(GameServices services) { }

	// RVA: 0x1DD6B1C Offset: 0x1DD6B1C VA: 0x1DD6B1C
	internal int get_LeaderboardMaxResults() { }

	// RVA: 0x1DD6B24 Offset: 0x1DD6B24 VA: 0x1DD6B24
	internal void SubmitScore(string leaderboardId, long score, string metadata) { }

	// RVA: 0x1DD6D7C Offset: 0x1DD6D7C VA: 0x1DD6D7C
	internal void ShowAllUI(Action<CommonErrorStatus.UIStatus> callback) { }

	// RVA: 0x1DD6E5C Offset: 0x1DD6E5C VA: 0x1DD6E5C
	internal void ShowUI(string leaderboardId, LeaderboardTimeSpan span, Action<CommonErrorStatus.UIStatus> callback) { }

	// RVA: 0x1DD6F54 Offset: 0x1DD6F54 VA: 0x1DD6F54
	public void LoadLeaderboardData(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, string playerId, Action<LeaderboardScoreData> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63630 Offset: 0xE63630 VA: 0xE63630
	// RVA: 0x1DD6990 Offset: 0x1DD6990 VA: 0x1DD6990
	private static void InternalFetchCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1DD71F4 Offset: 0x1DD71F4 VA: 0x1DD71F4
	internal void HandleFetch(ScorePageToken token, FetchResponse response, string selfPlayerId, int maxResults, Action<LeaderboardScoreData> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63694 Offset: 0xE63694 VA: 0xE63694
	// RVA: 0x1DD6A14 Offset: 0x1DD6A14 VA: 0x1DD6A14
	private static void InternalFetchSummaryCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1DD759C Offset: 0x1DD759C VA: 0x1DD759C
	internal void HandleFetchScoreSummary(LeaderboardScoreData data, FetchScoreSummaryResponse response, string selfPlayerId, int maxResults, ScorePageToken token, Action<LeaderboardScoreData> callback) { }

	// RVA: 0x1DD7890 Offset: 0x1DD7890 VA: 0x1DD7890
	public void LoadScorePage(LeaderboardScoreData data, int maxResults, ScorePageToken token, Action<LeaderboardScoreData> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE636F8 Offset: 0xE636F8 VA: 0xE636F8
	// RVA: 0x1DD6A98 Offset: 0x1DD6A98 VA: 0x1DD6A98
	private static void InternalFetchScorePage(IntPtr response, IntPtr data) { }

	// RVA: 0x1DD7AB8 Offset: 0x1DD7AB8 VA: 0x1DD7AB8
	internal void HandleFetchScorePage(LeaderboardScoreData data, ScorePageToken token, FetchScorePageResponse rsp, Action<LeaderboardScoreData> callback) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D1C8 Offset: 0xE3D1C8 VA: 0xE3D1C8
