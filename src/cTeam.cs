using System;
using System.Collections.Generic;
using UnityEngine;

public class cTeam
{
	public enum eFreeKickType
	{
		DEFENSIVE,
		OFFENSIVE
	}

	public enum eKeeperKickType
	{
		SHORT,
		MID,
		LONG
	}

	public enum eGoalKickType
	{
		SHORT,
		MID,
		LONG
	}

	private enum CloseDownDistance
	{
		NORMAL,
		CLOSE,
		TOUCH_TIGHT
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Comparison<cPlayer> _003C_003E9__170_0;

		public static Comparison<KeyValuePair<int, float>> _003C_003E9__186_0;

		public static Action _003C_003E9__202_0;

		public static Comparison<float> _003C_003E9__221_0;

		public static Comparison<float> _003C_003E9__234_0;

		public static Comparison<cNearest> _003C_003E9__244_0;

		public static Func<KeyValuePair<int, float>, float> _003C_003E9__245_0;

		public static Comparison<float> _003C_003E9__264_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CgetBestPenaltyTaker_003Eb__170_0(cPlayer x, cPlayer y)
		{
			throw null;
		}

		internal int _003CgetBestAerialPlayers_003Eb__186_0(KeyValuePair<int, float> pair1, KeyValuePair<int, float> pair2)
		{
			throw null;
		}

		internal void _003CprocessLineup_003Eb__202_0()
		{
			throw null;
		}

		internal int _003CStayOnside_003Eb__221_0(float x, float y)
		{
			throw null;
		}

		internal int _003CKeepOffsideLine_003Eb__234_0(float x, float y)
		{
			throw null;
		}

		internal int _003CgetMarkers_003Eb__244_0(cNearest x, cNearest y)
		{
			throw null;
		}

		internal float _003CmarkPlayers_003Eb__245_0(KeyValuePair<int, float> kv)
		{
			throw null;
		}

		internal int _003CCalculateStartingOffsideLine_003Eb__264_0(float x, float y)
		{
			throw null;
		}
	}

	private cTeamposInfo[] teamPosInfo;

	public float playedSafeCount;

	public float holdUpCount;

	public int slideDribbleCount;

	public float offsideError;

	public float pendingActionTime;

	public bool isBot;

	public float allowTackle;

	public float debugSubTime;

	public List<cChargeRule> chargeRules;

	public const float WALK_SPEED = 4f;

	private cSoccerEngine soccerEngine;

	public string homeAway;

	public int index;

	public int goalDirection;

	public v2d[] formationMetres;

	public cInstructions inst;

	public SeFixtureInfo.SeFixtureInfoTeamData teamInfo;

	public int formationID;

	public v2d[] formation;

	public int numStarting;

	public int numSubs;

	public int totalPlayers;

	public float offsideTrapLine;

	public float lastFreshnessUpdate;

	public Dictionary<int, cPlayer> playerCache;

	public Dictionary<int, cPlayer> players;

	public Dictionary<int, cPlayer> teamPos;

	public cPlayer[] quickTeamPos;

	public int quickTeamLength;

	public bool teamSetupChanged;

	public int charge;

	public int dirIndex;

	public cSquad squad;

	public int keeperCharging;

	public float prevFormationToX;

	public float prevFormationFromX;

	public float formationToX;

	public float formationFromX;

	public float formationBallX;

	public float prevFormationBallX;

	public float patience;

	public bool playerIsMakingRun;

	public cPlayer runMaker;

	public float runEndTime;

	public float nextRunStartTime;

	public float lastOffsideLine;

	public cTactics currentStateTactics;

	public cFormation.FormationReport formationReport;

	public cFormation.FormationLines formationLines;

	private cTeam otherTeam;

	private List<bool> runOnce;

	private List<double> randomIntervals;

	private int[] debugLineup;

	private v3d gPICQsubV3d;

	private float gPICQdist;

	private float gPICQrad2;

	private cPlayer cPICQplayer;

	private int cPICQIndex;

	private int offsideLinetotalPlayers;

	private v3d offsideLineBallPos;

	private float offsideLineLine;

	private cPlayer offsideLineplayer1;

	private cPlayer offsideLineplayer2;

	private float offsideLineP1Line;

	private float offsideLineP2Line;

	public float[] longBallDist;

	public float[] longBallForward;

	public float[] longBallAbsPos;

