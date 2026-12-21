// namespace: (global)
// kind: class
// source: dump.cs lines 458253-458762

public class cMatch // TypeDefIndex: 8854
{
	// Fields
	public static cMatch instance; // 0x0
	public static float simTime; // 0x8
	public cUpdater updater; // 0x10
	public List<cPerson> persons; // 0x18
	public cPlayerCollision playerCollision; // 0x20
	public bool debugShootoutTriggered; // 0x28
	public int[] shootoutGoals; // 0x30
	public int freeKickSidekick; // 0x38
	public int afterGoalmouthDeadball; // 0x3C
	public bool afterDirectFreekick; // 0x40
	public eFormationSetPiece currentSetPiece; // 0x44
	public cGoal[] goals; // 0x48
	public bool highlightShotLock; // 0x50
	public int highlightShotLockPos; // 0x54
	public string debugSpotHomeAway; // 0x58
	public bool debugSpot; // 0x60
	public bool debugStop; // 0x61
	public bool rollback; // 0x62
	public bool forceSub; // 0x63
	public debugMatch debugMatchScript; // 0x68
	public float debugStopTime; // 0x70
	public float debugTime; // 0x74
	public int[] debugPens; // 0x78
	public int[] debugOwnGoals; // 0x80
	public int[] debugPensOT; // 0x88
	public int[] debugThrows; // 0x90
	public int[] debugCatches; // 0x98
	public int[] debugSaves; // 0xA0
	public int[] debugPost; // 0xA8
	public int[] debugCepts; // 0xB0
	public int[] debugFouls; // 0xB8
	public int[] debugOffsides; // 0xC0
	public int stateCount; // 0xC8
	public v3d prevBallPos; // 0xD0
	public List<string> randList; // 0xD8
	public float debugPos; // 0xE0
	public string debugSelectedAction; // 0xE8
	public bool debugManualShooting; // 0xF0
	public const float AHEAD_TIME = 20;
	public const float AHEAD_TIME_QUICK_PLAY = 10;
	public float aheadTime; // 0xF4
	public List<string> debugPrint; // 0xF8
	public cCommentary commentary; // 0x100
	public bool commentaryEnabled; // 0x108
	public List<int>[] pitchSectors; // 0x110
	public cMinorityReport minorityReport; // 0x118
	private cMatchSetup seSetup; // 0x120
	public SeFixtureInfo.SeFixtureInfoData fixtureInfo; // 0x128
	public float timeTaken; // 0x130
	public const int NORMAL_PLAY = 0;
	public const int IN_HIGHLIGHT = 1;
	public const int IN_REPLAY = 2;
	public int highlightState; // 0x134
	public string tacticsChangeSuggested; // 0x138
	public cMatchStats matchStats; // 0x140
	public float speedUpFactor; // 0x148
	private RectTransform rt; // 0x150
	private RectTransform rtH; // 0x158
	public float getBallTime; // 0x160
	public float ballTimeCount; // 0x164
	public float[] ballTime; // 0x168
	public bool halfTimeRun; // 0x170
	public bool shootoutComing; // 0x171
	public SeController seController; // 0x178
	public float kickTime; // 0x180
	public Dictionary<string, cSquad> squads; // 0x188
	public float time; // 0x190
	public int currentPeriod; // 0x194
	public int engineState; // 0x198
	public string teamInPlay; // 0x1A0
	public int playerOnBall; // 0x1A8
	public cPlayer playerWithBall; // 0x1B0
	public bool currentlyPlayerWithBall; // 0x1B8
	public Dictionary<string, cTeam> teams; // 0x1C0
	public float[] teamAvgRatings; // 0x1C8
	public string managedTeam; // 0x1D0
	public cBall ball; // 0x1D8
	public cReferee referee; // 0x1E0
	public cLinesman[] linesmen; // 0x1E8
	public cPhysio physio; // 0x1F0
	public cMedic medics; // 0x1F8
	public Dictionary<string, object> engineStateInfo; // 0x200
	public int action; // 0x208
	public float nextStateTime; // 0x20C
	public int nextEngineState; // 0x210
	public Dictionary<string, object> nextEngineStateInfo; // 0x218
	public string nextTeamInPlay; // 0x220
	public int nextPlayerOnBall; // 0x228
	public cPlan plan; // 0x230
	public cPlan planNext; // 0x238
	public Dictionary<string, object> preActionInfo; // 0x240
	public v3d lastHoldPos; // 0x248
	public int prevEngineState; // 0x250
	public Dictionary<string, object> prevEngineStateInfo; // 0x258
	public int prevPlayerOnBall; // 0x260
	public string prevTeamInPlay; // 0x268
	public int prevAction; // 0x270
	public float prevStateTime; // 0x274
	public int prevActionTemp; // 0x278
	public int prevEngineStateTemp; // 0x27C
	public Dictionary<string, object> engineStateInfoTemp; // 0x280
	public cPlayer kickReceiverTemp; // 0x288
	public string kickoffTeam; // 0x290
	public bool halfStart; // 0x298
	public int domBarCounter; // 0x29C
	public int finished; // 0x2A0
	public float liveMatchTime; // 0x2A4
	public float lookAheadStateTime; // 0x2A8
	public int liveMatchStateCount; // 0x2AC
	public cState currentState; // 0x2B0
	public List<cState> stateHistory; // 0x2B8
	public List<cState> UIstateHistory; // 0x2C0
	public List<cState> debugStateHistory; // 0x2C8
	public List<cState> debugCompStateHistory; // 0x2D0
	public int historyLengthCopy; // 0x2D8
	public List<cState> stateHistoryCopy; // 0x2E0
	public List<cState> debugStateHistoryCopy; // 0x2E8
	public bool debugReplay; // 0x2F0
	public cState[] stateHistoryCache; // 0x2F8
	public int stateHistoryCacheIndex; // 0x300
	public int stateHistoryCacheLength; // 0x304
	public int historyLength; // 0x308
	public cSoccerEngine soccerEngine; // 0x310
	public v3d matchEventPosition; // 0x318
	public MatchEvent lastEvent; // 0x320
	public MatchEvent currentEvent; // 0x324
	public MatchEvent nextEvent; // 0x328
	public float stateEndDelay; // 0x32C
	public int penaltyGoalDirection; // 0x330
	public cTeam attackers; // 0x338
	public cTeam defenders; // 0x340
	public bool teamIntentsCalculated; // 0x348
	public cFormation.cFormationParams formationParams; // 0x350
	public List<float> goalTimes; // 0x358
	public List<v3d> goalPositions; // 0x360
	private int liveStateIndex; // 0x368
	public int homeScore; // 0x36C
	public int awayScore; // 0x370
	public float[][] periods; // 0x378
	public GameObject commBar; // 0x380
	private bool quitGen; // 0x388
	private bool stateMade; // 0x389
	private float timeAfterGoalKick; // 0x38C
	private float timeAfterFreeKick; // 0x390
	private bool freeKickStarted; // 0x394
	private float timeAfterPenaltyKick; // 0x398
	private bool penaltyStarted; // 0x39C
	private cMatch.cMatchGatheredData currentGatheredData; // 0x3A0
	private cMatch.cMatchGatheredData[] gatheredData; // 0x3A8
	private const float DATA_MINIMUM_INTERVAL = 0.5;
	private const float DATA_TRIM_TIME = 60;
	private bool populatedGatheredData; // 0x3B0
	private int dataEntryIndex; // 0x3B4
	private int emptyDataEntries; // 0x3B8
	private bool foundValidData; // 0x3BC
	private const float DATA_GATHER_IS_EMPTY = -1;

