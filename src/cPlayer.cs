using System;
using System.Collections.Generic;
using UnityEngine;

public class cPlayer : cPerson
{
	public enum CelebrateRole
	{
		NONE,
		SCORER,
		BACKGROUND
	}

	public enum Foot
	{
		RIGHT,
		LEFT,
		BOTH
	}

	public class FormationOffsetData
	{
		public formationActions formationAction;

		public cPlayer formationActionTargetPlayer;

		public v3d runDestination;

		public float markingDistanceScore;

		public Tactics.PosPriority markingPriority;

		public List<FormationMarking> markingOptions;

		public bool secondaryMarker;

		public bool IsSet
		{
			get
			{
				throw null;
			}
		}

		public bool HasTargetPlayer
		{
			get
			{
				throw null;
			}
		}

		public void Clear()
		{
			throw null;
		}

		public FormationOffsetData()
		{
			throw null;
		}
	}

	public class FormationMarking
	{
		public cPlayer player;

		public float distanceToRun;

		public float distanceToFormation;

		public float distanceToStart;

		public Tactics.PosPriority priority;

		public FormationMarking(cPlayer player, float distanceToRun, float distanceToFormation, float distanceToStart, Tactics.PosPriority priority)
		{
			throw null;
		}
	}

	public enum MarkingType
	{
		NONE,
		LOOSE,
		TIGHT
	}

	public class cOpponent
	{
		public v3d pos;

		public float angle;

		public int playerNum;

		public cOpponent(v3d pos, float angle, int playerNum)
		{
			throw null;
		}
	}

	public new enum RotationMethod
	{
		VELOCITY,
		BALL,
		POINT,
		PLAYER,
		REFEREE,
		TARGET,
		GOAL
	}

	public new class RotationData
	{
		public RotationMethod method;

		public cPlayer facingPlayer;

		public v3d point;

		public bool yourGoal;

		public RotationData()
		{
			throw null;
		}

		public RotationData(RotationData copy)
		{
			throw null;
		}
	}

	private enum roul
	{
		CHOP,
		SLIDE,
		CUT_OFF,
		BARGE
	}

	public class cTackleRes
	{
		public cPlayer winner;

		public cPlayer loser;

		public cTackleRes()
		{
			throw null;
		}
	}

	public class cShotAimRes
	{
		public v3d pos;

		public float speed;

		public int shotType;

		public v3d aimPos;

		public float errorH;

		public float errorV;

		public float pressure;

		public cShotAimRes()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Comparison<cOpponent> _003C_003E9__279_0;

		public static Comparison<float> _003C_003E9__280_0;

		public static Comparison<cNearest> _003C_003E9__304_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CfindBestDribbleOld_003Eb__279_0(cOpponent x, cOpponent y)
		{
			throw null;
		}

		internal int _003CfindBestControl_003Eb__280_0(float x, float y)
		{
			throw null;
		}

		internal int _003CgetBackPassScore_003Eb__304_0(cNearest x, cNearest y)
		{
			throw null;
		}
	}

	private cDecisionResult bestDecisionResult;

	private cDecisionResult currentDecisionResult;

	private v3d[] peelRunOffsets;

	private v3d[] forwardRunOffsets;

	private static readonly v3d[] showForBallOffsets;

	private const float showForPassExcludeDistance = 0f;

	private const float showForPassMaxDistance = 30f;

	private const float showForPassDeteriorateStart = 18f;

	private v3d[] overlappingRunOffsets;

	private v3d[] midfieldForwardRunOffsets;

	private v3d[] midfieldBackwardRunOffsets;

	private const float MIDFIELD_MAX_VARIANCE = 6f;

	private v3d boxRunBallRelativePosition;

	private bool supportPitchPositionsPopulated;

	private v3d[] supportPitchPositions;

	private static readonly v3d[] supportPlayerOffsets;

	private const float supportMidfieldSearchDistance = 35f;

	private const float supportGeneralSearchDistance = 25f;

	private const float supportExcludeDistance = 18f;

	public cForm form;

	public cConfidence confidence;

	public Foot spotKickFoot;

	private v3d genPos;

	private v3d genVel;

	private const float maxHeightFoot = 0.4f;

	private const float maxHeightKnee = 0.9f;

	private const float maxHeightChest = 1.6f;

	public float fatigue;

	public cTravel travel;

	public float distance;

