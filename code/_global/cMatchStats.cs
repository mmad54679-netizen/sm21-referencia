// namespace: (global)
// kind: class
// source: dump.cs lines 453716-453776

public class cMatchStats // TypeDefIndex: 8721
{
	// Fields
	public cSoccerEngine soccerEngine; // 0x10
	public SeFixtureInfo.SeFixtureInfoData fixtureInfo; // 0x18
	public bool hasChanges; // 0x20
	public float time; // 0x24
	public List<cDomination> domination; // 0x28
	public Dictionary<float, int> timingEvents; // 0x30
	private bool timingEventsChanged; // 0x38
	public Dictionary<string, cTeamStats> teams; // 0x40

	// Methods

	// RVA: 0x110E9C4 Offset: 0x110E9C4 VA: 0x110E9C4
	public cPlayerStats createPlayerStatsEntry() { }

	// RVA: 0x110EA20 Offset: 0x110EA20 VA: 0x110EA20
	public void initPlayerStats(cTeamStats teamStats) { }

	// RVA: 0x110EB28 Offset: 0x110EB28 VA: 0x110EB28
	public void init(cSoccerEngine soccerEngine) { }

	// RVA: 0x110ED5C Offset: 0x110ED5C VA: 0x110ED5C
	private float toClockTime(float time, bool FTclamp = True) { }

	// RVA: 0x110EDC4 Offset: 0x110EDC4 VA: 0x110EDC4
	public void registerTimingEvent(float time, int type) { }

	// RVA: 0x110EF20 Offset: 0x110EF20 VA: 0x110EF20
	public void updatePossession(string homeAway, float timeOnBall) { }

	// RVA: 0x110F0D8 Offset: 0x110F0D8 VA: 0x110F0D8
	public void updateFitness(string homeAway, int playerID, float fitness) { }

	// RVA: 0x110F220 Offset: 0x110F220 VA: 0x110F220
	public void updateShootout(string[] order, int[] score) { }

	// RVA: 0x110F2F8 Offset: 0x110F2F8 VA: 0x110F2F8
	public void updatePerf(string homeAway, int playerID, float perf) { }

	// RVA: 0x110F454 Offset: 0x110F454 VA: 0x110F454
	public void registerGoal(string homeAway, string scorerTeam, int playerID, int goalType, float time, string assistHomeAway, int assistPlayerID, int prevAction) { }

	// RVA: 0x110FB3C Offset: 0x110FB3C VA: 0x110FB3C
	public void registerInjury(string homeAway, int playerID, int injType, int injLen, float time) { }

	// RVA: 0x110FD78 Offset: 0x110FD78 VA: 0x110FD78
	public void registerCard(string homeAway, int playerID, string cardType, float time) { }

	// RVA: 0x1110174 Offset: 0x1110174 VA: 0x1110174
	public void registerSub(string homeAway, int playerOn, int PlayerOff, float time) { }

	// RVA: 0x110F824 Offset: 0x110F824 VA: 0x110F824
	public void registerEvent(string homeAway, int playerID, string type) { }

	// RVA: 0x1110290 Offset: 0x1110290 VA: 0x1110290
	public void .ctor() { }
}

// Namespace: 
