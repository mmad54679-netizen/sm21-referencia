// namespace: (global)
// kind: class
// source: dump.cs lines 474200-474303

public class ClubSquadStatusManager // TypeDefIndex: 9235
{
	// Fields
	public const int MaxAgeForYouthPlayerStatus = 22;
	[TupleElementNamesAttribute] // RVA: 0xE3FE20 Offset: 0xE3FE20 VA: 0xE3FE20
	private ValueTuple<int, int> NumKeyPlayers; // 0x10
	[TupleElementNamesAttribute] // RVA: 0xE3FEA8 Offset: 0xE3FEA8 VA: 0xE3FEA8
	private ValueTuple<int, int, int> NumFirstTeamPlayers; // 0x18
	[TupleElementNamesAttribute] // RVA: 0xE3FF40 Offset: 0xE3FF40 VA: 0xE3FF40
	private ValueTuple<int, int, int> NumRotationPlayers; // 0x24
	[TupleElementNamesAttribute] // RVA: 0xE3FFD8 Offset: 0xE3FFD8 VA: 0xE3FFD8
	private ValueTuple<int, int> NumSquadPlayers; // 0x30
	private int MinSquadGoalKeepers; // 0x38
	private List<int> playersByRatingAsc; // 0x40
	private int playersByRatingAscIndex; // 0x48
	private Team strongestTeam; // 0x50
	private bool hasStrongestTeam; // 0x58
	private ClubSquadStatusProfile squadStatusProfile; // 0x60

	// Methods

	// RVA: 0x1838E9C Offset: 0x1838E9C VA: 0x1838E9C
	public void SetNumKeyPlayers(ValueTuple<int, int> minMax) { }

	// RVA: 0x1838EA4 Offset: 0x1838EA4 VA: 0x1838EA4
	public void SetNumFirstTeamPlayers(ValueTuple<int, int, int> minMax) { }

	// RVA: 0x1838EB0 Offset: 0x1838EB0 VA: 0x1838EB0
	public void SetNumRotationPlayers(ValueTuple<int, int, int> minMax) { }

	// RVA: 0x1838EBC Offset: 0x1838EBC VA: 0x1838EBC
	public void SetNumSquadPlayers(ValueTuple<int, int> minMax) { }

	// RVA: 0x1838EC4 Offset: 0x1838EC4 VA: 0x1838EC4
	public void SetMinSquadGoalkeepers(int min) { }

	// RVA: 0x1838ECC Offset: 0x1838ECC VA: 0x1838ECC
	public void .ctor(IClubSquadStatusManagerConfig config) { }

	// RVA: 0x1839160 Offset: 0x1839160 VA: 0x1839160
	public ClubSquadStatusProfile CalculateAllPlayerSquadStatusesForClub(short clubID) { }

	// RVA: 0x1839830 Offset: 0x1839830 VA: 0x1839830
	public ePlayerSquadStatus GetExpectedSquadStatusForNewPlayer(short clubID, int playerID) { }

	// RVA: 0x18391AC Offset: 0x18391AC VA: 0x18391AC
	private void Init(short clubID) { }

	// RVA: 0x1839A84 Offset: 0x1839A84 VA: 0x1839A84
	private bool SetStrongestTeam(short clubID) { }

	// RVA: 0x1839274 Offset: 0x1839274 VA: 0x1839274
	private void SetKeyPlayers() { }

	// RVA: 0x1839CA4 Offset: 0x1839CA4 VA: 0x1839CA4
	private void SetKeyPlayer(int playerID) { }

	// RVA: 0x1839330 Offset: 0x1839330 VA: 0x1839330
	private void SetFirstTeamPlayers() { }

	// RVA: 0x1839DD4 Offset: 0x1839DD4 VA: 0x1839DD4
	private void SetFirstTeamPlayer(int playerID) { }

	// RVA: 0x183950C Offset: 0x183950C VA: 0x183950C
	private void SetRotationPlayers() { }

	// RVA: 0x1839DE4 Offset: 0x1839DE4 VA: 0x1839DE4
	private void SetRotationPlayer(int playerID) { }

	// RVA: 0x1839650 Offset: 0x1839650 VA: 0x1839650
	private void SetBackUpPlayers() { }

	// RVA: 0x1839E7C Offset: 0x1839E7C VA: 0x1839E7C
	private void SetBackUpPlayer(int playerID) { }

	// RVA: 0x1839764 Offset: 0x1839764 VA: 0x1839764
	private void SetRestOfTeamPlayers() { }

	// RVA: 0x1839ED4 Offset: 0x1839ED4 VA: 0x1839ED4
	private void SetYoungPlayer(int playerID) { }

	// RVA: 0x1839F18 Offset: 0x1839F18 VA: 0x1839F18
	private void SetNotNeededPlayer(int playerID) { }

	// RVA: 0x183994C Offset: 0x183994C VA: 0x183994C
	private bool IsYoungPlayer(int playerID) { }

	// RVA: 0x18399C4 Offset: 0x18399C4 VA: 0x18399C4
	private bool IsPotentialFirstTeamPlayer(int playerID) { }

	// RVA: 0x1839BA8 Offset: 0x1839BA8 VA: 0x1839BA8
	public bool QualifiesForStatus(int playerID, ePlayerSquadStatus squadStatus, ValueTuple<int, int> minMaxCount) { }

	// RVA: 0x1839CB4 Offset: 0x1839CB4 VA: 0x1839CB4
	public bool QualifiesForStatus(int playerID, ePlayerSquadStatus squadStatus, ValueTuple<int, int, int> minMaxCount) { }

	// RVA: 0x183A00C Offset: 0x183A00C VA: 0x183A00C Slot: 4
	protected virtual ePlayerSquadStatus GetPlayerSquadStatus(int playerID) { }

	// RVA: 0x183A0B8 Offset: 0x183A0B8 VA: 0x183A0B8 Slot: 5
	protected virtual void SetPlayerSquadStatus(int playerID, ePlayerSquadStatus status) { }
}

// Namespace: 