	// Properties
	public int LiveStateIndex { get; }
	public cMatch.cMatchGatheredData CurrentGatheredData { get; }

	// Methods

	// RVA: 0x15460CC Offset: 0x15460CC VA: 0x15460CC
	public int get_LiveStateIndex() { }

	// RVA: 0x15460D4 Offset: 0x15460D4 VA: 0x15460D4
	public int GetFutureLiveStateIndex(int numberInTheFuture) { }

	// RVA: 0x1546144 Offset: 0x1546144 VA: 0x1546144
	public void initStateHistoryCache() { }

	// RVA: 0x154623C Offset: 0x154623C VA: 0x154623C
	public cState getDefaultState() { }

	// RVA: 0x1546298 Offset: 0x1546298 VA: 0x1546298
	public void init(cMatchSetup setup, cSoccerEngine soccerEngine) { }

	// RVA: 0x1546ED4 Offset: 0x1546ED4 VA: 0x1546ED4
	public void _initState() { }

	// RVA: 0x1549098 Offset: 0x1549098 VA: 0x1549098
	public Dictionary<string, object> engineStateInfoSerialize(Dictionary<string, object> engineStateInfo) { }

	// RVA: 0x1549128 Offset: 0x1549128 VA: 0x1549128
	public Dictionary<string, object> engineStateInfoDeserialize(Dictionary<string, object> data) { }

