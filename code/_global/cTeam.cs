// namespace: (global)
// kind: class
// source: dump.cs lines 456501-457188

public class cTeam // TypeDefIndex: 8820
{
	// Fields
	private cTeamposInfo[] teamPosInfo; // 0x10
	public float playedSafeCount; // 0x18
	public float holdUpCount; // 0x1C
	public int slideDribbleCount; // 0x20
	public float offsideError; // 0x24
	public float pendingActionTime; // 0x28
	public bool isBot; // 0x2C
	public float allowTackle; // 0x30
	public float debugSubTime; // 0x34
	public List<cChargeRule> chargeRules; // 0x38
	public const float WALK_SPEED = 4;
	private cSoccerEngine soccerEngine; // 0x40
	public string homeAway; // 0x48
	public int index; // 0x50
	public int goalDirection; // 0x54
	public v2d[] formationMetres; // 0x58
	public cInstructions inst; // 0x60
	public SeFixtureInfo.SeFixtureInfoTeamData teamInfo; // 0x68
	public int formationID; // 0x70
	public v2d[] formation; // 0x78
	public int numStarting; // 0x80
	public int numSubs; // 0x84
	public int totalPlayers; // 0x88
	public float offsideTrapLine; // 0x8C
	public float lastFreshnessUpdate; // 0x90
	public Dictionary<int, cPlayer> playerCache; // 0x98
	public Dictionary<int, cPlayer> players; // 0xA0
	public Dictionary<int, cPlayer> teamPos; // 0xA8
	public cPlayer[] quickTeamPos; // 0xB0
	public int quickTeamLength; // 0xB8
	public bool teamSetupChanged; // 0xBC
	public int charge; // 0xC0
	public int dirIndex; // 0xC4
	public cSquad squad; // 0xC8
	public int keeperCharging; // 0xD0
	public float prevFormationToX; // 0xD4
	public float prevFormationFromX; // 0xD8
	public float formationToX; // 0xDC
	public float formationFromX; // 0xE0
	public float formationBallX; // 0xE4
	public float prevFormationBallX; // 0xE8
	public float patience; // 0xEC
	public bool playerIsMakingRun; // 0xF0
	public cPlayer runMaker; // 0xF8
	public float runEndTime; // 0x100
	public float nextRunStartTime; // 0x104
	public float lastOffsideLine; // 0x108
	public cTactics currentStateTactics; // 0x110
	public cFormation.FormationReport formationReport; // 0x118
	public cFormation.FormationLines formationLines; // 0x120
	private cTeam otherTeam; // 0x128
	private List<bool> runOnce; // 0x130
	private List<double> randomIntervals; // 0x138
	private int[] debugLineup; // 0x140
	private v3d gPICQsubV3d; // 0x148
	private float gPICQdist; // 0x150
	private float gPICQrad2; // 0x154
	private cPlayer cPICQplayer; // 0x158
	private int cPICQIndex; // 0x160
	private int offsideLinetotalPlayers; // 0x164
	private v3d offsideLineBallPos; // 0x168
	private float offsideLineLine; // 0x170
	private cPlayer offsideLineplayer1; // 0x178
	private cPlayer offsideLineplayer2; // 0x180
	private float offsideLineP1Line; // 0x188
	private float offsideLineP2Line; // 0x18C
	public float[] longBallDist; // 0x190
	public float[] longBallForward; // 0x198
	public float[] longBallAbsPos; // 0x1A0
	public float[] longBallSideBothFlanks; // 0x1A8
	public float[] longBallSideMiddle; // 0x1B0
	public float[] longBallSideRightFlank; // 0x1B8
	public float[] longBallSideLeftFlank; // 0x1C0
	public float[] spaceBallGoalDiff; // 0x1C8
	public float[] spaceBallDiff; // 0x1D0
	public float[] spaceBallDist; // 0x1D8
	public float[] spaceBallVel; // 0x1E0
	public float[] spaceBallSideBothFlanks; // 0x1E8
	public float[] spaceBallSideMiddle; // 0x1F0
	public float[] spaceBallSideRightFlank; // 0x1F8
	public float[] spaceBallSideLeftFlank; // 0x200
	private const float DIFF_WEIGHT = 8;
	private const float DIST_WEIGHT = 1;
	private const float VEL_WEIGHT = 2;
	private const float GOAL_DIFF_WEIGHT = 1;
	private const float PLAYMAKER_MODIFIER = 20;
	private const float TARGETMAN_MODIFIER = 20;
	private const float SIDE_WEIGHT = 12.5;
	private const float PASS_ERROR_LOW = 0.2;
	private const float PASS_ERROR_HIGH = 0.5;
	private static List<cSpaceBallResult> spaceBallPlayers; // 0x0
	private const float spaceBallTimestep = 0.0666666;
	private v3d spaceBallGoalPos; // 0x208
	private readonly v3d[] spaceBallTargetOffsetsFar; // 0x210
	private readonly v3d[] spaceBallTargetOffsetsMid; // 0x218
	private readonly v3d[] spaceBallTargetOffsetsClose; // 0x220
	private v3d[] currentSpaceBallTargets; // 0x228
	private int[] spaceBallTargetDistances; // 0x230
	private readonly float[] spaceBallAttackLimits; // 0x238
	private List<v3d> celebrationPoints; // 0x240
	private float CELEBRATE_END_TIME; // 0x248
	private float CELEBRATE_START_DELAY_TIME; // 0x24C
	private float frontLineDistance; // 0x250
	private cPlayer pressuringPlayer; // 0x258
	private cTeam.CloseDownDistance closeDownAmount; // 0x260
	private const float INTERCEPT_SCALING_START = 5;
	private const float INTERCEPT_SCALING = 10;
	private int closestMarkerSearches; // 0x264
	public cPlayer targettedPassReciever; // 0x268
	private bool hasTargettedPass; // 0x270
	public float[] pullDist; // 0x278
	private bool isInPossession; // 0x280
	private float oppStartingOffsideLine; // 0x284
	private int currentVert; // 0x288
	private Vector2 formationZoneVert; // 0x28C
	private Vector2 formationZoneVertPitch; // 0x294
	private bool newZoneNeeded; // 0x29C
	private int prevZoneCount; // 0x2A0
	private float slideSeekTime; // 0x2A4

