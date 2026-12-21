// namespace: GooglePlayGames.BasicApi
// kind: class
// source: dump.cs lines 569137-569223

public class LeaderboardScoreData // TypeDefIndex: 11482
{
	// Fields
	private string mId; // 0x10
	private ResponseStatus mStatus; // 0x18
	private ulong mApproxCount; // 0x20
	private string mTitle; // 0x28
	private IScore mPlayerScore; // 0x30
	private ScorePageToken mPrevPage; // 0x38
	private ScorePageToken mNextPage; // 0x40
	private List<PlayGamesScore> mScores; // 0x48

	// Properties
	public bool Valid { get; }
	public ResponseStatus Status { get; set; }
	public ulong ApproximateCount { get; set; }
	public string Title { get; set; }
	public string Id { get; set; }
	public IScore PlayerScore { get; set; }
	public IScore[] Scores { get; }
	public ScorePageToken PrevPageToken { get; set; }
	public ScorePageToken NextPageToken { get; set; }

	// Methods

	// RVA: 0x12D6160 Offset: 0x12D6160 VA: 0x12D6160
	internal void .ctor(string leaderboardId) { }

	// RVA: 0x12D58D0 Offset: 0x12D58D0 VA: 0x12D58D0
	internal void .ctor(string leaderboardId, ResponseStatus status) { }

	// RVA: 0x12D61E4 Offset: 0x12D61E4 VA: 0x12D61E4
	public bool get_Valid() { }

	// RVA: 0x12D61F8 Offset: 0x12D61F8 VA: 0x12D61F8
	public ResponseStatus get_Status() { }

	// RVA: 0x12D6200 Offset: 0x12D6200 VA: 0x12D6200
	internal void set_Status(ResponseStatus value) { }

	// RVA: 0x12D6208 Offset: 0x12D6208 VA: 0x12D6208
	public ulong get_ApproximateCount() { }

	// RVA: 0x12D6210 Offset: 0x12D6210 VA: 0x12D6210
	internal void set_ApproximateCount(ulong value) { }

	// RVA: 0x12D6218 Offset: 0x12D6218 VA: 0x12D6218
	public string get_Title() { }

	// RVA: 0x12D6220 Offset: 0x12D6220 VA: 0x12D6220
	internal void set_Title(string value) { }

	// RVA: 0x12D6228 Offset: 0x12D6228 VA: 0x12D6228
	public string get_Id() { }

	// RVA: 0x12D6230 Offset: 0x12D6230 VA: 0x12D6230
	internal void set_Id(string value) { }

	// RVA: 0x12D6238 Offset: 0x12D6238 VA: 0x12D6238
	public IScore get_PlayerScore() { }

	// RVA: 0x12D6240 Offset: 0x12D6240 VA: 0x12D6240
	internal void set_PlayerScore(IScore value) { }

	// RVA: 0x12D6248 Offset: 0x12D6248 VA: 0x12D6248
	public IScore[] get_Scores() { }

	// RVA: 0x12D62A0 Offset: 0x12D62A0 VA: 0x12D62A0
	internal int AddScore(PlayGamesScore score) { }

	// RVA: 0x12D6318 Offset: 0x12D6318 VA: 0x12D6318
	public ScorePageToken get_PrevPageToken() { }

	// RVA: 0x12D6320 Offset: 0x12D6320 VA: 0x12D6320
	internal void set_PrevPageToken(ScorePageToken value) { }

	// RVA: 0x12D6328 Offset: 0x12D6328 VA: 0x12D6328
	public ScorePageToken get_NextPageToken() { }

	// RVA: 0x12D6330 Offset: 0x12D6330 VA: 0x12D6330
	internal void set_NextPageToken(ScorePageToken value) { }

	// RVA: 0x12D6338 Offset: 0x12D6338 VA: 0x12D6338 Slot: 3
	public override string ToString() { }
}

// Namespace: GooglePlayGames.BasicApi
