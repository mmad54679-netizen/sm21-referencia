// namespace: GooglePlayGames.BasicApi.Multiplayer
// kind: class
// source: dump.cs lines 570601-570696

public class TurnBasedMatch // TypeDefIndex: 11524
{
	// Fields
	private static readonly DateTime UnixEpoch; // 0x0
	private string mMatchId; // 0x10
	private byte[] mData; // 0x18
	private bool mCanRematch; // 0x20
	private uint mAvailableAutomatchSlots; // 0x24
	private string mSelfParticipantId; // 0x28
	private List<Participant> mParticipants; // 0x30
	private string mPendingParticipantId; // 0x38
	private TurnBasedMatch.MatchTurnStatus mTurnStatus; // 0x40
	private TurnBasedMatch.MatchStatus mMatchStatus; // 0x44
	private uint mVariant; // 0x48
	private uint mVersion; // 0x4C
	private long mCreationTime; // 0x50
	private long mLastUpdateTime; // 0x58

	// Properties
	public DateTime CreationTime { get; }
	public DateTime LastUpdateTime { get; }
	public string MatchId { get; }
	public byte[] Data { get; }
	public bool CanRematch { get; }
	public string SelfParticipantId { get; }
	public Participant Self { get; }
	public List<Participant> Participants { get; }
	public string PendingParticipantId { get; }
	public Participant PendingParticipant { get; }
	public TurnBasedMatch.MatchTurnStatus TurnStatus { get; }
	public TurnBasedMatch.MatchStatus Status { get; }
	public uint Variant { get; }
	public uint Version { get; }
	public uint AvailableAutomatchSlots { get; }

	// Methods

	// RVA: 0x12D75B8 Offset: 0x12D75B8 VA: 0x12D75B8
	internal void .ctor(string matchId, byte[] data, bool canRematch, string selfParticipantId, List<Participant> participants, uint availableAutomatchSlots, string pendingParticipantId, TurnBasedMatch.MatchTurnStatus turnStatus, TurnBasedMatch.MatchStatus matchStatus, uint variant, uint version, ulong creationTime, ulong lastUpdateTime) { }

	// RVA: 0x12D7694 Offset: 0x12D7694 VA: 0x12D7694
	public DateTime get_CreationTime() { }

	// RVA: 0x12D7724 Offset: 0x12D7724 VA: 0x12D7724
	public DateTime get_LastUpdateTime() { }

	// RVA: 0x12D77B4 Offset: 0x12D77B4 VA: 0x12D77B4
	public string get_MatchId() { }

	// RVA: 0x12D77BC Offset: 0x12D77BC VA: 0x12D77BC
	public byte[] get_Data() { }

	// RVA: 0x12D77C4 Offset: 0x12D77C4 VA: 0x12D77C4
	public bool get_CanRematch() { }

	// RVA: 0x12D77CC Offset: 0x12D77CC VA: 0x12D77CC
	public string get_SelfParticipantId() { }

	// RVA: 0x12D77D4 Offset: 0x12D77D4 VA: 0x12D77D4
	public Participant get_Self() { }

	// RVA: 0x12D77DC Offset: 0x12D77DC VA: 0x12D77DC
	public Participant GetParticipant(string participantId) { }

	// RVA: 0x12D7960 Offset: 0x12D7960 VA: 0x12D7960
	public List<Participant> get_Participants() { }

	// RVA: 0x12D7968 Offset: 0x12D7968 VA: 0x12D7968
	public string get_PendingParticipantId() { }

	// RVA: 0x12D7970 Offset: 0x12D7970 VA: 0x12D7970
	public Participant get_PendingParticipant() { }

	// RVA: 0x12D7984 Offset: 0x12D7984 VA: 0x12D7984
	public TurnBasedMatch.MatchTurnStatus get_TurnStatus() { }

	// RVA: 0x12D798C Offset: 0x12D798C VA: 0x12D798C
	public TurnBasedMatch.MatchStatus get_Status() { }

	// RVA: 0x12D7994 Offset: 0x12D7994 VA: 0x12D7994
	public uint get_Variant() { }

	// RVA: 0x12D799C Offset: 0x12D799C VA: 0x12D799C
	public uint get_Version() { }

	// RVA: 0x12D79A4 Offset: 0x12D79A4 VA: 0x12D79A4
	public uint get_AvailableAutomatchSlots() { }

	// RVA: 0x12D79AC Offset: 0x12D79AC VA: 0x12D79AC Slot: 3
	public override string ToString() { }

	// RVA: 0x12D7E08 Offset: 0x12D7E08 VA: 0x12D7E08
	private static void .cctor() { }
}

// Namespace: 
