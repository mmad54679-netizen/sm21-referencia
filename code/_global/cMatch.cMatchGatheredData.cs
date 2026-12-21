// namespace: (global)
// kind: class
// source: dump.cs lines 458826-458853

public class cMatch.cMatchGatheredData // TypeDefIndex: 8860
{
	// Fields
	public float time; // 0x10
	private cMatch.cMatchGatheredTeamData homeData; // 0x18
	private cMatch.cMatchGatheredTeamData awayData; // 0x20
	public v3d ballStartPos; // 0x28
	public v3d ballIntervalPos; // 0x30
	public v3d ballEndPos; // 0x38
	private float interval; // 0x40
	public cTeam attackingTeam; // 0x48

	// Methods

	// RVA: 0x110A5D0 Offset: 0x110A5D0 VA: 0x110A5D0
	public cMatch.cMatchGatheredTeamData GetTeamData(cTeam team) { }

	// RVA: 0x110A650 Offset: 0x110A650 VA: 0x110A650
	public cMatch.cMatchGatheredTeamData GetOppositionData(cTeam team) { }

	// RVA: 0x110A6D0 Offset: 0x110A6D0 VA: 0x110A6D0
	public void PopulateMatchData(cMatch match, float matchTime) { }

	// RVA: 0x110AF08 Offset: 0x110AF08 VA: 0x110AF08
	public void .ctor() { }
}

// Namespace: 
