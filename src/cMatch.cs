using System.Collections.Generic;
using UnityEngine;

public class cMatch
{
	public enum ESIType
	{
		PREVIOUS,
		CURRENT,
		NEXT
	}

	public class CapturedStateData
	{
		public CapturedRunData runData;

		public List<CapturedDecisionData> decisionData;

		public CapturedStateData()
		{
			throw null;
		}
	}

	public class CapturedRunData
	{
		public Gradient lineGradient;

		public List<Vector3> runPoints;

		public List<Vector3> currentRunPoints;

		public CapturedRunData()
		{
			throw null;
		}
	}

	public class CapturedDecisionData
	{
		public cPlayerDecisions decisions;

		public v3d decisionLocation;

		public CapturedDecisionData(cPlayerDecisions decisionList, v3d position)
		{
			throw null;
		}
	}

	private class GradientColour
	{
		public Color colour;

		public float time;

		public GradientColour(Color colour, float time)
		{
			throw null;
		}
	}

	public class cMatchGatheredData
	{
		public float time;

		private cMatchGatheredTeamData homeData;

		private cMatchGatheredTeamData awayData;

		public v3d ballStartPos;

		public v3d ballIntervalPos;

		public v3d ballEndPos;

		private float interval;

		public cTeam attackingTeam;

		public cMatchGatheredTeamData GetTeamData(cTeam team)
		{
			throw null;
		}

		public cMatchGatheredTeamData GetOppositionData(cTeam team)
		{
			throw null;
		}

		public void PopulateMatchData(cMatch match, float matchTime)
		{
			throw null;
		}

		public cMatchGatheredData()
		{
			throw null;
		}
	}

	public class cMatchGatheredTeamData
	{
		public cMatchGatheredTeamData otherTeamData;

		public int playersNearBall;

		public int playersAheadOfBall;

		public float formationAccuracy;

		public List<cPlayer> playersMakingRuns;

		public List<cPlayer> markedPlayers;

		public List<cPlayer> playersInSpace;

		public float offsideLineDistance;

		public float closestTeammateAtInterval;

		public float closestOppositionAtInterval;

		public float closestMidfielderDistanceToPoB;

		public cPlayer closestMidfielderToPoB;

		public cPlayer closestPlayerToPoB;

		public cMatchGatheredPlayerData[] playerData;

		private bool createdPlayerArray;

		private int i;

		private int j;

		public void ResetTeamData(cTeam team)
		{
			throw null;
		}

		public void PopulatePlayerPositions(cTeam team, float matchTime)
		{
			throw null;
		}

		public void PopulatePlayerDistances(cMatch match, cTeam team)
		{
			throw null;
		}

		public cMatchGatheredTeamData()
		{
			throw null;
		}
	}

	public class cMatchGatheredPlayerData
	{
		public v3d stateStartPos;

		public v3d stateIntervalPos;

		public v3d stateEndPos;

		public float[] distancesToOpposition;

		public float[] distancesToTeammates;

		public float threat;

		private int i;

		private float interval;

		private bool usedOnce;

		public void PopulatePlayerPositionData(cPlayer player, float matchTime)
		{
			throw null;
		}

		public void ResetPlayerData()
		{
			throw null;
		}

		public cMatchGatheredPlayerData()
		{
			throw null;
		}
	}

	public static cMatch instance;

	public static float simTime;

	public cUpdater updater;

	public List<cPerson> persons;

	public cPlayerCollision playerCollision;

	public bool debugShootoutTriggered;

	public int[] shootoutGoals;

	public int freeKickSidekick;

	public int afterGoalmouthDeadball;

	public bool afterDirectFreekick;

	public eFormationSetPiece currentSetPiece;

	public cGoal[] goals;

	public bool highlightShotLock;

	public int highlightShotLockPos;

	public string debugSpotHomeAway;

	public bool debugSpot;

	public bool debugStop;

	public bool rollback;

	public bool forceSub;

	public debugMatch debugMatchScript;

	public float debugStopTime;

	public float debugTime;

	public int[] debugPens;

	public int[] debugOwnGoals;

	public int[] debugPensOT;

	public int[] debugThrows;

	public int[] debugCatches;

	public int[] debugSaves;

	public int[] debugPost;

	public int[] debugCepts;

	public int[] debugFouls;

	public int[] debugOffsides;

	public int stateCount;

	public v3d prevBallPos;

	public List<string> randList;