	public int blockerNum;

	public formPlayerTypes type;

	public float freshness;

	public float workDone;

	public float energy;

	public SeFixtureInfo.SeFixtureInfoTeamData teamInfo;

	public cTeam team;

	public int playerNum;

	public int teamPos;

	public int quickTeamPos;

	public cRange tempPassType;

	public cPlayerDecisions playerDecisions;

	public cPlayerDecisions onBallPlayerDecisions;

	public cPlayerDecisions attackingPlayerDecisions;

	public cPlayerDecisions defendingPlayerDecisions;

	public bool makeNewDecision;

	public eDecisionSet prevDecisionSet;

	public cPlayerActions playerActions;

	public v3d stateEndPosition;

	public float startTime;

	public bool showNameOverride;

	public bool subStarted;

	public SeFixtureInfo.SePlayerInfo playerSetup;

	public SeFixtureInfo.SePlayerInfo attributes;

	public cSoccerEngine soccerEngine;

	public SeController.PlayerVisuals currentVisual;

	private int currentActionHash;

	private int prevActionHash;

	public cPlayerAnimation currentPlayerAction;

	public cPlayerAnimation prevPlayerAction;

	public bool prevPlayingAction;

	public bool currPlayingAction;

	public float prevActionNrmTime;

	public float currActionNrmTime;

	public float prevActionLayerWeight;

	public float currActionLayerWeight;

	private float lastPlaybackSpeed;

	private float lastSpeed;

	private float lastStrafe;

	private float lastBalanceX;

	private float lastBalanceY;

	public List<cPlayerAnimation> animationList;

	public CelebrateRole celebrationRole;

	public bool isFacingScorer;

	public bool isUpset;

	public bool isClapping;

	public bool isFouled;

	public bool isInjured;

	public bool isHoldingBall;

	public bool isPassing;

	public bool isReleasingBall;

	public bool isSentOff;

	public bool isReadyToAct;

	public bool isDiving;

	public bool isSliding;

	public bool isJumping;

	public bool isInWall;

	public bool isIKOff;

	public bool hitGroundAfterDive;

	public float lockAngle;

	public bool isCloseToBall;

	public bool hasAnimatedLookDirection;

	public v3d passPos;

	public v3d savePos;

	public Vector3 velocityThisFrame;

	public Vector3 velocityLastFrame;

	public v3d currentPitchPos;

	public v3d actionPitchPos;

	public v3d prevActionPitchPos;

	public cPlayer closestOpposition;

	public float distanceToClosestOppositon;

	public float distanceToBall;

	private Vector3 posLastFrame;

	private Vector3 posThisFrame;

	private Vector3 pivotOffset;

	private bool offsettingY;

	private float playerSpeed;

	private Vector3 playerVelocityVector;

	private Vector3 currPlayerVelocityVector;

	private float playerRotationY;

	private float prevPlayerRotationY;

	private float playerCurrentRotationY;

	private float playerRotationYChange;

	private float playerRotationYSmoothing;

	private float playBackTarget;

	private float speedTarget;

	private Vector3 playerVelocityVectorChange;

	public float playerVelocitySmoothing;

	private Vector3 currPlayerBalanceVector;

	private Vector3 playerBalanceVectorChange;

	public float playerBalanceSmoothing;

	private float playerRotation;

	public float celebrationLayerWeight;

	private float smoothAmountRotation;

	private float smoothAmountSpeed;

	private float rotationDiff;

	public float timeToLookAtTarget;

	public v3d lookAtTarget;

	public bool lookingAtTarget;

	public cPlayerAnimation lastAnimPlayed;

	public float animAmountToSkip;

	public bool onPitch;

	public bool isSetActive;

	private Vector3 localRot;

	private bool standOff;

	public float overrideTimeScale;

	public Foot preferredFoot;

	private const float DIVE_PREPARE_TIME = 0.316f;

	private const float DIVE_AIRBORNE_TIME = 0.5f;

	private const float DIVE_CONTACT_TIME = 0.35f;

	private const float DIVE_STOP_TIME = 0.25f;

	private const float DIVE_GET_UP_TIME = 0.25f;

	public v3d formationPosition;

	public v3d formationPitchPos;

	public v3d formationPosBaseShape;

	public v3d formationPos;

	public cFormation.cFormationOptions formationOptions;

	public float formationReactionTime;

