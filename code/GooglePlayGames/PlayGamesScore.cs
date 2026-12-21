// namespace: GooglePlayGames
// kind: class
// source: dump.cs lines 557360-557415

public class PlayGamesScore : IScore // TypeDefIndex: 11052
{
	// Fields
	private string mLbId; // 0x10
	private long mValue; // 0x18
	private ulong mRank; // 0x20
	private string mPlayerId; // 0x28
	private string mMetadata; // 0x30
	private DateTime mDate; // 0x38

	// Properties
	public string leaderboardID { get; set; }
	public long value { get; set; }
	public DateTime date { get; }
	public string formattedValue { get; }
	public string userID { get; }
	public int rank { get; }
	public string metaData { get; }

	// Methods

	// RVA: 0x1CECC60 Offset: 0x1CECC60 VA: 0x1CECC60
	internal void .ctor(DateTime date, string leaderboardId, ulong rank, string playerId, ulong value, string metadata) { }

	// RVA: 0x1CECD38 Offset: 0x1CECD38 VA: 0x1CECD38 Slot: 4
	public void ReportScore(Action<bool> callback) { }

	// RVA: 0x1CECDBC Offset: 0x1CECDBC VA: 0x1CECDBC Slot: 5
	public string get_leaderboardID() { }

	// RVA: 0x1CECDC4 Offset: 0x1CECDC4 VA: 0x1CECDC4 Slot: 6
	public void set_leaderboardID(string value) { }

	// RVA: 0x1CECDCC Offset: 0x1CECDCC VA: 0x1CECDCC Slot: 7
	public long get_value() { }

	// RVA: 0x1CECDD4 Offset: 0x1CECDD4 VA: 0x1CECDD4 Slot: 8
	public void set_value(long value) { }

	// RVA: 0x1CECDDC Offset: 0x1CECDDC VA: 0x1CECDDC Slot: 9
	public DateTime get_date() { }

	// RVA: 0x1CECDE4 Offset: 0x1CECDE4 VA: 0x1CECDE4 Slot: 10
	public string get_formattedValue() { }

	// RVA: 0x1CECDF0 Offset: 0x1CECDF0 VA: 0x1CECDF0 Slot: 11
	public string get_userID() { }

	// RVA: 0x1CECDF8 Offset: 0x1CECDF8 VA: 0x1CECDF8 Slot: 12
	public int get_rank() { }

	// RVA: 0x1CECE00 Offset: 0x1CECE00 VA: 0x1CECE00
	public string get_metaData() { }
}

// Namespace: GooglePlayGames