	// Properties
	public cTeam OtherTeam { get; }

	// Methods

	// RVA: 0x10A060C Offset: 0x10A060C VA: 0x10A060C
	public cTeam get_OtherTeam() { }

	// RVA: 0x10A0614 Offset: 0x10A0614 VA: 0x10A0614
	public void .ctor(string homeAway, SeFixtureInfo.SeFixtureInfoTeamData teamInfo, cSquad squad, cSoccerEngine soccerEngine) { }

	// RVA: 0x10A11A0 Offset: 0x10A11A0 VA: 0x10A11A0
	public void SetOtherTeam(cTeam opposition) { }

	// RVA: 0x10A11A8 Offset: 0x10A11A8 VA: 0x10A11A8
	public cTactics fillSETacticsFromTacticObject(cTactics tactics, TacticAction tacticinfo) { }

	// RVA: 0x10A1690 Offset: 0x10A1690 VA: 0x10A1690
	public TacticInfo fillTacticObjectFromSETactics(TacticInfo tacticinfo, cTactics tactics) { }

	// RVA: 0x10A19B8 Offset: 0x10A19B8 VA: 0x10A19B8
	public void DoLateMatchSubs(string team) { }

	// RVA: 0x10A2214 Offset: 0x10A2214 VA: 0x10A2214
	public void manageAITactics(string team, int type) { }

	// RVA: 0x10A2794 Offset: 0x10A2794 VA: 0x10A2794
	public void initState(int goalDirection) { }

	// RVA: 0x10A2F08 Offset: 0x10A2F08 VA: 0x10A2F08
	public void debugSetTactics() { }

	// RVA: 0x10A3108 Offset: 0x10A3108 VA: 0x10A3108
	public cTeamState saveState(cTeamState oldState) { }

	// RVA: 0x10A32A4 Offset: 0x10A32A4 VA: 0x10A32A4
	public void loadState(cTeamState state) { }

	// RVA: 0x10A3694 Offset: 0x10A3694 VA: 0x10A3694
	public void prepareNextState(float nextStateInterval) { }

	// RVA: 0x10A3C78 Offset: 0x10A3C78 VA: 0x10A3C78
	public int getGoalDifference() { }

	// RVA: 0x10A2A04 Offset: 0x10A2A04 VA: 0x10A2A04
	public void setGoalDirection(int goalDirection) { }

	// RVA: 0x10A3D3C Offset: 0x10A3D3C VA: 0x10A3D3C
	public void runState() { }

	// RVA: 0x10AE1E0 Offset: 0x10AE1E0 VA: 0x10AE1E0
	public List<int> getPlayersOnPitch(List<int> ignore) { }

	// RVA: 0x10AE350 Offset: 0x10AE350 VA: 0x10AE350
	public List<int> getPlayersInCircle(v3d vPos, float radius, List<int> ignore, float interval = 0) { }

	// RVA: 0x10AE570 Offset: 0x10AE570 VA: 0x10AE570
	public List<cPlayer> GetPlayersInCircle(v3d point, float radius, float interval = 0) { }

	// RVA: 0x10AE760 Offset: 0x10AE760 VA: 0x10AE760
	public int CountPlayersInCircle(v3d point, float radius, float interval = 0) { }

	// RVA: 0x10AE8F0 Offset: 0x10AE8F0 VA: 0x10AE8F0
	public List<cPlayer> GetPlayersInCircleQuick(v3d point, float radius, int posToIgnore = -1, bool startOfState = True) { }