	public bool formationPosChanged;

	public bool willMakeFormationRun;

	public bool makingIndependentRun;

	public float formationRunSpeed;

	public v2d prevFormationNoise;

	public v2d formationNoise;

	public List<Vector2> formationZone;

	public List<Vector2> formationEditorZone;

	public Mesh formationZoneMesh;

	public float formationSpeed;

	public float formationDist;

	public float startThreat;

	public float endThreat;

	public float threat;

	public v3d zoneRunPos;

	public float zoneRunDistance;

	public float wideAttackingInfluence;

	public const int TOTAL_NOISE_VALUES = 13;

	public float[] formationNoiseValues;

	public float noiseSeedUpdateTime;

	public FormationOffsetData currentFormationData;

	public MarkingType markingRequirement;

	public Tactics.TacticalPos currentTacticalPos;

	private int cIOOTTPindex;

	public Tactics.PlayerRoles currentTacticalRole;

	public v3d lastFormationFromBallPos;

	public float testAngle;

	private float eventInterval;

	private cInterceptPointGenResult genResult;

	private v3d energyStartPos;

	private v3d energyEndPos;

	private float energyStateDistance;

	private float energySpeedFactor;

	private float energyTimeFactor;

	private bool energyRegenerating;

	private float energyDelta;

	private const float minEnergyJogThreshold = 0.85f;

	private const float maxEnergyJogThreshold = 0.5f;

	private const float minEnergyWalkThreshold = 0.6f;

	private const float maxEnergyWalkThreshold = 0.3f;

	private const float minEnergySprintThreshold = 1f;

	private const float maxEnergySprintThreshold = 0.9f;

	private const float zeroStaminaRegenTime = 5f;

	private const float maxStaminaRegenTime = 3f;

	private const float zeroStaminaDeplateTime = 7f;

	private const float maxStaminaDeplateTime = 10f;

	private float energyJogThreshold;

	private float maximumAccel;

	private const float MIN_ACCEL = 8.5f;

	private const float MAX_ACCEL = 10f;

	private const float MIN_ACCEL_FITNESS_MUL = 0.9f;

	private const float KEEPER_MIN_ACCEL_FITNESS_MUL = 0.97f;

	private float maximumSpeed;

	private const float MIN_SPEED = 7f;

	private const float MAX_SPEED = 9f;

	private const float MIN_SPEED_FITNESS_MUL = 0.82f;

	private const float KEEPER_MIN_SPEED_FITNESS_MUL = 0.97f;

	private int animationIndex;

	public int cccount;

	public float[] dribbleOpponentDist;

	public float[] passDistShort;

	public float[] passDistMixed;

	public float[] passDistDirect;

	public float[] passSideBothFlanks;

	public float[] passSideMiddle;

	public float[] passSideRightFlank;

	public float[] passSideLeftFlank;

	public float[] upfieldShort;

	public float[] downfieldShort;

	public float[] upfieldMixed;

	public float[] downfieldMixed;

	private const float BACKPASS_MAX_SPACE = 10f;

	private float[] backpassDist;

	private float[] backpassSpace;

	private float passGroundFriction;

	private float closestOppDist;

	public new RotationData currRotationData;

	public new RotationData prevRotationData;

	private bool gotRotationFromVel;

	private float rotation;

	public v3d targetRotv3d;

	private float rotationDuration;

	private float turnAmount;

	private bool turnRight;

	private bool turningToFacePassTarget;

	private float verticalOffset;

	private Vector3 lastPivotPos;

	private Vector3 currPivotPos;

	private float goalkeeperReadinessTarget;

	private float goalkeeperReadiness;

	private float goalkeeperReadinessSmoothing;

	private Vector2 ball2DPos;

	private float newLayerWeight;

	private AnimatorTransitionInfo animTransition;

	private AnimatorStateInfo currAnimState;

	private AnimatorStateInfo nextAnimState;

	private bool currStateIsOff;

	private bool nextStateIsOff;

	private float currentTimescale;

	private v3d lookTargetPos;

	private Vector3 lookTargetVector;

	private float currentStrafe;

	private float turnWeight;

	private v3d postCollisionPosThisFrame;

	private float[][] layerValues;

	private AnimatorStateInfo stateInfoBase;

	private AnimatorStateInfo stateInfoPass1;

	private AnimatorStateInfo stateInfoPass2;