	public float debugPos;

	public string debugSelectedAction;

	public bool debugManualShooting;

	public const float AHEAD_TIME = 20f;

	public const float AHEAD_TIME_QUICK_PLAY = 10f;

	public float aheadTime;

	public List<string> debugPrint;

	public cCommentary commentary;

	public bool commentaryEnabled;

	public List<int>[] pitchSectors;

	public cMinorityReport minorityReport;

	private cMatchSetup seSetup;

	public SeFixtureInfo.SeFixtureInfoData fixtureInfo;

	public float timeTaken;

	public const int NORMAL_PLAY = 0;

	public const int IN_HIGHLIGHT = 1;

	public const int IN_REPLAY = 2;

	public int highlightState;

	public string tacticsChangeSuggested;

	public cMatchStats matchStats;

	public float speedUpFactor;

	private RectTransform rt;

	private RectTransform rtH;

	public float getBallTime;

	public float ballTimeCount;

	public float[] ballTime;

	public bool halfTimeRun;

	public bool shootoutComing;

	public SeController seController;

	public float kickTime;

	public Dictionary<string, cSquad> squads;

	public float time;

	public int currentPeriod;

	public int engineState;

	public string teamInPlay;

	public int playerOnBall;

	public cPlayer playerWithBall;

	public bool currentlyPlayerWithBall;

	public Dictionary<string, cTeam> teams;

	public float[] teamAvgRatings;

	public string managedTeam;

	public cBall ball;

	public cReferee referee;

	public cLinesman[] linesmen;

	public cPhysio physio;

	public cMedic medics;

	public Dictionary<string, object> engineStateInfo;

	public int action;

	public float nextStateTime;

	public int nextEngineState;

	public Dictionary<string, object> nextEngineStateInfo;

	public string nextTeamInPlay;

	public int nextPlayerOnBall;

	public cPlan plan;

	public cPlan planNext;

	public Dictionary<string, object> preActionInfo;

	public v3d lastHoldPos;

	public int prevEngineState;

	public Dictionary<string, object> prevEngineStateInfo;

	public int prevPlayerOnBall;

	public string prevTeamInPlay;

	public int prevAction;

	public float prevStateTime;

	public int prevActionTemp;

	public int prevEngineStateTemp;

	public Dictionary<string, object> engineStateInfoTemp;

	public cPlayer kickReceiverTemp;

	public string kickoffTeam;

	public bool halfStart;

	public int domBarCounter;

	public int finished;

	public float liveMatchTime;

	public float lookAheadStateTime;

	public int liveMatchStateCount;

	public cState currentState;

	public List<cState> stateHistory;

	public List<cState> UIstateHistory;

	public List<cState> debugStateHistory;

	public List<cState> debugCompStateHistory;

	public int historyLengthCopy;

	public List<cState> stateHistoryCopy;

	public List<cState> debugStateHistoryCopy;

	public bool debugReplay;

	public cState[] stateHistoryCache;

	public int stateHistoryCacheIndex;

	public int stateHistoryCacheLength;

	public int historyLength;

	public cSoccerEngine soccerEngine;

	public v3d matchEventPosition;

	public MatchEvent lastEvent;

	public MatchEvent currentEvent;

	public MatchEvent nextEvent;

	public float stateEndDelay;

	public int penaltyGoalDirection;

	public cTeam attackers;

	public cTeam defenders;

	public bool teamIntentsCalculated;

	public cFormation.cFormationParams formationParams;

	public List<float> goalTimes;

	public List<v3d> goalPositions;

	private int liveStateIndex;

	public int homeScore;

	public int awayScore;

	public float[][] periods;

	public GameObject commBar;

	private bool quitGen;

	private bool stateMade;

	private float timeAfterGoalKick;

	private float timeAfterFreeKick;

	private bool freeKickStarted;

	private float timeAfterPenaltyKick;

	private bool penaltyStarted;

	private cMatchGatheredData currentGatheredData;

	private cMatchGatheredData[] gatheredData;

	private const float DATA_MINIMUM_INTERVAL = 0.5f;

	private const float DATA_TRIM_TIME = 60f;

	private bool populatedGatheredData;

	private int dataEntryIndex;

	private int emptyDataEntries;

	private bool foundValidData;

	private const float DATA_GATHER_IS_EMPTY = -1f;

	public int LiveStateIndex
	{
		get
		{
			throw null;
		}
	}

