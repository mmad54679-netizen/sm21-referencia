// namespace: GooglePlayGames.BasicApi
// kind: class
// source: dump.cs lines 569562-569594

public class ScorePageToken // TypeDefIndex: 11487
{
	// Fields
	private string mId; // 0x10
	private object mInternalObject; // 0x18
	private LeaderboardCollection mCollection; // 0x20
	private LeaderboardTimeSpan mTimespan; // 0x24

	// Properties
	public LeaderboardCollection Collection { get; }
	public LeaderboardTimeSpan TimeSpan { get; }
	public string LeaderboardId { get; }
	internal object InternalObject { get; }

	// Methods

	// RVA: 0x28770B0 Offset: 0x28770B0 VA: 0x28770B0
	internal void .ctor(object internalObject, string id, LeaderboardCollection collection, LeaderboardTimeSpan timespan) { }

	// RVA: 0x28770FC Offset: 0x28770FC VA: 0x28770FC
	public LeaderboardCollection get_Collection() { }

	// RVA: 0x2877104 Offset: 0x2877104 VA: 0x2877104
	public LeaderboardTimeSpan get_TimeSpan() { }

	// RVA: 0x287710C Offset: 0x287710C VA: 0x287710C
	public string get_LeaderboardId() { }

	// RVA: 0x2877114 Offset: 0x2877114 VA: 0x2877114
	internal object get_InternalObject() { }
}

// Namespace: GooglePlayGames.BasicApi.Video