	public float[] longBallSideBothFlanks;

	public float[] longBallSideMiddle;

	public float[] longBallSideRightFlank;

	public float[] longBallSideLeftFlank;

	public float[] spaceBallGoalDiff;

	public float[] spaceBallDiff;

	public float[] spaceBallDist;

	public float[] spaceBallVel;

	public float[] spaceBallSideBothFlanks;

	public float[] spaceBallSideMiddle;

	public float[] spaceBallSideRightFlank;

	public float[] spaceBallSideLeftFlank;

	private const float DIFF_WEIGHT = 8f;

	private const float DIST_WEIGHT = 1f;

	private const float VEL_WEIGHT = 2f;

	private const float GOAL_DIFF_WEIGHT = 1f;

	private const float PLAYMAKER_MODIFIER = 20f;

	private const float TARGETMAN_MODIFIER = 20f;

	private const float SIDE_WEIGHT = 12.5f;

	private const float PASS_ERROR_LOW = 0.2f;

	private const float PASS_ERROR_HIGH = 0.5f;

	private static List<cSpaceBallResult> spaceBallPlayers;

	private const float spaceBallTimestep = 0.0666666f;

	private v3d spaceBallGoalPos;

	private readonly v3d[] spaceBallTargetOffsetsFar;

	private readonly v3d[] spaceBallTargetOffsetsMid;

	private readonly v3d[] spaceBallTargetOffsetsClose;

	private v3d[] currentSpaceBallTargets;

	private int[] spaceBallTargetDistances;

	private readonly float[] spaceBallAttackLimits;

	private List<v3d> celebrationPoints;

	private float CELEBRATE_END_TIME;

	private float CELEBRATE_START_DELAY_TIME;

	private float frontLineDistance;

	private cPlayer pressuringPlayer;

	private CloseDownDistance closeDownAmount;

	private const float INTERCEPT_SCALING_START = 5f;

	private const float INTERCEPT_SCALING = 10f;

	private int closestMarkerSearches;

	public cPlayer targettedPassReciever;

	private bool hasTargettedPass;

	public float[] pullDist;

	private bool isInPossession;

	private float oppStartingOffsideLine;

	private int currentVert;

	private Vector2 formationZoneVert;

	private Vector2 formationZoneVertPitch;

	private bool newZoneNeeded;

	private int prevZoneCount;

	private float slideSeekTime;

	public cTeam OtherTeam
	{
		get
		{
			throw null;
		}
	}

	public cTeam(string homeAway, SeFixtureInfo.SeFixtureInfoTeamData teamInfo, cSquad squad, cSoccerEngine soccerEngine)
	{
		throw null;
	}

	public void SetOtherTeam(cTeam opposition)
	{
		throw null;
	}

	public cTactics fillSETacticsFromTacticObject(cTactics tactics, TacticAction tacticinfo)
	{
		throw null;
	}

	public TacticInfo fillTacticObjectFromSETactics(TacticInfo tacticinfo, cTactics tactics)
	{
		throw null;
	}

	public void DoLateMatchSubs(string team)
	{
		throw null;
	}

	public void manageAITactics(string team, int type)
	{
		throw null;
	}

	public void initState(int goalDirection)
	{
		throw null;
	}

	public void debugSetTactics()
	{
		throw null;
	}

	public cTeamState saveState(cTeamState oldState = null)
	{
		throw null;
	}

	public void loadState(cTeamState state)
	{
		throw null;
	}

	public void prepareNextState(float nextStateInterval)
	{
		throw null;
	}

	public int getGoalDifference()
	{
		throw null;
	}

	public void setGoalDirection(int goalDirection)
	{
		throw null;
	}

	public void runState()
	{
		throw null;
	}

	public List<int> getPlayersOnPitch(List<int> ignore = null)
	{
		throw null;
	}

	public List<int> getPlayersInCircle(v3d vPos, float radius, List<int> ignore = null, float interval = 0f)
	{
		throw null;
	}

	public List<cPlayer> GetPlayersInCircle(v3d point, float radius, float interval = 0f)
	{
		throw null;
	}

	public int CountPlayersInCircle(v3d point, float radius, float interval = 0f)
	{
		throw null;
	}

	public List<cPlayer> GetPlayersInCircleQuick(v3d point, float radius, int posToIgnore = -1, bool startOfState = true)
	{
		throw null;
	}