	public cMatchGatheredData CurrentGatheredData
	{
		get
		{
			throw null;
		}
	}

	public int GetFutureLiveStateIndex(int numberInTheFuture)
	{
		throw null;
	}

	public void initStateHistoryCache()
	{
		throw null;
	}

	public cState getDefaultState()
	{
		throw null;
	}

	public void init(cMatchSetup setup, cSoccerEngine soccerEngine)
	{
		throw null;
	}

	public void _initState()
	{
		throw null;
	}

	public Dictionary<string, object> engineStateInfoSerialize(Dictionary<string, object> engineStateInfo = null)
	{
		throw null;
	}

	public Dictionary<string, object> engineStateInfoDeserialize(Dictionary<string, object> data)
	{
		throw null;
	}

	public float debugPlayerPos(cTeam team)
	{
		throw null;
	}

	public cState saveState()
	{
		throw null;
	}

	public cState debugSaveState()
	{
		throw null;
	}

	public bool loadStateFromDebugHistory(float time)
	{
		throw null;
	}

	public void checkDeterminism(float time)
	{
		throw null;
	}

	public cState findStateInDebugCompStateHistory(float time)
	{
		throw null;
	}

	public void chopDebugHistory(float time)
	{
		throw null;
	}

	public void compareState(cState state)
	{
		throw null;
	}

	public void freeOneState()
	{
		throw null;
	}

	public void freeOneUIState()
	{
		throw null;
	}

	public void loadState(cState state)
	{
		throw null;
	}

	public void prepareNextState()
	{
		throw null;
	}

	public void runState()
	{
		throw null;
	}

	public void setSeed(int seed)
	{
		throw null;
	}

	public bool stateLoadedForTime(float time)
	{
		throw null;
	}

	public bool loadStateFromHistory(float time)
	{
		throw null;
	}

	public void chopHistory(float time)
	{
		throw null;
	}

	public void testHistory()
	{
		throw null;
	}

	public float newGenerateStatesToTime(float time)
	{
		throw null;
	}

	public float checkHighlightTime(float time)
	{
		throw null;
	}

	public bool stateLoaded(cState state)
	{
		throw null;
	}

	public float generateState()
	{
		throw null;
	}

	public cState findStateInHistory(float time)
	{
		throw null;
	}

	public int findStateIndexInHistory(float time)
	{
		throw null;
	}

	public float getNextStateTime()
	{
		throw null;
	}

	public void ClearFutureStates(float cutOffTime)
	{
		throw null;
	}

	public void CreateStateHistoryCopy()
	{
		throw null;
	}

	public void RevertDebugHistory()
	{
		throw null;
	}

	public void ResetModdedPlayerAttributes()
	{
		throw null;
	}

	public void ResetModdedTacticOptions()
	{
		throw null;
	}

	public void initEngineStats()
	{
		throw null;
	}

	public cTactics getTeamTacticsAtTime(string homeAway, float time)
	{
		throw null;
	}

	public cTactics getTeamTactics(string homeAway, bool ignorePending)
	{
		throw null;
	}

	public cSquad.cChanges setTeamTactics(cTactics tactics, string homeAway = "")
	{
		throw null;
	}

	public void initTiming()
	{
		throw null;
	}

	public void markCurrentPeriodAsEnded(float t)
	{
		throw null;
	}

	public void endCurrentPeriod(float t, bool shootout = false)
	{
		throw null;
	}

	public float simTimeToMatchTime(float t)
	{
		throw null;
	}

	public string getFreeKickType(v3d pos, cPlayer iAttrSelector, int kickDirection)
	{
		throw null;
	}

	public v3d getKickerPos(v3d vKickPos, int goalDirection, cPlayer player, float maxRunLength)
	{
		throw null;
	}

	public float getReplayStartTime()
	{
		throw null;
	}

	public float getReplayEndTime()
	{
		throw null;
	}

	public Dictionary<string, object> scoresTied(int homeScore, int awayScore, bool isLeg2, int leg1HomeScore, int leg1AwayScore)
	{
		throw null;
	}

	public Dictionary<string, object> gameEndsInThisHalf()
	{
		throw null;
	}

	public bool goodTimeToBlowWhistle()
	{
		throw null;
	}

	public void doLiveUpdates(int idx)
	{
		throw null;
	}

	public void updateDominationBar(cMatchStats matchStats)
	{
		throw null;
	}