	// RVA: 0x10AEA98 Offset: 0x10AEA98 VA: 0x10AEA98
	public cNearest GetNearestPlayerQuick(v3d point, int posToIgnore = -1, bool startOfState = True) { }

	// RVA: 0x10AEC68 Offset: 0x10AEC68 VA: 0x10AEC68
	public void changeEnds() { }

	// RVA: 0x10AECA4 Offset: 0x10AECA4 VA: 0x10AECA4
	public void formationGridToPercentage(FormationData.FormationDataFor2DPitch formationData) { }

	// RVA: 0x10AF15C Offset: 0x10AF15C VA: 0x10AF15C
	public cInterception checkInterception(v3d[] ballPoints, List<int> idxList, float timeStep, int first, float tolerance = 0, float flatTolerance = 0, List<int> ignorePlayers, float speed = 0, float interval = 0, float extraTime = 0) { }

	// RVA: 0x10AF6DC Offset: 0x10AF6DC VA: 0x10AF6DC
	public cInterception shotCheckInterception(v3d[] ballPoints, List<int> idxList, float timeStep, int first, float tolerance = 0, float flatTolerance = 0, List<int> ignorePlayers) { }

	// RVA: 0x10AF938 Offset: 0x10AF938 VA: 0x10AF938
	public cPlayResult sliderCheckInterception(v3d[] ballPoints, List<int> idxList, float timeStep, int first, float tolerance = 0) { }

	// RVA: 0x10AFAD8 Offset: 0x10AFAD8 VA: 0x10AFAD8
	public float findDestOffsideLine(v2d[] formation, v3d ballPos) { }

	// RVA: 0x10AFCE0 Offset: 0x10AFCE0 VA: 0x10AFCE0
	public float findOffsideLine(float interval = 0, float error = 0) { }

	// RVA: 0x10AFFE8 Offset: 0x10AFFE8 VA: 0x10AFFE8
	public cPlayResult checkOffsideNew(cPlayer kicker, int receiverNum, string receiverTeam, float time) { }

	// RVA: 0x10B0324 Offset: 0x10B0324 VA: 0x10B0324
	public cClosestPlayer firstToPoint(v3d vPoint, List<int> ignore, float interval = 0) { }

	// RVA: 0x10B04D0 Offset: 0x10B04D0 VA: 0x10B04D0
	public cClosestPlayer firstToPointList(v3d vPoint, List<cPlayer> include) { }

	// RVA: 0x10B05E0 Offset: 0x10B05E0 VA: 0x10B05E0
	public cPlayer block(cPlayer attacker, float time = 0) { }

	// RVA: 0x10B0854 Offset: 0x10B0854 VA: 0x10B0854
	public cClosestPlayer checkBlock(v3d vPoint, float interval) { }

	// RVA: 0x10B0A38 Offset: 0x10B0A38 VA: 0x10B0A38
	public float getUrgency() { }

	// RVA: 0x10B0B70 Offset: 0x10B0B70 VA: 0x10B0B70
	public List<cPlayer> GetPlayersBehindLine(float xpos, int goalDirection, float interval = 0) { }

	// RVA: 0x10B0D10 Offset: 0x10B0D10 VA: 0x10B0D10
	public Dictionary<string, object> longBallScore(cPlayer kicker, int kickType, float interceptTime = 100, float interval = 0) { }

	// RVA: 0x10B1A00 Offset: 0x10B1A00 VA: 0x10B1A00
	public List<cSpaceBallResult> spaceBallScore(cPlayer kicker, float threshold, cDecisionData decisionData, float interceptTime = 100, float interval = 0) { }

	// RVA: 0x10A92A4 Offset: 0x10A92A4 VA: 0x10A92A4
	public void processPlayerInControl() { }

	// RVA: 0x10B3544 Offset: 0x10B3544 VA: 0x10B3544
	public void setMatchState(cPlayResult result) { }

	// RVA: 0x10B35A4 Offset: 0x10B35A4 VA: 0x10B35A4
	public int[] returnPlayersToKickOffPositions(int speed, string teamInPlay, float[] retTime, bool notMoved = False, bool faceTheBall = False, bool dontMoveKicker = False) { }

	// RVA: 0x10B4118 Offset: 0x10B4118 VA: 0x10B4118
	public int[] getClosestPlayers(v3d vPos, List<int> playersToIgnore, Dictionary<int, v2d> posOverrides, v2d[] teamPosOverrides, float xLimit = -Infinity) { }

	// RVA: 0x10B44B4 Offset: 0x10B44B4 VA: 0x10B44B4
	public int getClosestPlayerLive(v3d vPos) { }

	// RVA: 0x10B4634 Offset: 0x10B4634 VA: 0x10B4634
	public cPlayer getKickoffTaker() { }

	// RVA: 0x10B4854 Offset: 0x10B4854 VA: 0x10B4854
	public cInterceptors getInterceptors(v3d vStart, v3d vEnd, List<cPlayer> posArray, float minRatio, float interval = 0) { }