	public cNearest GetNearestPlayerQuick(v3d point, int posToIgnore = -1, bool startOfState = true)
	{
		throw null;
	}

	public void changeEnds()
	{
		throw null;
	}

	public void formationGridToPercentage(FormationData.FormationDataFor2DPitch formationData)
	{
		throw null;
	}

	public cInterception checkInterception(v3d[] ballPoints, List<int> idxList, float timeStep, int first, float tolerance = 0f, float flatTolerance = 0f, List<int> ignorePlayers = null, float speed = 0f, float interval = 0f, float extraTime = 0f)
	{
		throw null;
	}

	public cInterception shotCheckInterception(v3d[] ballPoints, List<int> idxList, float timeStep, int first, float tolerance = 0f, float flatTolerance = 0f, List<int> ignorePlayers = null)
	{
		throw null;
	}

	public cPlayResult sliderCheckInterception(v3d[] ballPoints, List<int> idxList, float timeStep, int first, float tolerance = 0f)
	{
		throw null;
	}

	public float findDestOffsideLine(v2d[] formation, v3d ballPos)
	{
		throw null;
	}

	public float findOffsideLine(float interval = 0f, float error = 0f)
	{
		throw null;
	}

	public cPlayResult checkOffsideNew(cPlayer kicker, int receiverNum, string receiverTeam, float time)
	{
		throw null;
	}

	public cClosestPlayer firstToPoint(v3d vPoint, List<int> ignore = null, float interval = 0f)
	{
		throw null;
	}

	public cClosestPlayer firstToPointList(v3d vPoint, List<cPlayer> include)
	{
		throw null;
	}

	public cPlayer block(cPlayer attacker, float time = 0f)
	{
		throw null;
	}

	public cClosestPlayer checkBlock(v3d vPoint, float interval)
	{
		throw null;
	}

	public float getUrgency()
	{
		throw null;
	}

	public List<cPlayer> GetPlayersBehindLine(float xpos, int goalDirection, float interval = 0f)
	{
		throw null;
	}

	public Dictionary<string, object> longBallScore(cPlayer kicker, int kickType, float interceptTime = 100f, float interval = 0f)
	{
		throw null;
	}

	public List<cSpaceBallResult> spaceBallScore(cPlayer kicker, float threshold, cDecisionData decisionData, float interceptTime = 100f, float interval = 0f)
	{
		throw null;
	}

	public void processPlayerInControl()
	{
		throw null;
	}

	public void setMatchState(cPlayResult result)
	{
		throw null;
	}

	public int[] returnPlayersToKickOffPositions(int speed, string teamInPlay, float[] retTime = null, bool notMoved = false, bool faceTheBall = false, bool dontMoveKicker = false)
	{
		throw null;
	}

	public int[] getClosestPlayers(v3d vPos, List<int> playersToIgnore = null, Dictionary<int, v2d> posOverrides = null, v2d[] teamPosOverrides = null, float xLimit = float.NegativeInfinity)
	{
		throw null;
	}

	public int getClosestPlayerLive(v3d vPos)
	{
		throw null;
	}

	public cPlayer getKickoffTaker()
	{
		throw null;
	}

	public cInterceptors getInterceptors(v3d vStart, v3d vEnd, List<cPlayer> posArray, float minRatio, float interval = 0f)
	{
		throw null;
	}

	public float returnPlayersToTunnel(float speed)
	{
		throw null;
	}

	public v3d[] getPenaltyBallAndKickerPos(cPlayer kickTaker, int direction = 0)
	{
		throw null;
	}

	public Dictionary<string, object> getGoalKickBallAndKickerPos()
	{
		throw null;
	}

	public Dictionary<int, v3d> getShootoutPositions(int goalDirection)
	{
		throw null;
	}

	public v3d[] getBallAndCornerPos(int[] boundaryInfo, v3d exitPos)
	{
		throw null;
	}

	public float kickerIntercept(cPlayer kickTaker, v3d kickPos, float time)
	{
		throw null;
	}

	public cDeadballPlayerNum deadballPlayerSelect(cPlayer kickTaker, v3d kickPos, v3d formationPos, string type = "")
	{
		throw null;
	}

	public cDeadballPlayerNum deadballReturn(v3d kickPos, v3d formationPos, string type = "")
	{
		throw null;
	}

