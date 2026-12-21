// namespace: (global)
// kind: class
// source: dump.cs lines 456086-456246

public class cSquad // TypeDefIndex: 8803
{
	// Fields
	public SeFixtureInfo.SeFixtureInfoTeamData teamInfo; // 0x10
	public string homeAway; // 0x18
	public int startingFormation; // 0x20
	public cSquadPlayer[] starting; // 0x28
	public List<cTactics> timeline; // 0x30
	public float time; // 0x38
	public int currentFormation; // 0x3C
	public int[] currentLineUp; // 0x40
	public cInstructions currentInst; // 0x48
	public cTactics pendingChanges; // 0x50
	public int numSubsMade; // 0x58
	public bool hasChanges; // 0x5C
	public int numStart; // 0x60
	public int numSubs; // 0x64
	public int totalPlayers; // 0x68
	public int subsPermitted; // 0x6C
	public bool isAI; // 0x70
	public cSoccerEngine soccerEngine; // 0x78

	// Methods

	// RVA: 0x109D390 Offset: 0x109D390 VA: 0x109D390
	public void .ctor(string homeAway, SeFixtureInfo.SeFixtureInfoTeamData teamInfo, cSoccerEngine soccerEngine) { }

	// RVA: 0x109D4A4 Offset: 0x109D4A4 VA: 0x109D4A4
	public void update(float t) { }

	// RVA: 0x109D5E0 Offset: 0x109D5E0 VA: 0x109D5E0
	public cInstructions getCurrentInst() { }

	// RVA: 0x109D5E8 Offset: 0x109D5E8 VA: 0x109D5E8
	public cSquad.cPendingRes testPendingInstructions() { }

	// RVA: 0x109E538 Offset: 0x109E538 VA: 0x109E538
	public void clearPendingChanges() { }

	// RVA: 0x109E540 Offset: 0x109E540 VA: 0x109E540
	public bool hasPendingInstructions() { }

	// RVA: 0x109E550 Offset: 0x109E550 VA: 0x109E550
	public bool isAvailable(int playerNum) { }

	// RVA: 0x109E5A4 Offset: 0x109E5A4 VA: 0x109E5A4
	public bool playerExists(int playerNum) { }

	// RVA: 0x109E6B0 Offset: 0x109E6B0 VA: 0x109E6B0
	public List<int> getPlayersOnPitch() { }

	// RVA: 0x109E7A8 Offset: 0x109E7A8 VA: 0x109E7A8
	public void addFitnessEvent(int playerNum, float time, float fitness) { }

	// RVA: 0x109E7AC Offset: 0x109E7AC VA: 0x109E7AC
	public void init(cMatchSetup setup) { }

	// RVA: 0x109F2A8 Offset: 0x109F2A8 VA: 0x109F2A8
	public void clearFutureTimeline(float t) { }

	// RVA: 0x109F38C Offset: 0x109F38C VA: 0x109F38C
	public cInstructions getCurrentInstStringKeys() { }

	// RVA: 0x109ED60 Offset: 0x109ED60 VA: 0x109ED60
	public cInstructions instructionDataFromStringKeys(cInstructions instructionData) { }

	// RVA: 0x109F394 Offset: 0x109F394 VA: 0x109F394
	public cInstructions instructionDataToStringKeys(cInstructions instructionData) { }

	// RVA: 0x109EEBC Offset: 0x109EEBC VA: 0x109EEBC
	public cInstructions createInstructionData(cInstructions overrides) { }

	// RVA: 0x109EBB4 Offset: 0x109EBB4 VA: 0x109EBB4
	public cSquadPlayer createStartingData() { }

	// RVA: 0x109F578 Offset: 0x109F578 VA: 0x109F578
	public float getFitness(int playerNum) { }

	// RVA: 0x109F724 Offset: 0x109F724 VA: 0x109F724
	public void invalidateFuture(float t) { }

	// RVA: 0x109F964 Offset: 0x109F964 VA: 0x109F964
	public cInjuryData createInjuryData() { }