	private AnimatorStateInfo stateInfoThrow;

	private AnimatorStateInfo stateInfoLowerBody;

	private v3d lastActionPoint;

	private v3d lastPrevActionPoint;

	private v3d lastPitchPos;

	private v3d lastActionPitchPos;

	private float speedNow;

	private tackleTypes[] roulTypes;

	private cPlayerAnimation ballInteractionAnimation;

	private int roleValue;

	private v3d debugDivePos;

	private float animDelay;

	private cPlayerAnimation anim;

	private PlayerAnimationData.ClipData currentClipData;

	private PlayerAnimationData.ClipData prevClipData;

	private int currAnimationIndex;

	private int prevAnimationIndex;

	private float clipLength;

	private float prevClipLength;

	private float targetLayerWeight;

	private float prevTargetLayerWeight;

	private float animPow;

	private float highestWeight;

	public bool windUpToAnimation;

	private const float STATE_LIFETIME = 35f;

	private float threatLevel;

	private float wideThreat;

	private float threatStartX;

	private const float wideEdgeEnd = 20.15f;

	private const float wideEdgeStart = 25.15f;

	private v3d threatRelativePos;

	private v2d randomCirclePoint;

	private float randomCircleA;

	private float randomCircleR;

	public bool StandOff
	{
		get
		{
			throw null;
		}
	}

	public bool UsingLeftFoot
	{
		get
		{
			throw null;
		}
	}

	public void SelectOffBallDecision(float interval)
	{
		throw null;
	}

	private void SelectAttackingPlan(float interval)
	{
		throw null;
	}

	private void SelectDefendingPlan(float interval)
	{
		throw null;
	}

	private void GetFollowFormationScore(bool attacking)
	{
		throw null;
	}

	private void GetPeelAwayScore(float interval)
	{
		throw null;
	}

	private void GetBetweenLinesScore(float interval)
	{
		throw null;
	}

	private void GetShowForPassScore(float interval)
	{
		throw null;
	}

	private void GetOverlappingRunScore(float interval)
	{
		throw null;
	}

	private void GetMidfieldRunScore(float interval)
	{
		throw null;
	}

	private bool HasRoleValidForIntoBoxRun()
	{
		throw null;
	}

	private void GetRunIntoBoxScore(float interval)
	{
		throw null;
	}

	private void GetSupportScore(float interval)
	{
		throw null;
	}

	private void GetDrawDefenderScore()
	{
		throw null;
	}

	private void GetCoverRunnerPositionScore()
	{
		throw null;
	}

	private void GetOneTwoScore()
	{
		throw null;
	}

	private void GetShieldDefenderScore()
	{
		throw null;
	}

	private void GetMarkPlayerScore()
	{
		throw null;
	}

	public void DetermineMarkingPriority(float interval)
	{
		throw null;
	}

	public static Foot GetPreferredFoot(string footData)
	{
		throw null;
	}

	public bool CurrentlyIsOneOfTheseTacticalPos(Tactics.TacticalPos[] positions)
	{
		throw null;
	}

	public bool CurrentlyIsTacticalPos(Tactics.TacticalPos position)
	{
		throw null;
	}

	public cPlayer(cTeam team, SeFixtureInfo.SeFixtureInfoTeamData teamInfo, int playerNum, cSoccerEngine soccerEngine)
	{
		throw null;
	}

	public override void update(float liveTime, cPersonEvent ev)
	{
		throw null;
	}

	public void initState()
	{
		throw null;
	}

	public float equalise(float attr, float bias = 0.5f, float origin = 0.5f)
	{
		throw null;
	}

	public formPlayerTypes getPlayerType()
	{
		throw null;
	}

	public float interceptPointList(List<int> idxList, v3d[] posList, int last, float timeStep, float tolerance, float flatTolerance, float speed = 0f, float interval = 0f, float extraTime = 0f)
	{
		throw null;
	}

	public cPlayResult sliderInterceptPointList(List<int> idxList, v3d[] posList, int first, float timeStep, float tolerance, float speed = 0f)
	{
		throw null;
	}

	public float interceptPointDive(v3d ballPos, float t, float tolerance)
	{
		throw null;
	}

	public cInterceptPointGenResult interceptPointGen(p3d projectile, List<cPlayer> players, float timeStep, float tolerance, bool[] canHeader, string pruneUp = "", bool controlling = false, float interval = 0f, float extraTime = 0f)
	{
		throw null;
	}