	public void freezeWall(v3d kickPos, bool jump = false)
	{
		throw null;
	}

	public float freekickFormations(string fkType, v3d kickPos, v3d formationPos, float t)
	{
		throw null;
	}

	public void processFreeKick()
	{
		throw null;
	}

	public float formationToPenalty(cPlayer kickTaker, int playerOnBall)
	{
		throw null;
	}

	public int getClosePlayer(v3d vPos, float t, List<int> ignore = null)
	{
		throw null;
	}

	public cNearest getClosePlayer2(v3d vPos, float t, List<int> ignore = null)
	{
		throw null;
	}

	public bool checkForInjuredPlayer()
	{
		throw null;
	}

	public void processPenalty()
	{
		throw null;
	}

	public float fixEncroachment(v3d vBallPos, float minDist, float testTime, string type = "", List<int> ignore = null)
	{
		throw null;
	}

	public void fixDeepDefenders(v3d kickPos, float time)
	{
		throw null;
	}

	public v3d getWallOffset(v3d vKickPos)
	{
		throw null;
	}

	public float buildWall(v3d vKickPos, int numPlayersInWall, List<int> wallPlayers)
	{
		throw null;
	}

	public v3d getFreeKickLineStart(v3d kickPos)
	{
		throw null;
	}

	public float buildFreekickLine(v3d kickPos)
	{
		throw null;
	}

	public float buildFreekickCentre(v3d kickPos)
	{
		throw null;
	}

	public void runStopsToStateEnd(float stateEnd)
	{
		throw null;
	}

	public int getShootoutTakerNum(int count)
	{
		throw null;
	}

	public int getBestPenaltyTaker(int idx)
	{
		throw null;
	}

	public int getAvailablePenaltyTaker()
	{
		throw null;
	}

	public void processCornerKick()
	{
		throw null;
	}

	public v3d getFreeKickNearPost(v3d vBallPos, float yOffset, int shotDirection)
	{
		throw null;
	}

	public void processInjury()
	{
		throw null;
	}

	public void processCard()
	{
		throw null;
	}

	public void processSendingOff()
	{
		throw null;
	}

	public v3d getFormationPos(int teamPos, v2d[] formation)
	{
		throw null;
	}

	public v2d[] getSubOnPositions()
	{
		throw null;
	}

	public void processInstructions()
	{
		throw null;
	}

	public void halftimeInstructions(cSquad.cPendingRes tactics)
	{
		throw null;
	}

	public int getAvailableDeadBallTaker(int requestedPlayerNum, v3d kickPos, int ignoreNum)
	{
		throw null;
	}

	public int getCornerTaker(v3d cornerPos)
	{
		throw null;
	}

	public string getCornerYHighLow(v3d crossPos, float farCornerY)
	{
		throw null;
	}

	public Dictionary<int, v3d> getCornerPreferredAttackingPositions(int takerNum, int cornerDetailsType, v3d ballPos, int goalDirection)
	{
		throw null;
	}

	public v3d getPosFromRel(cMatchSetup.cCornerPos posDetails, v3d ballPos, int goalDirection)
	{
		throw null;
	}

	public List<int> getBestAerialPlayers(bool attacking)
	{
		throw null;
	}

	public Dictionary<int, v3d> getCornerPreferredDefendingPositions(int cornerDetailsType, string cornerYHighLow, Dictionary<int, v3d> preferredAttackingPositions, v3d ballPos, int goalDirection)
	{
		throw null;
	}

	public bool tooCloseToDeadBall(float minDist, v3d ballPos, v3d playerPos)
	{
		throw null;
	}

	public float prepareCorner(v3d exitPos, int[] boundaryInfo, cPlayer kickTaker)
	{
		throw null;
	}

	public float wideFreeKickPositioning(v3d crossPos, float maxTimeTaken)
	{
		throw null;
	}

	public int getCornerDetailsType(int engineState)
	{
		throw null;
	}

	public float moveMulti(Dictionary<int, v3d> positions, float decelerate = 0f)
	{
		throw null;
	}

	public float moveMultiAppendHack(Dictionary<int, v3d> positions, float minDist, float maxDist, float minTime, float maxTime)
	{
		throw null;
	}

	public void processKeeperKick()
	{
		throw null;
	}

	public void processGoalKick()
	{
		throw null;
	}