	// RVA: 0x1549130 Offset: 0x1549130 VA: 0x1549130
	public float debugPlayerPos(cTeam team) { }

	// RVA: 0x154764C Offset: 0x154764C VA: 0x154764C
	public cState saveState() { }

	// RVA: 0x1549254 Offset: 0x1549254 VA: 0x1549254
	public cState debugSaveState() { }

	// RVA: 0x1549710 Offset: 0x1549710 VA: 0x1549710
	public bool loadStateFromDebugHistory(float time) { }

	// RVA: 0x1549B44 Offset: 0x1549B44 VA: 0x1549B44
	public void checkDeterminism(float time) { }

	// RVA: 0x1549B7C Offset: 0x1549B7C VA: 0x1549B7C
	public cState findStateInDebugCompStateHistory(float time) { }

	// RVA: 0x154A178 Offset: 0x154A178 VA: 0x154A178
	public void chopDebugHistory(float time) { }

	// RVA: 0x1549C34 Offset: 0x1549C34 VA: 0x1549C34
	public void compareState(cState state) { }

	// RVA: 0x154A280 Offset: 0x154A280 VA: 0x154A280
	public void freeOneState() { }

	// RVA: 0x154A308 Offset: 0x154A308 VA: 0x154A308
	public void freeOneUIState() { }

	// RVA: 0x15497F4 Offset: 0x15497F4 VA: 0x15497F4
	public void loadState(cState state) { }

	// RVA: 0x154A3CC Offset: 0x154A3CC VA: 0x154A3CC
	public void prepareNextState() { }

	// RVA: 0x154A5E4 Offset: 0x154A5E4 VA: 0x154A5E4
	public void runState() { }

	// RVA: 0x154A3A4 Offset: 0x154A3A4 VA: 0x154A3A4
	public void setSeed(int seed) { }

	// RVA: 0x1550B54 Offset: 0x1550B54 VA: 0x1550B54
	public bool stateLoadedForTime(float time) { }

	// RVA: 0x1550B80 Offset: 0x1550B80 VA: 0x1550B80
	public bool loadStateFromHistory(float time) { }

	// RVA: 0x1550C50 Offset: 0x1550C50 VA: 0x1550C50
	public void chopHistory(float time) { }

	// RVA: 0x1550D08 Offset: 0x1550D08 VA: 0x1550D08
	public void testHistory() { }

	// RVA: 0x1551054 Offset: 0x1551054 VA: 0x1551054
	public float newGenerateStatesToTime(float time) { }

	// RVA: 0x1551268 Offset: 0x1551268 VA: 0x1551268
	public float checkHighlightTime(float time) { }

	// RVA: 0x1551224 Offset: 0x1551224 VA: 0x1551224
	public bool stateLoaded(cState state) { }

	// RVA: 0x1551388 Offset: 0x1551388 VA: 0x1551388
	public float generateState() { }

	// RVA: 0x1551DEC Offset: 0x1551DEC VA: 0x1551DEC
	public cState findStateInHistory(float time) { }