	public cInterceptPointGenSingleResult interceptPointGenSingle(p3d projectile, float timeStep, float tolerance = 0f, bool pruneUp = false, float interval = 0f, float extraTime = 0f)
	{
		throw null;
	}

	public float getInterceptPointTime(v3d vPoint, float interval = 0f)
	{
		throw null;
	}

	public float receiveBallTime(v3d ballPos, float minSpeed, float maxSpeed, float interval = 0f)
	{
		throw null;
	}

	public v3d receiveBallPos(v3d ballPos, float minSpeed, float maxSpeed, float interval = 0f)
	{
		throw null;
	}

	public string indexToName(int index, bool isKeeper)
	{
		throw null;
	}

	public float skewAttribute(float attr, float skew)
	{
		throw null;
	}

	public void calcFreshness()
	{
		throw null;
	}

	public void updateWorkdone(float timeTaken)
	{
		throw null;
	}

	public void UpdateEnergy(float timeTaken)
	{
		throw null;
	}

	public void injuryFreshness(float amount)
	{
		throw null;
	}

	public float fitnessToFreshness(float fitness)
	{
		throw null;
	}

	public float getFitness()
	{
		throw null;
	}

	public float maxAccel()
	{
		throw null;
	}

	public float maxSpeed(bool useEnergy = true)
	{
		throw null;
	}

	public float getSlowDribbleSpeed()
	{
		throw null;
	}

	public float dribbleKickLength()
	{
		throw null;
	}

	public float dribbleError()
	{
		throw null;
	}

	public float GetReactionTime()
	{
		throw null;
	}

	public cPlayerState saveState(cPlayerState oldState)
	{
		throw null;
	}

	public void loadState(cPlayerState state)
	{
		throw null;
	}

	public void prepareNextState(float nextStateInterval, int teamPos)
	{
		throw null;
	}

	public cPlayerAnimation GetAnimationAtTime(float interval = 0f)
	{
		throw null;
	}

	public v3d GetActionPosition(cPlayerAnimation action, float nrmTime)
	{
		throw null;
	}

	public float ratePlayerForRole(string role)
	{
		throw null;
	}

	public cPlayResult freeKick(string type, Dictionary<string, object> options = null)
	{
		throw null;
	}

	public v3d getVecToGoal(float interval = 0f)
	{
		throw null;
	}

	public cPlan debugSpotKicks()
	{
		throw null;
	}

	public Dictionary<string, object> selectAction(int specialShotType, List<int> ignore = null)
	{
		throw null;
	}

	public cPlan selectPlan(int specialShotType, float interval, List<int> ignore = null)
	{
		throw null;
	}

	public cPlayResult selectKeeperAction()
	{
		throw null;
	}

	public v3d findBestDribble(ref float dribbleScore, ref int dtype, bool creativity = false, float interval = 0f)
	{
		throw null;
	}

	public v3d findBestDribbleOld(ref float dribbleScore, bool creativity = false, float interval = 0f)
	{
		throw null;
	}

	public v3d findBestControl(float interval = 0f)
	{
		throw null;
	}

	public float getMaxPassSpeed()
	{
		throw null;
	}

	public p3d calcKick(v3d target, cRange speedRange, float launchAngle = (float)Math.PI / 6f, v3d curl = null, float friction = 0.2f, float airFriction = 0.1f, bool stayFlat = false, float interval = 0f, v3d startPos = null)
	{
		throw null;
	}

	public p3d calcKickFromAngle(float angle, v3d start, v3d end, float gravity = 9.81f, v3d curl = null, float interval = 0f)
	{
		throw null;
	}

	public p3d calcFreeBall(v3d velocity, float gravity = 9.81f, v3d curl = null, float interval = 0f, v3d startPos = null)
	{
		throw null;
	}

	public bool passGoesThroughBox(v3d ourGoal, v3d passStart, v3d passDest)
	{
		throw null;
	}

	public void getBestPassScore(cDecisionResult decisionResult, ref float highScore, bool allowTurn = true, int specialType = 1, float interceptTime = 100f, float interval = 0f)
	{
		throw null;
	}

	public void offsetHeightFix(cFootTurnRes footTurn, v3d point)
	{
		throw null;
	}