	public void processThrowIn()
	{
		throw null;
	}

	public void processKickOff()
	{
		throw null;
	}

	private float lineupPlayer(cTeam team, int playerIdx, int count, float delay)
	{
		throw null;
	}

	private float shakeHands(cTeam team, int playerIdx, int count, float delay)
	{
		throw null;
	}

	public void processLineup()
	{
		throw null;
	}

	public float celebrateGoal(Dictionary<string, object> esi, int shootoutDir = 0)
	{
		throw null;
	}

	public v3d flipCoords(v3d coord, bool returnVector)
	{
		throw null;
	}

	public void setFormation(int formationID)
	{
		throw null;
	}

	public v2d[] formationFlip(v2d[] formation)
	{
		throw null;
	}

	public float[] getFormationEdges(v3d vPos, string teamInPlay = "", float biasMod = 0f)
	{
		throw null;
	}

	public v2d[] formationToPos(v3d vPos, string teamInPlay = "", float biasMod = 0f)
	{
		throw null;
	}

	public void PopulateMissingFormationStateData()
	{
		throw null;
	}

	public void AttackingBackline(v3d ballPos, bool showDebug = false)
	{
		throw null;
	}

	public void DefendingFrontline(v3d ballPos)
	{
		throw null;
	}

	public void DefendingBackline(v3d ballPos, bool showDebug = false)
	{
		throw null;
	}

	public void AttackingFrontline(v3d ballPos)
	{
		throw null;
	}

	public void AttackingWidth(v3d ballPos)
	{
		throw null;
	}

	public void DefendingWidth(v3d ballPos)
	{
		throw null;
	}

	private void BuildAttackingPlan(cFormation.cFormationParams formationParams)
	{
		throw null;
	}

	private void StayOnside(v3d ballPos)
	{
		throw null;
	}

	private void BuildDefensivePlan(cFormation.cFormationParams formationParams)
	{
		throw null;
	}

	private cPlayer PressurePlayerOnball(v2d[] formationPositions, cFormation.FormationReport formationReport, bool useIntended, cPlayer pressuringPlayer)
	{
		throw null;
	}

	public static v3d FirstOrderIntercept(v3d shooterPosition, v3d shooterVelocity, float shotSpeed, v3d targetPosition, v3d targetVelocity)
	{
		throw null;
	}

	public static float FirstOrderInterceptTime(float shotSpeed, v3d targetRelativePosition, v3d targetRelativeVelocity)
	{
		throw null;
	}

	private void StayGoalside()
	{
		throw null;
	}

	private cPlayer FindClosestMarkingPlayer(cPlayer playerToMark, bool firstPass)
	{
		throw null;
	}

	private void KeepOffsideLine()
	{
		throw null;
	}

	private void KeeperCharge(v3d ballPos)
	{
		throw null;
	}

	public void GenerateThreatLevels()
	{
		throw null;
	}

	private void DrawFormationDebugLine(float lineX, Color colour)
	{
		throw null;
	}

	private void DrawFormationDebugLineY(float lineY, Color colour)
	{
		throw null;
	}

	private void DrawDefensiveFormationDebugLines(float lerpStart, float lerpEnd, float goalDir)
	{
		throw null;
	}

	private float CalculateBackLineXPosition(float depth, bool includeGoalDirection = false, bool usingGoalAsZero = false)
	{
		throw null;
	}

	public void BuildDefaultFormation(bool squashDefense, v3d ballPos, string teamInPlay = "")
	{
		throw null;
	}

	public float moveToFormation(v2d[] formation)
	{
		throw null;
	}

	public cNearest firstToMark(v3d vPoint)
	{
		throw null;
	}

	public List<cNearest> getMarkers(cPlayer attacker, v3d vPoint, bool freekick)
	{
		throw null;
	}

	public void markPlayers(float time, bool freekick = false)
	{
		throw null;
	}

	public void markThrowin(float time, v3d pos, int throwerNum)
	{
		throw null;
	}

	public void offsideTrap()
	{
		throw null;
	}

	public float standstill(List<int> playersToIgnore = null, float randDist = 0f)
	{
		throw null;
	}

	public void formationsToBallPos(cFormation.cFormationParams formationParams)
	{
		throw null;
	}

	public void updateTravel(float time)
	{
		throw null;
	}

	public void deleteTravels()
	{
		throw null;
	}

