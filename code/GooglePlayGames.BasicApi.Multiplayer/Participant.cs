// namespace: GooglePlayGames.BasicApi.Multiplayer
// kind: class
// source: dump.cs lines 570496-570549

public class Participant : IComparable<Participant> // TypeDefIndex: 11520
{
	// Fields
	private string mDisplayName; // 0x10
	private readonly string mParticipantId; // 0x18
	private Participant.ParticipantStatus mStatus; // 0x20
	private Player mPlayer; // 0x28
	private bool mIsConnectedToRoom; // 0x30

	// Properties
	public string DisplayName { get; }
	public string ParticipantId { get; }
	public Participant.ParticipantStatus Status { get; }
	public Player Player { get; }
	public bool IsConnectedToRoom { get; }
	public bool IsAutomatch { get; }

	// Methods

	// RVA: 0x12D7164 Offset: 0x12D7164 VA: 0x12D7164
	public string get_DisplayName() { }

	// RVA: 0x12D716C Offset: 0x12D716C VA: 0x12D716C
	public string get_ParticipantId() { }

	// RVA: 0x12D7174 Offset: 0x12D7174 VA: 0x12D7174
	public Participant.ParticipantStatus get_Status() { }

	// RVA: 0x12D717C Offset: 0x12D717C VA: 0x12D717C
	public Player get_Player() { }

	// RVA: 0x12D7184 Offset: 0x12D7184 VA: 0x12D7184
	public bool get_IsConnectedToRoom() { }

	// RVA: 0x12D718C Offset: 0x12D718C VA: 0x12D718C
	public bool get_IsAutomatch() { }

	// RVA: 0x12D719C Offset: 0x12D719C VA: 0x12D719C
	internal void .ctor(string displayName, string participantId, Participant.ParticipantStatus status, Player player, bool connectedToRoom) { }

	// RVA: 0x12D7254 Offset: 0x12D7254 VA: 0x12D7254 Slot: 3
	public override string ToString() { }

	// RVA: 0x12D7450 Offset: 0x12D7450 VA: 0x12D7450 Slot: 4
	public int CompareTo(Participant other) { }

	// RVA: 0x12D7474 Offset: 0x12D7474 VA: 0x12D7474 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x12D7598 Offset: 0x12D7598 VA: 0x12D7598 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: 