	// RVA: 0x1551EA0 Offset: 0x1551EA0 VA: 0x1551EA0
	public int findStateIndexInHistory(float time) { }

	// RVA: 0x1551F58 Offset: 0x1551F58 VA: 0x1551F58
	public float getNextStateTime() { }

	// RVA: 0x1551F60 Offset: 0x1551F60 VA: 0x1551F60
	public void ClearFutureStates(float cutOffTime) { }

	// RVA: 0x15520C4 Offset: 0x15520C4 VA: 0x15520C4
	public void CreateStateHistoryCopy() { }

	// RVA: 0x1552224 Offset: 0x1552224 VA: 0x1552224
	public void RevertDebugHistory() { }

	// RVA: 0x1552248 Offset: 0x1552248 VA: 0x1552248
	public void ResetModdedPlayerAttributes() { }

	// RVA: 0x1552488 Offset: 0x1552488 VA: 0x1552488
	public void ResetModdedTacticOptions() { }

	// RVA: 0x1546BA8 Offset: 0x1546BA8 VA: 0x1546BA8
	public void initEngineStats() { }

	// RVA: 0x15527BC Offset: 0x15527BC VA: 0x15527BC
	public cTactics getTeamTacticsAtTime(string homeAway, float time) { }

	// RVA: 0x1552550 Offset: 0x1552550 VA: 0x1552550
	public cTactics getTeamTactics(string homeAway, bool ignorePending) { }

	// RVA: 0x15526D8 Offset: 0x15526D8 VA: 0x15526D8
	public cSquad.cChanges setTeamTactics(cTactics tactics, string homeAway = "") { }

	// RVA: 0x1546BB8 Offset: 0x1546BB8 VA: 0x1546BB8
	public void initTiming() { }

	// RVA: 0x1552964 Offset: 0x1552964 VA: 0x1552964
	public void markCurrentPeriodAsEnded(float t) { }

	// RVA: 0x15529B8 Offset: 0x15529B8 VA: 0x15529B8
	public void endCurrentPeriod(float t, bool shootout = False) { }

	// RVA: 0x1552C18 Offset: 0x1552C18 VA: 0x1552C18
	public float simTimeToMatchTime(float t) { }

	// RVA: 0x1552CEC Offset: 0x1552CEC VA: 0x1552CEC
	public string getFreeKickType(v3d pos, cPlayer iAttrSelector, int kickDirection) { }

	// RVA: 0x1552E68 Offset: 0x1552E68 VA: 0x1552E68
	public v3d getKickerPos(v3d vKickPos, int goalDirection, cPlayer player, float maxRunLength) { }

	// RVA: 0x15530AC Offset: 0x15530AC VA: 0x15530AC
	public float getReplayStartTime() { }

	// RVA: 0x1553264 Offset: 0x1553264 VA: 0x1553264
	public float getReplayEndTime() { }

	// RVA: 0x1553324 Offset: 0x1553324 VA: 0x1553324
	public Dictionary<string, object> scoresTied(int homeScore, int awayScore, bool isLeg2, int leg1HomeScore, int leg1AwayScore) { }

	// RVA: 0x15534CC Offset: 0x15534CC VA: 0x15534CC
	public Dictionary<string, object> gameEndsInThisHalf() { }

	// RVA: 0x154D3D0 Offset: 0x154D3D0 VA: 0x154D3D0
	public bool goodTimeToBlowWhistle() { }

	// RVA: 0x1547B74 Offset: 0x1547B74 VA: 0x1547B74
	public void doLiveUpdates(int idx) { }

	// RVA: 0x1553750 Offset: 0x1553750 VA: 0x1553750
	public void updateDominationBar(cMatchStats matchStats) { }

	// RVA: 0x1546AB8 Offset: 0x1546AB8 VA: 0x1546AB8
	public void initDomBar() { }

	// RVA: 0x15539A4 Offset: 0x15539A4 VA: 0x15539A4
	public void setDomBar(double homeDom) { }

	// RVA: 0x1553A24 Offset: 0x1553A24 VA: 0x1553A24
	public void enableCommentary(bool trueFalse) { }

