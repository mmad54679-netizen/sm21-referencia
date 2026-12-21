// namespace: (global)
// kind: class
// source: dump.cs lines 474165-474199

public class AverageClubSquadStatusConfig : IClubSquadStatusManagerConfig // TypeDefIndex: 9234
{
	// Fields
	[TupleElementNamesAttribute] // RVA: 0xE3FBE0 Offset: 0xE3FBE0 VA: 0xE3FBE0
	private readonly ValueTuple<int, int> NumKeyPlayers; // 0x10
	[TupleElementNamesAttribute] // RVA: 0xE3FC68 Offset: 0xE3FC68 VA: 0xE3FC68
	private readonly ValueTuple<int, int, int> NumFirstTeamPlayers; // 0x18
	[TupleElementNamesAttribute] // RVA: 0xE3FD00 Offset: 0xE3FD00 VA: 0xE3FD00
	private readonly ValueTuple<int, int, int> NumRotationPlayers; // 0x24
	[TupleElementNamesAttribute] // RVA: 0xE3FD98 Offset: 0xE3FD98 VA: 0xE3FD98
	private readonly ValueTuple<int, int> NumSquadPlayers; // 0x30
	private const int MinSquadGoalKeepers = 3;

	// Methods

	// RVA: 0x1346FF8 Offset: 0x1346FF8 VA: 0x1346FF8 Slot: 4
	public ValueTuple<int, int> GetNumKeyPlayers() { }

	// RVA: 0x1347000 Offset: 0x1347000 VA: 0x1347000 Slot: 5
	public ValueTuple<int, int, int> GetNumFirstTeamPlayers() { }

	// RVA: 0x1347010 Offset: 0x1347010 VA: 0x1347010 Slot: 6
	public ValueTuple<int, int, int> GetNumRotationPlayers() { }

	// RVA: 0x1347020 Offset: 0x1347020 VA: 0x1347020 Slot: 7
	public ValueTuple<int, int> GetNumSquadPlayers() { }

	// RVA: 0x1347028 Offset: 0x1347028 VA: 0x1347028 Slot: 8
	public int GetMinSquadGoalKeepers() { }

	// RVA: 0x1347030 Offset: 0x1347030 VA: 0x1347030
	public void .ctor() { }
}

// Namespace: 