	// RVA: 0x10B4AFC Offset: 0x10B4AFC VA: 0x10B4AFC
	public float returnPlayersToTunnel(float speed) { }

	// RVA: 0x10B4DE4 Offset: 0x10B4DE4 VA: 0x10B4DE4
	public v3d[] getPenaltyBallAndKickerPos(cPlayer kickTaker, int direction = 0) { }

	// RVA: 0x10B5174 Offset: 0x10B5174 VA: 0x10B5174
	public Dictionary<string, object> getGoalKickBallAndKickerPos() { }

	// RVA: 0x10B553C Offset: 0x10B553C VA: 0x10B553C
	public Dictionary<int, v3d> getShootoutPositions(int goalDirection) { }

	// RVA: 0x10B6050 Offset: 0x10B6050 VA: 0x10B6050
	public v3d[] getBallAndCornerPos(int[] boundaryInfo, v3d exitPos) { }

	// RVA: 0x10B620C Offset: 0x10B620C VA: 0x10B620C
	public float kickerIntercept(cPlayer kickTaker, v3d kickPos, float time) { }

	// RVA: 0x10B65F4 Offset: 0x10B65F4 VA: 0x10B65F4
	public cDeadballPlayerNum deadballPlayerSelect(cPlayer kickTaker, v3d kickPos, v3d formationPos, string type = "") { }

	// RVA: 0x10B6D2C Offset: 0x10B6D2C VA: 0x10B6D2C
	public cDeadballPlayerNum deadballReturn(v3d kickPos, v3d formationPos, string type = "") { }

	// RVA: 0x10B719C Offset: 0x10B719C VA: 0x10B719C
	public void freezeWall(v3d kickPos, bool jump = False) { }

	// RVA: 0x10B7500 Offset: 0x10B7500 VA: 0x10B7500
	public float freekickFormations(string fkType, v3d kickPos, v3d formationPos, float t) { }

	// RVA: 0x10A94B0 Offset: 0x10A94B0 VA: 0x10A94B0
	public void processFreeKick() { }

	// RVA: 0x10BADD4 Offset: 0x10BADD4 VA: 0x10BADD4
	public float formationToPenalty(cPlayer kickTaker, int playerOnBall) { }

	// RVA: 0x10B6AAC Offset: 0x10B6AAC VA: 0x10B6AAC
	public int getClosePlayer(v3d vPos, float t, List<int> ignore) { }

	// RVA: 0x10BB084 Offset: 0x10BB084 VA: 0x10BB084
	public cNearest getClosePlayer2(v3d vPos, float t, List<int> ignore) { }

	// RVA: 0x10BB224 Offset: 0x10BB224 VA: 0x10BB224
	public bool checkForInjuredPlayer() { }

	// RVA: 0x10AA758 Offset: 0x10AA758 VA: 0x10AA758
	public void processPenalty() { }

	// RVA: 0x10B9DC0 Offset: 0x10B9DC0 VA: 0x10B9DC0
	public float fixEncroachment(v3d vBallPos, float minDist, float testTime, string type = "", List<int> ignore) { }

	// RVA: 0x10BA30C Offset: 0x10BA30C VA: 0x10BA30C
	public void fixDeepDefenders(v3d kickPos, float time) { }

	// RVA: 0x10BB608 Offset: 0x10BB608 VA: 0x10BB608
	public v3d getWallOffset(v3d vKickPos) { }

	// RVA: 0x10BA848 Offset: 0x10BA848 VA: 0x10BA848
	public float buildWall(v3d vKickPos, int numPlayersInWall, List<int> wallPlayers) { }

	// RVA: 0x10BB4E8 Offset: 0x10BB4E8 VA: 0x10BB4E8
	public v3d getFreeKickLineStart(v3d kickPos) { }

	// RVA: 0x10B81B0 Offset: 0x10B81B0 VA: 0x10B81B0
	public float buildFreekickLine(v3d kickPos) { }

	// RVA: 0x10B7C40 Offset: 0x10B7C40 VA: 0x10B7C40
	public float buildFreekickCentre(v3d kickPos) { }

	// RVA: 0x10BB82C Offset: 0x10BB82C VA: 0x10BB82C
	public void runStopsToStateEnd(float stateEnd) { }

	// RVA: 0x10BB8F8 Offset: 0x10BB8F8 VA: 0x10BB8F8
	public int getShootoutTakerNum(int count) { }

	// RVA: 0x10BB9C4 Offset: 0x10BB9C4 VA: 0x10BB9C4
	public int getBestPenaltyTaker(int idx) { }

	// RVA: 0x10BB33C Offset: 0x10BB33C VA: 0x10BB33C
	public int getAvailablePenaltyTaker() { }

	// RVA: 0x10A3F5C Offset: 0x10A3F5C VA: 0x10A3F5C
	public void processCornerKick() { }

