// namespace: (global)
// kind: class
// source: dump.cs lines 474304-474399

public class ClubSquadStatusProfile // TypeDefIndex: 9236
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE40060 Offset: 0xE40060 VA: 0xE40060
	private Dictionary<int, ePlayerSquadStatus> <PlayerSquadStatus>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE40070 Offset: 0xE40070 VA: 0xE40070
	private ClubSquadStatusTypeProfile <KeyPlayerProfile>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE40080 Offset: 0xE40080 VA: 0xE40080
	private ClubSquadStatusTypeProfile <FirstTeamPlayerProfile>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE40090 Offset: 0xE40090 VA: 0xE40090
	private ClubSquadStatusTypeProfile <RotationPlayerProfile>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE400A0 Offset: 0xE400A0 VA: 0xE400A0
	private int <SquadCount>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE400B0 Offset: 0xE400B0 VA: 0xE400B0
	private int <GoalKeeperCount>k__BackingField; // 0x34
	[CompilerGeneratedAttribute] // RVA: 0xE400C0 Offset: 0xE400C0 VA: 0xE400C0
	private byte <LastAddedPlayerRating>k__BackingField; // 0x38

	// Properties
	public Dictionary<int, ePlayerSquadStatus> PlayerSquadStatus { get; set; }
	public ClubSquadStatusTypeProfile KeyPlayerProfile { get; set; }
	public ClubSquadStatusTypeProfile FirstTeamPlayerProfile { get; set; }
	public ClubSquadStatusTypeProfile RotationPlayerProfile { get; set; }
	public int SquadCount { get; set; }
	public int GoalKeeperCount { get; set; }
	public byte LastAddedPlayerRating { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE50250 Offset: 0xE50250 VA: 0xE50250
	// RVA: 0x183A210 Offset: 0x183A210 VA: 0x183A210
	public Dictionary<int, ePlayerSquadStatus> get_PlayerSquadStatus() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50260 Offset: 0xE50260 VA: 0xE50260
	// RVA: 0x183A218 Offset: 0x183A218 VA: 0x183A218
	private void set_PlayerSquadStatus(Dictionary<int, ePlayerSquadStatus> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50270 Offset: 0xE50270 VA: 0xE50270
	// RVA: 0x183A220 Offset: 0x183A220 VA: 0x183A220
	public ClubSquadStatusTypeProfile get_KeyPlayerProfile() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50280 Offset: 0xE50280 VA: 0xE50280
	// RVA: 0x183A228 Offset: 0x183A228 VA: 0x183A228
	private void set_KeyPlayerProfile(ClubSquadStatusTypeProfile value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50290 Offset: 0xE50290 VA: 0xE50290
	// RVA: 0x183A230 Offset: 0x183A230 VA: 0x183A230
	public ClubSquadStatusTypeProfile get_FirstTeamPlayerProfile() { }

	[CompilerGeneratedAttribute] // RVA: 0xE502A0 Offset: 0xE502A0 VA: 0xE502A0
	// RVA: 0x183A238 Offset: 0x183A238 VA: 0x183A238
	private void set_FirstTeamPlayerProfile(ClubSquadStatusTypeProfile value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE502B0 Offset: 0xE502B0 VA: 0xE502B0
	// RVA: 0x183A240 Offset: 0x183A240 VA: 0x183A240
	public ClubSquadStatusTypeProfile get_RotationPlayerProfile() { }

	[CompilerGeneratedAttribute] // RVA: 0xE502C0 Offset: 0xE502C0 VA: 0xE502C0
	// RVA: 0x183A248 Offset: 0x183A248 VA: 0x183A248
	private void set_RotationPlayerProfile(ClubSquadStatusTypeProfile value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE502D0 Offset: 0xE502D0 VA: 0xE502D0
	// RVA: 0x183A250 Offset: 0x183A250 VA: 0x183A250
	public int get_SquadCount() { }

	[CompilerGeneratedAttribute] // RVA: 0xE502E0 Offset: 0xE502E0 VA: 0xE502E0
	// RVA: 0x183A258 Offset: 0x183A258 VA: 0x183A258
	private void set_SquadCount(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE502F0 Offset: 0xE502F0 VA: 0xE502F0
	// RVA: 0x183A260 Offset: 0x183A260 VA: 0x183A260
	public int get_GoalKeeperCount() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50300 Offset: 0xE50300 VA: 0xE50300
	// RVA: 0x183A268 Offset: 0x183A268 VA: 0x183A268
	private void set_GoalKeeperCount(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50310 Offset: 0xE50310 VA: 0xE50310
	// RVA: 0x183A270 Offset: 0x183A270 VA: 0x183A270
	public byte get_LastAddedPlayerRating() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50320 Offset: 0xE50320 VA: 0xE50320
	// RVA: 0x183A278 Offset: 0x183A278 VA: 0x183A278
	private void set_LastAddedPlayerRating(byte value) { }

	// RVA: 0x183A0D0 Offset: 0x183A0D0 VA: 0x183A0D0
	public void AddPlayer(int playerID, ePlayerSquadStatus squadStatus) { }

	// RVA: 0x1839FD0 Offset: 0x1839FD0 VA: 0x1839FD0
	public ClubSquadStatusTypeProfile GetTypeProfile(ePlayerSquadStatus squadStatus) { }

	// RVA: 0x1839AD0 Offset: 0x1839AD0 VA: 0x1839AD0
	public void .ctor() { }
}

// Namespace: 