	// RVA: 0x109D4EC Offset: 0x109D4EC VA: 0x109D4EC
	public cTactics getPrevTimelineEntry(float time) { }

	// RVA: 0x109EA2C Offset: 0x109EA2C VA: 0x109EA2C
	public cTactics createTimelineData(float time) { }

	// RVA: 0x109FA60 Offset: 0x109FA60 VA: 0x109FA60
	public void sendOff(int playerNum, float time) { }

	// RVA: 0x109FAA4 Offset: 0x109FAA4 VA: 0x109FAA4
	public void giveWarning(int playerNum, float time) { }

	// RVA: 0x109FB44 Offset: 0x109FB44 VA: 0x109FB44
	public bool giveYC(int playerNum, float time) { }

	// RVA: 0x109EC0C Offset: 0x109EC0C VA: 0x109EC0C
	public void injure(int playerNum, float time, int id, float injLen) { }

	// RVA: 0x109FC14 Offset: 0x109FC14 VA: 0x109FC14
	public bool usedAllSubs() { }

	// RVA: 0x109E5E8 Offset: 0x109E5E8 VA: 0x109E5E8
	public bool isSentOff(int playerNum) { }

	// RVA: 0x109FC28 Offset: 0x109FC28 VA: 0x109FC28
	public bool isSubbedOff(int playerNum) { }

	// RVA: 0x109FC8C Offset: 0x109FC8C VA: 0x109FC8C
	public List<float> getYCs(int playerNum) { }

	// RVA: 0x109E64C Offset: 0x109E64C VA: 0x109E64C
	public bool isOffInjured(int playerNum) { }

	// RVA: 0x109FDA0 Offset: 0x109FDA0 VA: 0x109FDA0
	public bool isValidKeeperPos(int pos) { }

	// RVA: 0x109FDC0 Offset: 0x109FDC0 VA: 0x109FDC0
	public bool isValidOutfieldPos(int pos) { }

	// RVA: 0x109E240 Offset: 0x109E240 VA: 0x109E240
	public int getChangesFromInstructionData(cInstructions currentInst, cInstructions reqInst) { }

	// RVA: 0x109FDCC Offset: 0x109FDCC VA: 0x109FDCC
	private bool PlayerRolesEqual(cInstructions current, cInstructions reqInst) { }

	// RVA: 0x109DC34 Offset: 0x109DC34 VA: 0x109DC34
	public List<int>[] getSubsFromSwapData(int[] currentLineUp, int[] swapData) { }

	// RVA: 0x109DF38 Offset: 0x109DF38 VA: 0x109DF38
	public List<int>[] getOnPitchSwaps(int[] currentLineUp, int[] swapData) { }

	// RVA: 0x109FE6C Offset: 0x109FE6C VA: 0x109FE6C
	public cTactics getPendingChangesStringKeys() { }

	// RVA: 0x109FF18 Offset: 0x109FF18 VA: 0x109FF18
	public cSquad.cChanges doPendingInstructions(float time) { }

	// RVA: 0x10A01BC Offset: 0x10A01BC VA: 0x10A01BC
	public cSquad.cChanges requestChanges(cTactics changes, float time, bool force = False) { }

	// RVA: 0x109FF54 Offset: 0x109FF54 VA: 0x109FF54
	public cSquad.cChanges _requestChangesInternal(cTactics changes, float time, bool force) { }

	// RVA: 0x109E188 Offset: 0x109E188 VA: 0x109E188
	public cSquad.cTestRes _testInst(cInstructions instData) { }

	// RVA: 0x109D800 Offset: 0x109D800 VA: 0x109D800
	public cSquad.cTestRes _testSwaps(int[] swapData) { }

	// RVA: 0x10A04A8 Offset: 0x10A04A8 VA: 0x10A04A8
	public cSquad.cTestRes _doInst(cInstructions instData, float time) { }

	// RVA: 0x10A0288 Offset: 0x10A0288 VA: 0x10A0288
	public cSquad.cTestRes _doSwaps(int[] swapData, float time) { }
}

// Namespace: 