	public void getBackPassScore(cDecisionResult decisionResult, bool inRange, ref float highScore, float interceptTime = 100f, float interval = 0f)
	{
		throw null;
	}

	public cPlayerPos getBestThrowScore()
	{
		throw null;
	}

	public List<cPlayer> getPlayersInRect(int goalDirection, v3d pos, float lowX, float highX, float lowY, float highY, float interval = 0f)
	{
		throw null;
	}

	public v3d getCrossCurl(v3d passPos, float interval = 0f)
	{
		throw null;
	}

	public Dictionary<string, object> crossBall(float xoffset, cDecisionData decisionData = null, float interval = 0f)
	{
		throw null;
	}

	public Dictionary<string, object> controlClearance()
	{
		throw null;
	}

	public void getLongBallScore(cDecisionResult decisionResult, int shotType, ref float highScore, float interceptTime = 100f, float interval = 0f)
	{
		throw null;
	}

	public void getSpaceBallScore(cDecisionResult decisionResult, ref float highScore, float interceptTime = 100f, float interval = 0f)
	{
		throw null;
	}

	public bool getHoldBallScore(cDecisionResult decisionResult, ref float highScore, float interval = 0f)
	{
		throw null;
	}

	public void getStandoffScore(cDecisionResult decisionResult, bool inRange, ref float highScore, float interval = 0f)
	{
		throw null;
	}

	public void fallOver()
	{
		throw null;
	}

	public bool isOnGround(float interval = 0f)
	{
		throw null;
	}

	public void getKeeperActionScore(cDecisionResult decisionResult, bool preselect, float interval = 0f)
	{
		throw null;
	}

	public v3d getPunchVelocity()
	{
		throw null;
	}

	public Dictionary<string, object> createDeadBallEngineStateInfo(cCollisionInfo collInfo)
	{
		throw null;
	}

	public float formationsToPos(v3d pos, string teamInPlay, cFormation.cFormationOptions options)
	{
		throw null;
	}

	public void clampToPenaltyArea(v3d point, float delta)
	{
		throw null;
	}

	public cPlayResult keeperPunchBall(Dictionary<string, object> info)
	{
		throw null;
	}

	public cPlayResult keeperCatchBall(bool jumpingCatch, int goalDir = 0, bool deflect = false)
	{
		throw null;
	}

	public cPlayResult keeperDeflectBall(float controlTotal, int goalDir = 0)
	{
		throw null;
	}

	public cPlayResult processKeeperMakingSave(bool shootout, int goalDir = 0)
	{
		throw null;
	}

	public float keeperDive(v3d startPos, v3d target, float time, int goalDirection, v3d diveVector, bool penalty = false)
	{
		throw null;
	}

	public float checkShoot(int specialType, cDecisionData decisionData, float interval = 0f)
	{
		throw null;
	}

	public float getShotAngle(float distToGoal, v3d shotVec)
	{
		throw null;
	}

	public float oldGetRotation(float time)
	{
		throw null;
	}

	public float getRotationToFaceTarget(v3d target, float time, bool updateRotType = true)
	{
		throw null;
	}

	public float getRotationToFaceReferee(float time)
	{
		throw null;
	}

	public float getRotationToFaceGoal(bool yourGoal)
	{
		throw null;
	}

	public float getRotationToFacePoint(v3d pointToFace, float time)
	{
		throw null;
	}

	public void updateRotation(float interval)
	{
		throw null;
	}

	public void UpdateSpeedAndRotation(float liveTime)
	{
		throw null;
	}

	private float GetPlayerCurrentSpeed()
	{
		throw null;
	}

	public cShotAimRes selectFreekickAim(v3d ballPos, float goalDirection)
	{
		throw null;
	}

	public cPlayResult shoot(Dictionary<string, object> options)
	{
		throw null;
	}

	public bool checkDive(cPlayer kicker, cCollisionInfo collInfo, cPlayResult result, int goalDirection, v3d shotTarget, List<int> idxList = null, float timeStep = 0.0333333f, bool penalty = false, bool shotOnTarget = true)
	{
		throw null;
	}

	public cPlayResult dribble(Dictionary<string, object> info)
	{
		throw null;
	}

	public tackleTypes getTackleType(cInterception intercept, v3d ballPos, float interval)
	{
		throw null;
	}

	public void createFoulCheck(cPlayer player, cPlayer interceptPlayer, tackleTypes type, Dictionary<string, object> engineStateInfo)
	{
		throw null;
	}

