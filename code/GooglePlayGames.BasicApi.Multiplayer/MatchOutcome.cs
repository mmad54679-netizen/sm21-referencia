// namespace: GooglePlayGames.BasicApi.Multiplayer
// kind: class
// source: dump.cs lines 570445-570483

public class MatchOutcome // TypeDefIndex: 11518
{
	// Fields
	public const uint PlacementUnset = 0;
	private List<string> mParticipantIds; // 0x10
	private Dictionary<string, uint> mPlacements; // 0x18
	private Dictionary<string, MatchOutcome.ParticipantResult> mResults; // 0x20

	// Properties
	public List<string> ParticipantIds { get; }

	// Methods

	// RVA: 0x12D6CB4 Offset: 0x12D6CB4 VA: 0x12D6CB4
	public void .ctor() { }

	// RVA: 0x12D6D74 Offset: 0x12D6D74 VA: 0x12D6D74
	public void SetParticipantResult(string participantId, MatchOutcome.ParticipantResult result, uint placement) { }

	// RVA: 0x12D6E4C Offset: 0x12D6E4C VA: 0x12D6E4C
	public void SetParticipantResult(string participantId, MatchOutcome.ParticipantResult result) { }

	// RVA: 0x12D6E54 Offset: 0x12D6E54 VA: 0x12D6E54
	public void SetParticipantResult(string participantId, uint placement) { }

	// RVA: 0x12D6E60 Offset: 0x12D6E60 VA: 0x12D6E60
	public List<string> get_ParticipantIds() { }

	// RVA: 0x12D6E68 Offset: 0x12D6E68 VA: 0x12D6E68
	public MatchOutcome.ParticipantResult GetResultFor(string participantId) { }

	// RVA: 0x12D6F04 Offset: 0x12D6F04 VA: 0x12D6F04
	public uint GetPlacementFor(string participantId) { }

	// RVA: 0x12D6FA0 Offset: 0x12D6FA0 VA: 0x12D6FA0 Slot: 3
	public override string ToString() { }
}

// Namespace: 