	public void initDomBar()
	{
		throw null;
	}

	public void setDomBar(double homeDom)
	{
		throw null;
	}

	public void enableCommentary(bool trueFalse)
	{
		throw null;
	}

	public void clearPendingTactics(string homeAway)
	{
		throw null;
	}

	public string isTacticsChangeSuggested()
	{
		throw null;
	}

	public void clearSuggestedTacticsChange()
	{
		throw null;
	}

	public float update(float time, float dt)
	{
		throw null;
	}

	public void setMinorityReport(float start, float end)
	{
		throw null;
	}

	public void checkMinorityReport()
	{
		throw null;
	}

	public void adjustRunSpeeds(float timeTaken)
	{
		throw null;
	}

	public float formationsToStandstill(List<int> playersToIgnore = null, float randDist = 0f)
	{
		throw null;
	}

	public void triggerPeriodEndState()
	{
		throw null;
	}

	public bool subAllowed(int engineState)
	{
		throw null;
	}

	public bool isSubState(int engineState)
	{
		throw null;
	}

	public bool isTacticsAllowed(int engineState)
	{
		throw null;
	}

	public bool endOfHalf()
	{
		throw null;
	}

	public bool ballOutOfPlay()
	{
		throw null;
	}

	public string whoseGoal(int boundary)
	{
		throw null;
	}

	public void triggerInstructionState()
	{
		throw null;
	}

	public cPlayResult processEndOfHalf()
	{
		throw null;
	}

	public cPlayResult processOutOfPlay()
	{
		throw null;
	}

	public cPlayResult processFreeBall()
	{
		throw null;
	}

	public cPlayResult processSlidingTackle()
	{
		throw null;
	}

	public void processShootout()
	{
		throw null;
	}

	public cPlayResult processHittingPost()
	{
		throw null;
	}

	public void setController(SeController c)
	{
		throw null;
	}

	public string getCorner(v3d pos)
	{
		throw null;
	}

	public v3d clampToPitch(v3d pos, float delta = 0f)
	{
		throw null;
	}

	public v3d clampVecToPitch(v3d start, v3d end, float delta = 0f)
	{
		throw null;
	}

	public v3d clampInsideWalls(v3d pos, float delta = 0f)
	{
		throw null;
	}

	public void clampToPenaltyArea(v3d point, float delta = 0f, int goalDirection = -1)
	{
		throw null;
	}

	public void print(string str)
	{
		throw null;
	}

	public bool allPlayersOffPitch()
	{
		throw null;
	}

	public void debugGoal(string homeAway, int goalType)
	{
		throw null;
	}

	public bool IsCorner()
	{
		throw null;
	}

	public bool IsGoalkick(float deltaTime)
	{
		throw null;
	}

	public bool IsFreeKick(float deltaTime)
	{
		throw null;
	}

	public bool IsPenalty(float deltaTime)
	{
		throw null;
	}

	public bool IsThrowIn()
	{
		throw null;
	}

	private bool IsKickOff()
	{
		throw null;
	}

	public bool IsGoal()
	{
		throw null;
	}

	public bool IsCutsceneState()
	{
		throw null;
	}

	private bool IsFastForwarding()
	{
		throw null;
	}

	private void SetMatchEventPos(ESIType esiType, string esiName)
	{
		throw null;
	}

	public cPlayer[] findNearestPlayer(v3d point, float time)
	{
		throw null;
	}

	public void UpdateAllPlayerAnimations(float time)
	{
		throw null;
	}

	public void updateBrains(float time)
	{
		throw null;
	}

	public CapturedStateData CaptureStateData(cPlayer playerRef)
	{
		throw null;
	}

	public CapturedStateData CaptureStateData(cBall ball)
	{
		throw null;
	}

	public bool newPOB()
	{
		throw null;
	}

	public void removeOldSections(float time)
	{
		throw null;
	}

	public void CalculateAttackers(string teamInPlay = "")
	{
		throw null;
	}

	public void runToNewRun(float time, float nextTime)
	{
		throw null;
	}

	private cMatchGatheredData GetGatheredDataAtTime(float time)
	{
		throw null;
	}

	public cMatchGatheredData GatherMatchData(float matchTime)
	{
		throw null;
	}

	private void CheckGatheredDataIsPopulated()
	{
		throw null;
	}

	public cMatch()
	{
		throw null;
	}

	static cMatch()
	{
		throw null;
	}
}