	public Dictionary<string, object> checkTackle(cDecisionResult decisionResult, float interval = 0f)
	{
		throw null;
	}

	public Dictionary<string, object> checkBallControl(cDecisionResult decisionResult, float interval = 0f)
	{
		throw null;
	}

	public Dictionary<string, object> controlHeader(float relSpeed, float interval = 0f)
	{
		throw null;
	}

	public cPlayResult turnToAngle(Dictionary<string, object> info)
	{
		throw null;
	}

	public cPlayResult control(Dictionary<string, object> info)
	{
		throw null;
	}

	private PlayerAnimation ChooseBetweenHighKickAndChest(float time)
	{
		throw null;
	}

	private PlayerAnimation GetTacklerAnim()
	{
		throw null;
	}

	private PlayerAnimation GetTackledAnim()
	{
		throw null;
	}

	private PlayerAnimation GetFoulAnim()
	{
		throw null;
	}

	public PlayerAnimation GetControlAnimation(ref bool needsAnimation, float contactTime)
	{
		throw null;
	}

	public void PlayControlAnimation(float contactTime)
	{
		throw null;
	}

	public cPlayResult tackle(Dictionary<string, object> info)
	{
		throw null;
	}

	public cPlayResult pass(Dictionary<string, object> info)
	{
		throw null;
	}

	public cPlayResult spaceBallAlongGround(Dictionary<string, object> info)
	{
		throw null;
	}

	public cTackleRes tackle(cPlayer interceptPlayer, cPlayer opposingPlayer, v3d tacklePos, float timeOffset)
	{
		throw null;
	}

	public cPlayResult interceptFreeBallNew(p3d projectile, float timeStep = 0.0333333f, string pruneUp = "", bool challenge = true, bool block = true, List<cPlayer> ignore = null, bool throwin = false, bool dive = false, bool backPass = false, bool controlling = false)
	{
		throw null;
	}

	public void interceptRotate(v3d ballStartPos, v3d ballEndPos, float arrivalTime)
	{
		throw null;
	}

	public cPlayResult checkFoul(cFoul foul)
	{
		throw null;
	}

	public cPlayResult checkDelayedEvents()
	{
		throw null;
	}

	public void pause(float time, indyTypes type = indyTypes.PASSING)
	{
		throw null;
	}

	public cPlayResult orchestrate()
	{
		throw null;
	}

	public void endPlan()
	{
		throw null;
	}

	public void runPlan(cPlan plan, Dictionary<string, object> actionInfo, float interval)
	{
		throw null;
	}

	public void lineUpForKick(cFootTurnRes footTurn, float interval)
	{
		throw null;
	}

	public void longKickPlan(cPlan plan, Dictionary<string, object> actionInfo, subPlan intent, float interval)
	{
		throw null;
	}

	public void passPlan(cPlan plan, Dictionary<string, object> actionInfo, subPlan intent, float interval)
	{
		throw null;
	}

	public void dribblePlan(cPlan plan, Dictionary<string, object> actionInfo, subPlan intent, float interval)
	{
		throw null;
	}

	public void shootPlan(cPlan plan, Dictionary<string, object> actionInfo, subPlan intent, float interval)
	{
		throw null;
	}

	public Foot chooseFoot(v3d ballPos, v3d kickTarget, float interval)
	{
		throw null;
	}

	public v3d getOffsetFromBall(float angle, Foot foot, PlayerAnimation anim, float turnTime, bool animate = true)
	{
		throw null;
	}

	public cPlayResult longBall(Dictionary<string, object> info)
	{
		throw null;
	}

	public cPlayResult longKick(v3d vTarget, float angle = -1f, float radius = 0f, string pruneUp = "", List<cPlayer> ignorePlayers = null, v3d curl = null, bool clampWidth = false, float distLimit = 1000f, bool throwin = false)
	{
		throw null;
	}

	public cPlayResult holdBall(Dictionary<string, object> info)
	{
		throw null;
	}

	public cPlayResult standoff(Dictionary<string, object> info)
	{
		throw null;
	}

	public v3d blockPos(v3d vPoint, float dist = 2.5f)
	{
		throw null;
	}

	public int selectShotType(float interval = 0f)
	{
		throw null;
	}

	public bool inControl()
	{
		throw null;
	}

