// namespace: GooglePlayGames.BasicApi.Multiplayer
// kind: class
// source: dump.cs lines 570390-570434

public class Invitation // TypeDefIndex: 11516
{
	// Fields
	private static readonly DateTime UnixEpoch; // 0x0
	private Invitation.InvType mInvitationType; // 0x10
	private string mInvitationId; // 0x18
	private Participant mInviter; // 0x20
	private int mVariant; // 0x28
	private long mCreationTime; // 0x30

	// Properties
	public Invitation.InvType InvitationType { get; }
	public string InvitationId { get; }
	public Participant Inviter { get; }
	public int Variant { get; }
	public DateTime CreationTime { get; }

	// Methods

	// RVA: 0x12D64BC Offset: 0x12D64BC VA: 0x12D64BC
	internal void .ctor(Invitation.InvType invType, string invId, Participant inviter, int variant, long creationTime) { }

	// RVA: 0x12D6514 Offset: 0x12D6514 VA: 0x12D6514
	public Invitation.InvType get_InvitationType() { }

	// RVA: 0x12D651C Offset: 0x12D651C VA: 0x12D651C
	public string get_InvitationId() { }

	// RVA: 0x12D6524 Offset: 0x12D6524 VA: 0x12D6524
	public Participant get_Inviter() { }

	// RVA: 0x12D652C Offset: 0x12D652C VA: 0x12D652C
	public int get_Variant() { }

	// RVA: 0x12D6534 Offset: 0x12D6534 VA: 0x12D6534
	public DateTime get_CreationTime() { }

	// RVA: 0x12D65C4 Offset: 0x12D65C4 VA: 0x12D65C4 Slot: 3
	public override string ToString() { }

	// RVA: 0x12D6740 Offset: 0x12D6740 VA: 0x12D6740
	private static void .cctor() { }
}

// Namespace: 
