// namespace: (global)
// kind: class
// source: dump.cs lines 478556-478596

public class EngineQuick // TypeDefIndex: 9352
{
	// Fields
	private const int DEFENDERSHOTCHANCE = 1;
	private const int MIDFIELDERSHOTCHANCE = 5;
	private const int ATTACKERSHOTCHANCE = 50;
	private const int DEFENDERASSISTCHANCE = 10;
	private const int MIDFIELDERASSISTCHANCE = 50;
	private const int ATTACKERASSISTCHANCE = 35;

	// Methods

	// RVA: 0x14E99BC Offset: 0x14E99BC VA: 0x14E99BC
	public static bool IsTimeUsed(int eq_event_type, int eventtype) { }

	// RVA: 0x14E99C8 Offset: 0x14E99C8 VA: 0x14E99C8
	public static bool IsPlyOnPitch(int teamix, int plyix, int time) { }

	// RVA: 0x14E9B54 Offset: 0x14E9B54 VA: 0x14E9B54
	public static int GetGoalScorer(Team tm, int time, int whichSide) { }

	// RVA: 0x14E9D74 Offset: 0x14E9D74 VA: 0x14E9D74
	public static int GetGoalAssist(Team tm, int scorer, int time, int whichSide) { }

	// RVA: 0x14E9FA4 Offset: 0x14E9FA4 VA: 0x14E9FA4
	public static int GetOwnGoalScorer(Team tm) { }

	// RVA: 0x14EA2F4 Offset: 0x14EA2F4 VA: 0x14EA2F4
	public static int FindMoM() { }

	// RVA: 0x14EA6DC Offset: 0x14EA6DC VA: 0x14EA6DC
	public static void PlayFixture(Fixture fixture, DateTime fixturetime) { }

	// RVA: 0x14EDB3C Offset: 0x14EDB3C VA: 0x14EDB3C
	private static void CalculateTeamPlayerPerformance(int WhichTeam, int bigwin, int matchoutcome, FixturePlayer[] fixturePlayers, int matchSkillAverage, PlayerSquad clubPlayers) { }

	// RVA: 0x14EE268 Offset: 0x14EE268 VA: 0x14EE268
	public void .ctor() { }
}

// Namespace: 