	public cShotAimRes getShotAim(int goalDirection, v3d vToGoal, float distToGoal, int shotType, float interval = 0f)
	{
		throw null;
	}

	public cShotAimRes selectShotAim(int goalDirection, v3d vToGoal, float distToGoal, int shotType, int specialType, bool shootout = false)
	{
		throw null;
	}

	public int selectShotSide(cInterceptors centreBlockers, cInterceptors lPostBlockers, cInterceptors rPostBlockers)
	{
		throw null;
	}

	public SeFixtureInfo.SePlayerInfo getCurrentAttributes()
	{
		throw null;
	}

	public void getShotScore(cDecisionResult decisionResult, bool inRange, int specialShotType, ref float highScore, float interceptTime, float interval = 0f)
	{
		throw null;
	}

	public bool getDribbleScore(cDecisionResult decisionResult, bool inRange, v3d vToGoal, ref float highScore, float interval = 0f)
	{
		throw null;
	}

	public Dictionary<string, object> checkForInjury(cInjuryProps injAttrs, cPlayer tackledPlayer, cPlayer interceptPlayer)
	{
		throw null;
	}

	public bool inShootingRange(v3d vPos, v3d vGoal)
	{
		throw null;
	}

	public void updateBrain(float time)
	{
		throw null;
	}

	public Tactics.PlayerRoles GetPlayerRole(bool getNew = false)
	{
		throw null;
	}

	public Tactics.TacticalPos GetTacticalPos()
	{
		throw null;
	}

	public void GetClosestOppPlayerDistance()
	{
		throw null;
	}

	private void AddKeeperDiveAnimation(cPlayer keeper, v3d diveVector, float interceptTime)
	{
		throw null;
	}

	private v3d CalculateDiveVector(v3d kickerStartPos, v3d keeperStartPos, v3d divePos)
	{
		throw null;
	}

	public void AddPlayerAnimation(PlayerAnimation anim, float time)
	{
		throw null;
	}

	public void AddPlayerAnimation(cPlayerAnimation animationToAdd)
	{
		throw null;
	}

	public bool WillPlayerAnimationsOverlap(List<PlayerAnimation> animation_ids, float time)
	{
		throw null;
	}

	private bool IsNonStateAnimation(PlayerAnimation animation)
	{
		throw null;
	}

	public void UpdateAnimations(float time)
	{
		throw null;
	}

	public void RemoveOldAnimations()
	{
		throw null;
	}

	public void RemoveEndAnimations()
	{
		throw null;
	}

	private void PlayPlayerAnimation(cPlayerAnimation trig, float matchTime)
	{
		throw null;
	}

	public cTurnRes turnToFaceTarget(v3d start, v3d end, float[] kickArc, float interval, cFootTurnRes footTurnRes, PlayerAnimation anim = PlayerAnimation.SHOOT)
	{
		throw null;
	}

	public cFootTurnRes chooseFootAndTurn(v3d startPos, v3d passDest, float[] kickArc, float interval, PlayerAnimation anim = PlayerAnimation.SHOOT)
	{
		throw null;
	}

	public v3d getBestInterceptPoint(v3d[] ballPoints, int firstIdx, int lastIdx, float timeStep, ref float bestTime)
	{
		throw null;
	}

	public float getFlatTolerance()
	{
		throw null;
	}

	public float getOffsideError()
	{
		throw null;
	}

	public override bool isPOB()
	{
		throw null;
	}

	public override bool isNextPOB()
	{
		throw null;
	}

	public void runToNewRun(float time, float nextTime)
	{
		throw null;
	}

	public void debugTestRunContinuity()
	{
		throw null;
	}

	public override int getPlayerNum()
	{
		throw null;
	}

	public override cTeam getTeam()
	{
		throw null;
	}

	public float GetThreatLevel(v3d playerPos)
	{
		throw null;
	}

	public float AddAttributeNoise(float value, float attribute, float range, int noiseIndex, float min = 0f, float max = 1f)
	{
		throw null;
	}

	public v2d RandomPointInCircle(float radius, float xSize = 1f, int noiseIndex1 = -1, int noiseIndex2 = -1)
	{
		throw null;
	}

	public override v3d getPosition(float interval = 0f)
	{
		throw null;
	}

	public override v3d getVelocity(float interval = 0f)
	{
		throw null;
	}

	static cPlayer()
	{
		throw null;
	}
}