	public void updateWorkdone(float time)
	{
		throw null;
	}

	public float formationToBallPos(v3d vBallLocation, string teamInPlay, cFormation.cFormationOptions options = null)
	{
		throw null;
	}

	private v3d GetBallFormationPosition(cPlayer player, v3d ballPos, v2d formationPos, cFormation.cFormationOptions options = null, v3d pushPos = null)
	{
		throw null;
	}

	private bool IsBallOnThisPlayersSide(v2d formationPos, v3d ballPos)
	{
		throw null;
	}

	public void UpdateFormationOffset(bool attacking)
	{
		throw null;
	}

	private void PlayersToFormationPositions(v3d ballPos, bool isTemporary, cFormation.cFormationOptions options = null)
	{
		throw null;
	}

	public void CalculateTargettedPassReceiver()
	{
		throw null;
	}

	public void CalculateStartingOffsideLine()
	{
		throw null;
	}

	public void CreateFormationZoneShapes(bool attacking)
	{
		throw null;
	}

	public void CreateQuickTeamPos()
	{
		throw null;
	}

	public void UpdateOffsetSeeds()
	{
		throw null;
	}

	public void StoreStateEndPositions(bool storeBall = false)
	{
		throw null;
	}

	private void RevertFormationRuns()
	{
		throw null;
	}

	public void GenerateDecisionSets(bool attacking)
	{
		throw null;
	}

	public void GenerateReactionTimes()
	{
		throw null;
	}

	public void GenerateAdditionalFactors()
	{
		throw null;
	}

	private void CalculateWidePlayerAttackingInfluences()
	{
		throw null;
	}

	public void CalculateFormationPositionLines()
	{
		throw null;
	}

	public float formationToCornerBallPos(v3d vBallLocation, string teamInPlay, cFormation.cFormationOptions options = null)
	{
		throw null;
	}

	public bool checkChargeRules(int idx)
	{
		throw null;
	}

	public void checkCharge()
	{
		throw null;
	}

	public float scaleFormations(v3d pos, string teamInPlay, cFormation.cFormationOptions options1, cFormation.cFormationOptions options2, float maxTime)
	{
		throw null;
	}

	public float scaleThrowFormations(v3d pos, string teamInPlay, int throwerNum, float maxTime, bool mark)
	{
		throw null;
	}

	public void adjustRunSpeeds(float timeTaken)
	{
		throw null;
	}

	public v2d[] formationToOwnHalf(v2d[] formation)
	{
		throw null;
	}

	public v2d convertCoord(v2d coord, string from, string to)
	{
		throw null;
	}

	public v2d[] formationToMetres(v2d[] formation)
	{
		throw null;
	}

	public v2d[] formationCompress(v2d[] formation, float fromX, float toX, float fromY, float toY, bool thisTeamAttacking = false, string teamInPlay = "", float verticalBias = 0.5f, float horizontalBias = 0.5f)
	{
		throw null;
	}

	private v2d[] CompressFormation(v2d[] formation, bool thisTeamAttacking = false, string teamInPlay = "")
	{
		throw null;
	}

	public bool allPlayersOffPitch()
	{
		throw null;
	}

	public cPlayer getBestSlider()
	{
		throw null;
	}

	public void botSlideTackle()
	{
		throw null;
	}

	public void slidingTackleAction(cPlayer player, int inputPower)
	{
		throw null;
	}

	public List<int> getIndependent(bool useTeamPos = false)
	{
		throw null;
	}

	public void setDribbleCount()
	{
		throw null;
	}

	public void UpdatePlayerAnimations(float time)
	{
		throw null;
	}

	public void updateBrains(float time)
	{
		throw null;
	}

	public void updateRotation(float time)
	{
		throw null;
	}

	public void teamFormAddons(float chance, float score)
	{
		throw null;
	}

	public int getKeeperNum()
	{
		throw null;
	}

	public void setRunUsed()
	{
		throw null;
	}

	public bool IsAttacking()
	{
		throw null;
	}

	public void UpdatePatience(cPlan plan, float interval)
	{
		throw null;
	}

	public void RegenPatience(float interval)
	{
		throw null;
	}

	public cPlayer GetCaptain()
	{
		throw null;
	}

	public void RemoveEndAnimations()
	{
		throw null;
	}

	static cTeam()
	{
		throw null;
	}
}
