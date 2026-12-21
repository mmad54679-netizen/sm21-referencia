// namespace: GooglePlayGames
// kind: class
// source: dump.cs lines 556676-556777

public class PlayGamesLeaderboard : ILeaderboard // TypeDefIndex: 11036
{
	// Fields
	private string mId; // 0x10
	private UserScope mUserScope; // 0x18
	private Range mRange; // 0x1C
	private TimeScope mTimeScope; // 0x24
	private string[] mFilteredUserIds; // 0x28
	private bool mLoading; // 0x30
	private IScore mLocalUserScore; // 0x38
	private uint mMaxRange; // 0x40
	private List<PlayGamesScore> mScoreList; // 0x48
	private string mTitle; // 0x50

	// Properties
	public bool loading { get; set; }
	public string id { get; set; }
	public UserScope userScope { get; set; }
	public Range range { get; set; }
	public TimeScope timeScope { get; set; }
	public IScore localUserScore { get; }
	public uint maxRange { get; }
	public IScore[] scores { get; }
	public string title { get; }
	public int ScoreCount { get; }

	// Methods

	// RVA: 0x1CE6AD4 Offset: 0x1CE6AD4 VA: 0x1CE6AD4
	public void .ctor(string id) { }

	// RVA: 0x1CE6B58 Offset: 0x1CE6B58 VA: 0x1CE6B58 Slot: 9
	public void SetUserFilter(string[] userIDs) { }

	// RVA: 0x1CE6B60 Offset: 0x1CE6B60 VA: 0x1CE6B60 Slot: 10
	public void LoadScores(Action<bool> callback) { }

	// RVA: 0x1CE7228 Offset: 0x1CE7228 VA: 0x1CE7228 Slot: 4
	public bool get_loading() { }

	// RVA: 0x1CE7230 Offset: 0x1CE7230 VA: 0x1CE7230
	internal void set_loading(bool value) { }

	// RVA: 0x1CE723C Offset: 0x1CE723C VA: 0x1CE723C Slot: 5
	public string get_id() { }

	// RVA: 0x1CE7244 Offset: 0x1CE7244 VA: 0x1CE7244 Slot: 11
	public void set_id(string value) { }

	// RVA: 0x1CE724C Offset: 0x1CE724C VA: 0x1CE724C Slot: 6
	public UserScope get_userScope() { }

	// RVA: 0x1CE7254 Offset: 0x1CE7254 VA: 0x1CE7254 Slot: 12
	public void set_userScope(UserScope value) { }

	// RVA: 0x1CE725C Offset: 0x1CE725C VA: 0x1CE725C Slot: 7
	public Range get_range() { }

	// RVA: 0x1CE7264 Offset: 0x1CE7264 VA: 0x1CE7264 Slot: 13
	public void set_range(Range value) { }

	// RVA: 0x1CE726C Offset: 0x1CE726C VA: 0x1CE726C Slot: 8
	public TimeScope get_timeScope() { }

	// RVA: 0x1CE7274 Offset: 0x1CE7274 VA: 0x1CE7274 Slot: 14
	public void set_timeScope(TimeScope value) { }

	// RVA: 0x1CE727C Offset: 0x1CE727C VA: 0x1CE727C Slot: 15
	public IScore get_localUserScore() { }

	// RVA: 0x1CE7284 Offset: 0x1CE7284 VA: 0x1CE7284 Slot: 16
	public uint get_maxRange() { }

	// RVA: 0x1CE728C Offset: 0x1CE728C VA: 0x1CE728C Slot: 17
	public IScore[] get_scores() { }

	// RVA: 0x1CE7314 Offset: 0x1CE7314 VA: 0x1CE7314 Slot: 18
	public string get_title() { }

	// RVA: 0x1CE731C Offset: 0x1CE731C VA: 0x1CE731C
	internal bool SetFromData(LeaderboardScoreData data) { }

	// RVA: 0x1CE74FC Offset: 0x1CE74FC VA: 0x1CE74FC
	internal void SetMaxRange(ulong val) { }

	// RVA: 0x1CE765C Offset: 0x1CE765C VA: 0x1CE765C
	internal void SetTitle(string value) { }

	// RVA: 0x1CE7664 Offset: 0x1CE7664 VA: 0x1CE7664
	internal void SetLocalUserScore(PlayGamesScore score) { }

	// RVA: 0x1CE7504 Offset: 0x1CE7504 VA: 0x1CE7504
	internal int AddScore(PlayGamesScore score) { }

	// RVA: 0x1CE766C Offset: 0x1CE766C VA: 0x1CE766C
	public int get_ScoreCount() { }

	// RVA: 0x1CE75EC Offset: 0x1CE75EC VA: 0x1CE75EC
	internal bool HasAllScores() { }
}

// Namespace: GooglePlayGames