	// RVA: 0x10BB6EC Offset: 0x10BB6EC VA: 0x10BB6EC
	public v3d getFreeKickNearPost(v3d vBallPos, float yOffset, int shotDirection) { }

	// RVA: 0x10ABA08 Offset: 0x10ABA08 VA: 0x10ABA08
	public void processInjury() { }

	// RVA: 0x10AB1C8 Offset: 0x10AB1C8 VA: 0x10AB1C8
	public void processCard() { }

	// RVA: 0x10AC4C4 Offset: 0x10AC4C4 VA: 0x10AC4C4
	public void processSendingOff() { }

	// RVA: 0x10BC5E8 Offset: 0x10BC5E8 VA: 0x10BC5E8
	public v3d getFormationPos(int teamPos, v2d[] formation) { }

	// RVA: 0x10BC6E0 Offset: 0x10BC6E0 VA: 0x10BC6E0
	public v2d[] getSubOnPositions() { }

	// RVA: 0x10AC7FC Offset: 0x10AC7FC VA: 0x10AC7FC
	public void processInstructions() { }

	// RVA: 0x10BCE30 Offset: 0x10BCE30 VA: 0x10BCE30
	public void halftimeInstructions(cSquad.cPendingRes tactics) { }

	// RVA: 0x10BD030 Offset: 0x10BD030 VA: 0x10BD030
	public int getAvailableDeadBallTaker(int requestedPlayerNum, v3d kickPos, int ignoreNum) { }

	// RVA: 0x10BA5B0 Offset: 0x10BA5B0 VA: 0x10BA5B0
	public int getCornerTaker(v3d cornerPos) { }

	// RVA: 0x10BD278 Offset: 0x10BD278 VA: 0x10BD278
	public string getCornerYHighLow(v3d crossPos, float farCornerY) { }

	// RVA: 0x10BD2F4 Offset: 0x10BD2F4 VA: 0x10BD2F4
	public Dictionary<int, v3d> getCornerPreferredAttackingPositions(int takerNum, int cornerDetailsType, v3d ballPos, int goalDirection) { }

	// RVA: 0x10BD6A8 Offset: 0x10BD6A8 VA: 0x10BD6A8
	public v3d getPosFromRel(cMatchSetup.cCornerPos posDetails, v3d ballPos, int goalDirection) { }

	// RVA: 0x10BD910 Offset: 0x10BD910 VA: 0x10BD910
	public List<int> getBestAerialPlayers(bool attacking) { }

	// RVA: 0x10BDCBC Offset: 0x10BDCBC VA: 0x10BDCBC
	public Dictionary<int, v3d> getCornerPreferredDefendingPositions(int cornerDetailsType, string cornerYHighLow, Dictionary<int, v3d> preferredAttackingPositions, v3d ballPos, int goalDirection) { }

	// RVA: 0x10BB448 Offset: 0x10BB448 VA: 0x10BB448
	public bool tooCloseToDeadBall(float minDist, v3d ballPos, v3d playerPos) { }

	// RVA: 0x10BBBDC Offset: 0x10BBBDC VA: 0x10BBBDC
	public float prepareCorner(v3d exitPos, int[] boundaryInfo, cPlayer kickTaker) { }

	// RVA: 0x10B795C Offset: 0x10B795C VA: 0x10B795C
	public float wideFreeKickPositioning(v3d crossPos, float maxTimeTaken) { }

	// RVA: 0x10BE2CC Offset: 0x10BE2CC VA: 0x10BE2CC
	public int getCornerDetailsType(int engineState) { }

	// RVA: 0x10BE318 Offset: 0x10BE318 VA: 0x10BE318
	public float moveMulti(Dictionary<int, v3d> positions, float decelerate = 0) { }

	// RVA: 0x10BE4FC Offset: 0x10BE4FC VA: 0x10BE4FC
	public float moveMultiAppendHack(Dictionary<int, v3d> positions, float minDist, float maxDist, float minTime, float maxTime) { }

	// RVA: 0x10A56A4 Offset: 0x10A56A4 VA: 0x10A56A4
	public void processKeeperKick() { }

	// RVA: 0x10A44D8 Offset: 0x10A44D8 VA: 0x10A44D8
	public void processGoalKick() { }

	// RVA: 0x10A76D4 Offset: 0x10A76D4 VA: 0x10A76D4
	public void processThrowIn() { }

	// RVA: 0x10A82FC Offset: 0x10A82FC VA: 0x10A82FC
	public void processKickOff() { }

	// RVA: 0x10BE804 Offset: 0x10BE804 VA: 0x10BE804
	private float lineupPlayer(cTeam team, int playerIdx, int count, float delay) { }

	// RVA: 0x10BEBB8 Offset: 0x10BEBB8 VA: 0x10BEBB8
	private float shakeHands(cTeam team, int playerIdx, int count, float delay) { }

	// RVA: 0x10A2C10 Offset: 0x10A2C10 VA: 0x10A2C10
	public void processLineup() { }

