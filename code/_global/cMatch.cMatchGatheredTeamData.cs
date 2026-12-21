// namespace: (global)
// kind: class
// source: dump.cs lines 458854-458890

public class cMatch.cMatchGatheredTeamData // TypeDefIndex: 8861
{
	// Fields
	public cMatch.cMatchGatheredTeamData otherTeamData; // 0x10
	public int playersNearBall; // 0x18
	public int playersAheadOfBall; // 0x1C
	public float formationAccuracy; // 0x20
	public List<cPlayer> playersMakingRuns; // 0x28
	public List<cPlayer> markedPlayers; // 0x30
	public List<cPlayer> playersInSpace; // 0x38
	public float offsideLineDistance; // 0x40
	public float closestTeammateAtInterval; // 0x44
	public float closestOppositionAtInterval; // 0x48
	public float closestMidfielderDistanceToPoB; // 0x4C
	public cPlayer closestMidfielderToPoB; // 0x50
	public cPlayer closestPlayerToPoB; // 0x58
	public cMatch.cMatchGatheredPlayerData[] playerData; // 0x60
	private bool createdPlayerArray; // 0x68
	private int i; // 0x6C
	private int j; // 0x70

	// Methods

	// RVA: 0x110A884 Offset: 0x110A884 VA: 0x110A884
	public void ResetTeamData(cTeam team) { }

	// RVA: 0x110A9D8 Offset: 0x110A9D8 VA: 0x110A9D8
	public void PopulatePlayerPositions(cTeam team, float matchTime) { }

	// RVA: 0x110AA8C Offset: 0x110AA8C VA: 0x110AA8C
	public void PopulatePlayerDistances(cMatch match, cTeam team) { }

	// RVA: 0x110AF90 Offset: 0x110AF90 VA: 0x110AF90
	public void .ctor() { }
}

// Namespace: 