	// RVA: 0x1553A30 Offset: 0x1553A30 VA: 0x1553A30
	public void clearPendingTactics(string homeAway) { }

	// RVA: 0x1553AAC Offset: 0x1553AAC VA: 0x1553AAC
	public string isTacticsChangeSuggested() { }

	// RVA: 0x1553AB4 Offset: 0x1553AB4 VA: 0x1553AB4
	public void clearSuggestedTacticsChange() { }

	// RVA: 0x1553B04 Offset: 0x1553B04 VA: 0x1553B04
	public float update(float time, float dt) { }

	// RVA: 0x1548F90 Offset: 0x1548F90 VA: 0x1548F90
	public void setMinorityReport(float start, float end) { }

	// RVA: 0x1551640 Offset: 0x1551640 VA: 0x1551640
	public void checkMinorityReport() { }

	// RVA: 0x1554194 Offset: 0x1554194 VA: 0x1554194
	public void adjustRunSpeeds(float timeTaken) { }

	// RVA: 0x1554240 Offset: 0x1554240 VA: 0x1554240
	public float formationsToStandstill(List<int> playersToIgnore, float randDist = 0) { }

	// RVA: 0x154D45C Offset: 0x154D45C VA: 0x154D45C
	public void triggerPeriodEndState() { }

	// RVA: 0x154D7D8 Offset: 0x154D7D8 VA: 0x154D7D8
	public bool subAllowed(int engineState) { }

	// RVA: 0x154D820 Offset: 0x154D820 VA: 0x154D820
	public bool isSubState(int engineState) { }

	// RVA: 0x1554350 Offset: 0x1554350 VA: 0x1554350
	public bool isTacticsAllowed(int engineState) { }

	// RVA: 0x154E224 Offset: 0x154E224 VA: 0x154E224
	public bool endOfHalf() { }

	// RVA: 0x154E674 Offset: 0x154E674 VA: 0x154E674
	public bool ballOutOfPlay() { }

	// RVA: 0x15543F0 Offset: 0x15543F0 VA: 0x15543F0
	public string whoseGoal(int boundary) { }

	// RVA: 0x154D830 Offset: 0x154D830 VA: 0x154D830
	public void triggerInstructionState() { }

	// RVA: 0x154E250 Offset: 0x154E250 VA: 0x154E250
	public cPlayResult processEndOfHalf() { }

	// RVA: 0x154E6B0 Offset: 0x154E6B0 VA: 0x154E6B0
	public cPlayResult processOutOfPlay() { }

	// RVA: 0x1550150 Offset: 0x1550150 VA: 0x1550150
	public cPlayResult processFreeBall() { }

	// RVA: 0x1550350 Offset: 0x1550350 VA: 0x1550350
	public cPlayResult processSlidingTackle() { }

	// RVA: 0x154B1CC Offset: 0x154B1CC VA: 0x154B1CC
	public void processShootout() { }

	// RVA: 0x15505C8 Offset: 0x15505C8 VA: 0x15505C8
	public cPlayResult processHittingPost() { }

	// RVA: 0x15544CC Offset: 0x15544CC VA: 0x15544CC
	public void setController(SeController c) { }

	// RVA: 0x15544D4 Offset: 0x15544D4 VA: 0x15544D4
	public string getCorner(v3d pos) { }

	// RVA: 0x1554580 Offset: 0x1554580 VA: 0x1554580
	public v3d clampToPitch(v3d pos, float delta = 0) { }

	// RVA: 0x15545F8 Offset: 0x15545F8 VA: 0x15545F8
	public v3d clampVecToPitch(v3d start, v3d end, float delta = 0) { }

	// RVA: 0x1554804 Offset: 0x1554804 VA: 0x1554804
	public v3d clampInsideWalls(v3d pos, float delta = 0) { }

	// RVA: 0x155487C Offset: 0x155487C VA: 0x155487C
	public void clampToPenaltyArea(v3d point, float delta = 0, int goalDirection = -1) { }