	// RVA: 0x10BEEE0 Offset: 0x10BEEE0 VA: 0x10BEEE0
	public float celebrateGoal(Dictionary<string, object> esi, int shootoutDir = 0) { }

	// RVA: 0x10B408C Offset: 0x10B408C VA: 0x10B408C
	public v3d flipCoords(v3d coord, bool returnVector) { }

	// RVA: 0x10A2A3C Offset: 0x10A2A3C VA: 0x10A2A3C
	public void setFormation(int formationID) { }

	// RVA: 0x10C03D4 Offset: 0x10C03D4 VA: 0x10C03D4
	public v2d[] formationFlip(v2d[] formation) { }

	// RVA: 0x10C0508 Offset: 0x10C0508 VA: 0x10C0508
	public float[] getFormationEdges(v3d vPos, string teamInPlay = "", float biasMod = 0) { }

	// RVA: 0x10BCA0C Offset: 0x10BCA0C VA: 0x10BCA0C
	public v2d[] formationToPos(v3d vPos, string teamInPlay = "", float biasMod = 0) { }

	// RVA: 0x10C0C14 Offset: 0x10C0C14 VA: 0x10C0C14
	public void PopulateMissingFormationStateData() { }

	// RVA: 0x10C0E94 Offset: 0x10C0E94 VA: 0x10C0E94
	public void AttackingBackline(v3d ballPos, bool showDebug = False) { }

	// RVA: 0x10C18F4 Offset: 0x10C18F4 VA: 0x10C18F4
	public void DefendingFrontline(v3d ballPos) { }

	// RVA: 0x10C1AD8 Offset: 0x10C1AD8 VA: 0x10C1AD8
	public void DefendingBackline(v3d ballPos, bool showDebug = False) { }

	// RVA: 0x10C2728 Offset: 0x10C2728 VA: 0x10C2728
	public void AttackingFrontline(v3d ballPos) { }

	// RVA: 0x10C2960 Offset: 0x10C2960 VA: 0x10C2960
	public void AttackingWidth(v3d ballPos) { }

	// RVA: 0x10C2C5C Offset: 0x10C2C5C VA: 0x10C2C5C
	public void DefendingWidth(v3d ballPos) { }

	// RVA: 0x10C2FB8 Offset: 0x10C2FB8 VA: 0x10C2FB8
	private void BuildAttackingPlan(cFormation.cFormationParams formationParams) { }

	// RVA: 0x10C3054 Offset: 0x10C3054 VA: 0x10C3054
	private void StayOnside(v3d ballPos) { }

	// RVA: 0x10C3578 Offset: 0x10C3578 VA: 0x10C3578
	private void BuildDefensivePlan(cFormation.cFormationParams formationParams) { }

	// RVA: 0x10C3828 Offset: 0x10C3828 VA: 0x10C3828
	private cPlayer PressurePlayerOnball(v2d[] formationPositions, cFormation.FormationReport formationReport, bool useIntended, cPlayer pressuringPlayer) { }

	// RVA: 0x10C5DF4 Offset: 0x10C5DF4 VA: 0x10C5DF4
	public static v3d FirstOrderIntercept(v3d shooterPosition, v3d shooterVelocity, float shotSpeed, v3d targetPosition, v3d targetVelocity) { }

	// RVA: 0x10C5EFC Offset: 0x10C5EFC VA: 0x10C5EFC
	public static float FirstOrderInterceptTime(float shotSpeed, v3d targetRelativePosition, v3d targetRelativeVelocity) { }

	// RVA: 0x10C4500 Offset: 0x10C4500 VA: 0x10C4500
	private void StayGoalside() { }

	// RVA: 0x10C61A8 Offset: 0x10C61A8 VA: 0x10C61A8
	private cPlayer FindClosestMarkingPlayer(cPlayer playerToMark, bool firstPass) { }

	// RVA: 0x10C646C Offset: 0x10C646C VA: 0x10C646C
	private void KeepOffsideLine() { }

	// RVA: 0x10C58B8 Offset: 0x10C58B8 VA: 0x10C58B8
	private void KeeperCharge(v3d ballPos) { }

	// RVA: 0x10C6988 Offset: 0x10C6988 VA: 0x10C6988
	public void GenerateThreatLevels() { }

	// RVA: 0x10C181C Offset: 0x10C181C VA: 0x10C181C
	private void DrawFormationDebugLine(float lineX, Color colour) { }

	// RVA: 0x10C6AC4 Offset: 0x10C6AC4 VA: 0x10C6AC4
	private void DrawFormationDebugLineY(float lineY, Color colour) { }

	// RVA: 0x10C6BA0 Offset: 0x10C6BA0 VA: 0x10C6BA0
	private void DrawDefensiveFormationDebugLines(float lerpStart, float lerpEnd, float goalDir) { }

	// RVA: 0x10C6BA4 Offset: 0x10C6BA4 VA: 0x10C6BA4
	private float CalculateBackLineXPosition(float depth, bool includeGoalDirection = False, bool usingGoalAsZero = False) { }

	// RVA: 0x10C6C78 Offset: 0x10C6C78 VA: 0x10C6C78
	public void BuildDefaultFormation(bool squashDefense, v3d ballPos, string teamInPlay = "") { }

	// RVA: 0x10C799C Offset: 0x10C799C VA: 0x10C799C
	public float moveToFormation(v2d[] formation) { }

	// RVA: 0x10C7BFC Offset: 0x10C7BFC VA: 0x10C7BFC
	public cNearest firstToMark(v3d vPoint) { }

	// RVA: 0x10C7DF0 Offset: 0x10C7DF0 VA: 0x10C7DF0
	public List<cNearest> getMarkers(cPlayer attacker, v3d vPoint, bool freekick) { }

	// RVA: 0x10B88A0 Offset: 0x10B88A0 VA: 0x10B88A0
	public void markPlayers(float time, bool freekick = False) { }

	// RVA: 0x10C81CC Offset: 0x10C81CC VA: 0x10C81CC
	public void markThrowin(float time, v3d pos, int throwerNum) { }

	// RVA: 0x10C8510 Offset: 0x10C8510 VA: 0x10C8510
	public void offsideTrap() { }

	// RVA: 0x10BCB50 Offset: 0x10BCB50 VA: 0x10BCB50
	public float standstill(List<int> playersToIgnore, float randDist = 0) { }

	// RVA: 0x10C87DC Offset: 0x10C87DC VA: 0x10C87DC
	public void formationsToBallPos(cFormation.cFormationParams formationParams) { }

	// RVA: 0x10CA34C Offset: 0x10CA34C VA: 0x10CA34C
	public void updateTravel(float time) { }

	// RVA: 0x10CA7E0 Offset: 0x10CA7E0 VA: 0x10CA7E0
	public void deleteTravels() { }

	// RVA: 0x10CA680 Offset: 0x10CA680 VA: 0x10CA680
	public void updateWorkdone(float time) { }

	// RVA: 0x10B914C Offset: 0x10B914C VA: 0x10B914C
	public float formationToBallPos(v3d vBallLocation, string teamInPlay, cFormation.cFormationOptions options) { }

	// RVA: 0x10CA8D8 Offset: 0x10CA8D8 VA: 0x10CA8D8
	private v3d GetBallFormationPosition(cPlayer player, v3d ballPos, v2d formationPos, cFormation.cFormationOptions options, v3d pushPos) { }

	// RVA: 0x10CB27C Offset: 0x10CB27C VA: 0x10CB27C
	private bool IsBallOnThisPlayersSide(v2d formationPos, v3d ballPos) { }

	// RVA: 0x10CB2C4 Offset: 0x10CB2C4 VA: 0x10CB2C4
	public void UpdateFormationOffset(bool attacking) { }

	// RVA: 0x10C9D00 Offset: 0x10C9D00 VA: 0x10C9D00
	private void PlayersToFormationPositions(v3d ballPos, bool isTemporary, cFormation.cFormationOptions options) { }

	// RVA: 0x10CB730 Offset: 0x10CB730 VA: 0x10CB730
	public void CalculateTargettedPassReceiver() { }

	// RVA: 0x10CBAB4 Offset: 0x10CBAB4 VA: 0x10CBAB4
	public void CalculateStartingOffsideLine() { }

	// RVA: 0x10CBD5C Offset: 0x10CBD5C VA: 0x10CBD5C
	public void CreateFormationZoneShapes(bool attacking) { }

	// RVA: 0x10CC01C Offset: 0x10CC01C VA: 0x10CC01C
	public void CreateQuickTeamPos() { }

	// RVA: 0x10CC1C0 Offset: 0x10CC1C0 VA: 0x10CC1C0
	public void UpdateOffsetSeeds() { }

	// RVA: 0x10CA064 Offset: 0x10CA064 VA: 0x10CA064
	public void StoreStateEndPositions(bool storeBall = False) { }

	// RVA: 0x10CA218 Offset: 0x10CA218 VA: 0x10CA218
	private void RevertFormationRuns() { }

	// RVA: 0x10C9B1C Offset: 0x10C9B1C VA: 0x10C9B1C
	public void GenerateDecisionSets(bool attacking) { }

	// RVA: 0x10C9C4C Offset: 0x10C9C4C VA: 0x10C9C4C
	public void GenerateReactionTimes() { }

	// RVA: 0x10C9CDC Offset: 0x10C9CDC VA: 0x10C9CDC
	public void GenerateAdditionalFactors() { }

	// RVA: 0x10CC2E4 Offset: 0x10CC2E4 VA: 0x10CC2E4
	private void CalculateWidePlayerAttackingInfluences() { }