	// RVA: 0x1554910 Offset: 0x1554910 VA: 0x1554910
	public void print(string str) { }

	// RVA: 0x1554914 Offset: 0x1554914 VA: 0x1554914
	public bool allPlayersOffPitch() { }

	// RVA: 0x15549C0 Offset: 0x15549C0 VA: 0x15549C0
	public void debugGoal(string homeAway, int goalType) { }

	// RVA: 0x1554A78 Offset: 0x1554A78 VA: 0x1554A78
	public bool IsCorner() { }

	// RVA: 0x1554C90 Offset: 0x1554C90 VA: 0x1554C90
	public bool IsGoalkick(float deltaTime) { }

	// RVA: 0x1554D48 Offset: 0x1554D48 VA: 0x1554D48
	public bool IsFreeKick(float deltaTime) { }

	// RVA: 0x1554D90 Offset: 0x1554D90 VA: 0x1554D90
	public bool IsPenalty(float deltaTime) { }

	// RVA: 0x1554E60 Offset: 0x1554E60 VA: 0x1554E60
	public bool IsThrowIn() { }

	// RVA: 0x1554EDC Offset: 0x1554EDC VA: 0x1554EDC
	private bool IsKickOff() { }

	// RVA: 0x1555014 Offset: 0x1555014 VA: 0x1555014
	public bool IsGoal() { }

	// RVA: 0x15550BC Offset: 0x15550BC VA: 0x15550BC
	public bool IsCutsceneState() { }

	// RVA: 0x1554054 Offset: 0x1554054 VA: 0x1554054
	private bool IsFastForwarding() { }

	// RVA: 0x1554B18 Offset: 0x1554B18 VA: 0x1554B18
	private void SetMatchEventPos(cMatch.ESIType esiType, string esiName) { }

	// RVA: 0x15550F0 Offset: 0x15550F0 VA: 0x15550F0
	public cPlayer[] findNearestPlayer(v3d point, float time) { }

	// RVA: 0x1555280 Offset: 0x1555280 VA: 0x1555280
	public void UpdateAllPlayerAnimations(float time) { }

	// RVA: 0x155532C Offset: 0x155532C VA: 0x155532C
	public void updateBrains(float time) { }

	// RVA: 0x15553D8 Offset: 0x15553D8 VA: 0x15553D8
	public cMatch.CapturedStateData CaptureStateData(cPlayer playerRef) { }

	// RVA: 0x1555FA0 Offset: 0x1555FA0 VA: 0x1555FA0
	public cMatch.CapturedStateData CaptureStateData(cBall ball) { }

	// RVA: 0x15561F0 Offset: 0x15561F0 VA: 0x15561F0
	public bool newPOB() { }

	// RVA: 0x15512C4 Offset: 0x15512C4 VA: 0x15512C4
	public void removeOldSections(float time) { }

	// RVA: 0x1550814 Offset: 0x1550814 VA: 0x1550814
	public void CalculateAttackers(string teamInPlay = "") { }

	// RVA: 0x1547528 Offset: 0x1547528 VA: 0x1547528
	public void runToNewRun(float time, float nextTime) { }

	// RVA: 0x155621C Offset: 0x155621C VA: 0x155621C
	public cMatch.cMatchGatheredData get_CurrentGatheredData() { }

	// RVA: 0x1556224 Offset: 0x1556224 VA: 0x1556224
	private cMatch.cMatchGatheredData GetGatheredDataAtTime(float time) { }

	// RVA: 0x1550AF4 Offset: 0x1550AF4 VA: 0x1550AF4
	public cMatch.cMatchGatheredData GatherMatchData(float matchTime) { }

	// RVA: 0x15563AC Offset: 0x15563AC VA: 0x15563AC
	private void CheckGatheredDataIsPopulated() { }

	// RVA: 0x15564A0 Offset: 0x15564A0 VA: 0x15564A0
	public void .ctor() { }

	// RVA: 0x15568D0 Offset: 0x15568D0 VA: 0x15568D0
	private static void .cctor() { }
}

// Namespace: 