	// RVA: 0x10CC748 Offset: 0x10CC748 VA: 0x10CC748
	public void CalculateFormationPositionLines() { }

	// RVA: 0x10C8B74 Offset: 0x10C8B74 VA: 0x10C8B74
	public float formationToCornerBallPos(v3d vBallLocation, string teamInPlay, cFormation.cFormationOptions options) { }

	// RVA: 0x10CC888 Offset: 0x10CC888 VA: 0x10CC888
	public bool checkChargeRules(int idx) { }

	// RVA: 0x10CD124 Offset: 0x10CD124 VA: 0x10CD124
	public void checkCharge() { }

	// RVA: 0x10B6C28 Offset: 0x10B6C28 VA: 0x10B6C28
	public float scaleFormations(v3d pos, string teamInPlay, cFormation.cFormationOptions options1, cFormation.cFormationOptions options2, float maxTime) { }

	// RVA: 0x10CD650 Offset: 0x10CD650 VA: 0x10CD650
	public float scaleThrowFormations(v3d pos, string teamInPlay, int throwerNum, float maxTime, bool mark) { }

	// RVA: 0x10CD770 Offset: 0x10CD770 VA: 0x10CD770
	public void adjustRunSpeeds(float timeTaken) { }

	// RVA: 0x10A2B6C Offset: 0x10A2B6C VA: 0x10A2B6C
	public v2d[] formationToOwnHalf(v2d[] formation) { }

	// RVA: 0x10CD8F4 Offset: 0x10CD8F4 VA: 0x10CD8F4
	public v2d convertCoord(v2d coord, string from, string to) { }

	// RVA: 0x10C02AC Offset: 0x10C02AC VA: 0x10C02AC
	public v2d[] formationToMetres(v2d[] formation) { }

	// RVA: 0x10C09BC Offset: 0x10C09BC VA: 0x10C09BC
	public v2d[] formationCompress(v2d[] formation, float fromX, float toX, float fromY, float toY, bool thisTeamAttacking = False, string teamInPlay = "", float verticalBias = 0.5, float horizontalBias = 0.5) { }

	// RVA: 0x10C6D28 Offset: 0x10C6D28 VA: 0x10C6D28
	private v2d[] CompressFormation(v2d[] formation, bool thisTeamAttacking = False, string teamInPlay = "") { }

	// RVA: 0x10CD9E0 Offset: 0x10CD9E0 VA: 0x10CD9E0
	public bool allPlayersOffPitch() { }

	// RVA: 0x10CDB78 Offset: 0x10CDB78 VA: 0x10CDB78
	public cPlayer getBestSlider() { }

	// RVA: 0x10CDB80 Offset: 0x10CDB80 VA: 0x10CDB80
	public void botSlideTackle() { }

	// RVA: 0x10CE1EC Offset: 0x10CE1EC VA: 0x10CE1EC
	public void slidingTackleAction(cPlayer player, int inputPower) { }

	// RVA: 0x10CE044 Offset: 0x10CE044 VA: 0x10CE044
	public List<int> getIndependent(bool useTeamPos = False) { }

	// RVA: 0x10CE5A8 Offset: 0x10CE5A8 VA: 0x10CE5A8
	public void setDribbleCount() { }

	// RVA: 0x10CE5EC Offset: 0x10CE5EC VA: 0x10CE5EC
	public void UpdatePlayerAnimations(float time) { }

	// RVA: 0x10CE6FC Offset: 0x10CE6FC VA: 0x10CE6FC
	public void updateBrains(float time) { }

	// RVA: 0x10CE80C Offset: 0x10CE80C VA: 0x10CE80C
	public void updateRotation(float time) { }

	// RVA: 0x10CE91C Offset: 0x10CE91C VA: 0x10CE91C
	public void teamFormAddons(float chance, float score) { }

	// RVA: 0x10BA7E0 Offset: 0x10BA7E0 VA: 0x10BA7E0
	public int getKeeperNum() { }

	// RVA: 0x10CEA7C Offset: 0x10CEA7C VA: 0x10CEA7C
	public void setRunUsed() { }

	// RVA: 0x10CEB88 Offset: 0x10CEB88 VA: 0x10CEB88
	public bool IsAttacking() { }

	// RVA: 0x10CEC0C Offset: 0x10CEC0C VA: 0x10CEC0C
	public void UpdatePatience(cPlan plan, float interval) { }

	// RVA: 0x10CEFD4 Offset: 0x10CEFD4 VA: 0x10CEFD4
	public void RegenPatience(float interval) { }

	// RVA: 0x10CF070 Offset: 0x10CF070 VA: 0x10CF070
	public cPlayer GetCaptain() { }

	// RVA: 0x10CF11C Offset: 0x10CF11C VA: 0x10CF11C
	public void RemoveEndAnimations() { }

	// RVA: 0x10CF21C Offset: 0x10CF21C VA: 0x10CF21C
	private static void .cctor() { }
}

// Namespace: 
