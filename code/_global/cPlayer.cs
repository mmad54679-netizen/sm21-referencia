// namespace: (global)
// kind: class
// source: dump.cs lines 450987-451846

public class cPlayer : cPerson // TypeDefIndex: 8635
{
	// Fields
	private cDecisionResult bestDecisionResult; // 0xD8
	private cDecisionResult currentDecisionResult; // 0xE0
	private v3d[] peelRunOffsets; // 0xE8
	private v3d[] forwardRunOffsets; // 0xF0
	private static readonly v3d[] showForBallOffsets; // 0x0
	private const float showForPassExcludeDistance = 0;
	private const float showForPassMaxDistance = 30;
	private const float showForPassDeteriorateStart = 18;
	private v3d[] overlappingRunOffsets; // 0xF8
	private v3d[] midfieldForwardRunOffsets; // 0x100
	private v3d[] midfieldBackwardRunOffsets; // 0x108
	private const float MIDFIELD_MAX_VARIANCE = 6;
	private v3d boxRunBallRelativePosition; // 0x110
	private bool supportPitchPositionsPopulated; // 0x118
	private v3d[] supportPitchPositions; // 0x120
	private static readonly v3d[] supportPlayerOffsets; // 0x8
	private const float supportMidfieldSearchDistance = 35;
	private const float supportGeneralSearchDistance = 25;
	private const float supportExcludeDistance = 18;
	public cForm form; // 0x128
	public cConfidence confidence; // 0x130
	public cPlayer.Foot spotKickFoot; // 0x138
	private v3d genPos; // 0x140
	private v3d genVel; // 0x148
	private const float maxHeightFoot = 0.4;
	private const float maxHeightKnee = 0.9;
	private const float maxHeightChest = 1.6;
	public float fatigue; // 0x150
	public cTravel travel; // 0x158
	public float distance; // 0x160
	public int blockerNum; // 0x164
	public formPlayerTypes type; // 0x168
	public float freshness; // 0x16C
	public float workDone; // 0x170
	public float energy; // 0x174
	public SeFixtureInfo.SeFixtureInfoTeamData teamInfo; // 0x178
	public cTeam team; // 0x180
	public int playerNum; // 0x188
	public int teamPos; // 0x18C
	public int quickTeamPos; // 0x190
	public cRange tempPassType; // 0x198
	public cPlayerDecisions playerDecisions; // 0x1A0
	public cPlayerDecisions onBallPlayerDecisions; // 0x1A8
	public cPlayerDecisions attackingPlayerDecisions; // 0x1B0
	public cPlayerDecisions defendingPlayerDecisions; // 0x1B8
	public bool makeNewDecision; // 0x1C0
	public eDecisionSet prevDecisionSet; // 0x1C4
	public cPlayerActions playerActions; // 0x1C8
	public v3d stateEndPosition; // 0x1D0
	public float startTime; // 0x1D8
	public bool showNameOverride; // 0x1DC
	public bool subStarted; // 0x1DD
	public SeFixtureInfo.SePlayerInfo playerSetup; // 0x1E0
	public SeFixtureInfo.SePlayerInfo attributes; // 0x1E8
	public cSoccerEngine soccerEngine; // 0x1F0
	public SeController.PlayerVisuals currentVisual; // 0x1F8
	private int currentActionHash; // 0x200
	private int prevActionHash; // 0x204
	public cPlayerAnimation currentPlayerAction; // 0x208
	public cPlayerAnimation prevPlayerAction; // 0x210
	public bool prevPlayingAction; // 0x218
	public bool currPlayingAction; // 0x219
	public float prevActionNrmTime; // 0x21C
	public float currActionNrmTime; // 0x220
	public float prevActionLayerWeight; // 0x224
	public float currActionLayerWeight; // 0x228
	private float lastPlaybackSpeed; // 0x22C
	private float lastSpeed; // 0x230
	private float lastStrafe; // 0x234
	private float lastBalanceX; // 0x238
	private float lastBalanceY; // 0x23C
	public List<cPlayerAnimation> animationList; // 0x240
	public cPlayer.CelebrateRole celebrationRole; // 0x248
	public bool isFacingScorer; // 0x24C
	public bool isUpset; // 0x24D
	public bool isClapping; // 0x24E
	public bool isFouled; // 0x24F
	public bool isInjured; // 0x250
	public bool isHoldingBall; // 0x251
	public bool isPassing; // 0x252
	public bool isReleasingBall; // 0x253
	public bool isSentOff; // 0x254
	public bool isReadyToAct; // 0x255
	public bool isDiving; // 0x256
	public bool isSliding; // 0x257
	public bool isJumping; // 0x258
	public bool isInWall; // 0x259
	public bool isIKOff; // 0x25A
	public bool hitGroundAfterDive; // 0x25B
	public float lockAngle; // 0x25C
	public bool isCloseToBall; // 0x260
	public bool hasAnimatedLookDirection; // 0x261
	public v3d passPos; // 0x268
	public v3d savePos; // 0x270
	public Vector3 velocityThisFrame; // 0x278
	public Vector3 velocityLastFrame; // 0x284
	public v3d currentPitchPos; // 0x290
	public v3d actionPitchPos; // 0x298
	public v3d prevActionPitchPos; // 0x2A0
	public cPlayer closestOpposition; // 0x2A8
	public float distanceToClosestOppositon; // 0x2B0
	public float distanceToBall; // 0x2B4
	private Vector3 posLastFrame; // 0x2B8
	private Vector3 posThisFrame; // 0x2C4
	private Vector3 pivotOffset; // 0x2D0
	private bool offsettingY; // 0x2DC
	private float playerSpeed; // 0x2E0
	private Vector3 playerVelocityVector; // 0x2E4
	private Vector3 currPlayerVelocityVector; // 0x2F0
	private float playerRotationY; // 0x2FC
	private float prevPlayerRotationY; // 0x300
	private float playerCurrentRotationY; // 0x304
	private float playerRotationYChange; // 0x308
	private float playerRotationYSmoothing; // 0x30C
	private float playBackTarget; // 0x310
	private float speedTarget; // 0x314
	private Vector3 playerVelocityVectorChange; // 0x318
	public float playerVelocitySmoothing; // 0x324
	private Vector3 currPlayerBalanceVector; // 0x328
	private Vector3 playerBalanceVectorChange; // 0x334
	public float playerBalanceSmoothing; // 0x340
	private float playerRotation; // 0x344
	public float celebrationLayerWeight; // 0x348
	private float smoothAmountRotation; // 0x34C
	private float smoothAmountSpeed; // 0x350
	private float rotationDiff; // 0x354
	public float timeToLookAtTarget; // 0x358
	public v3d lookAtTarget; // 0x360
	public bool lookingAtTarget; // 0x368
	public cPlayerAnimation lastAnimPlayed; // 0x370
	public float animAmountToSkip; // 0x378
	public bool onPitch; // 0x37C
	public bool isSetActive; // 0x37D
	private Vector3 localRot; // 0x380
	private bool standOff; // 0x38C
	public float overrideTimeScale; // 0x390
	public cPlayer.Foot preferredFoot; // 0x394
	private const float DIVE_PREPARE_TIME = 0.316;
	private const float DIVE_AIRBORNE_TIME = 0.5;
	private const float DIVE_CONTACT_TIME = 0.35;
	private const float DIVE_STOP_TIME = 0.25;
	private const float DIVE_GET_UP_TIME = 0.25;
	public v3d formationPosition; // 0x398
	public v3d formationPitchPos; // 0x3A0
	public v3d formationPosBaseShape; // 0x3A8
	public v3d formationPos; // 0x3B0
	public cFormation.cFormationOptions formationOptions; // 0x3B8
	public float formationReactionTime; // 0x3C0
	public bool formationPosChanged; // 0x3C4
	public bool willMakeFormationRun; // 0x3C5
	public bool makingIndependentRun; // 0x3C6
	public float formationRunSpeed; // 0x3C8
	public v2d prevFormationNoise; // 0x3D0
	public v2d formationNoise; // 0x3D8
	public List<Vector2> formationZone; // 0x3E0
	public List<Vector2> formationEditorZone; // 0x3E8
	public Mesh formationZoneMesh; // 0x3F0
	public float formationSpeed; // 0x3F8
	public float formationDist; // 0x3FC
	public float startThreat; // 0x400
	public float endThreat; // 0x404
	public float threat; // 0x408
	public v3d zoneRunPos; // 0x410
	public float zoneRunDistance; // 0x418
	public float wideAttackingInfluence; // 0x41C
	public const int TOTAL_NOISE_VALUES = 13;
	public float[] formationNoiseValues; // 0x420
	public float noiseSeedUpdateTime; // 0x428
	public cPlayer.FormationOffsetData currentFormationData; // 0x430
	public cPlayer.MarkingType markingRequirement; // 0x438
	public Tactics.TacticalPos currentTacticalPos; // 0x43C
	private int cIOOTTPindex; // 0x440
	public Tactics.PlayerRoles currentTacticalRole; // 0x444
	public v3d lastFormationFromBallPos; // 0x448
	public float testAngle; // 0x450
	private float eventInterval; // 0x454
	private cInterceptPointGenResult genResult; // 0x458
	private v3d energyStartPos; // 0x460
	private v3d energyEndPos; // 0x468
	private float energyStateDistance; // 0x470
	private float energySpeedFactor; // 0x474
	private float energyTimeFactor; // 0x478
	private bool energyRegenerating; // 0x47C
	private float energyDelta; // 0x480
	private const float minEnergyJogThreshold = 0.85;
	private const float maxEnergyJogThreshold = 0.5;
	private const float minEnergyWalkThreshold = 0.6;
	private const float maxEnergyWalkThreshold = 0.3;
	private const float minEnergySprintThreshold = 1;
	private const float maxEnergySprintThreshold = 0.9;
	private const float zeroStaminaRegenTime = 5;
	private const float maxStaminaRegenTime = 3;
	private const float zeroStaminaDeplateTime = 7;
	private const float maxStaminaDeplateTime = 10;
	private float energyJogThreshold; // 0x484
	private float maximumAccel; // 0x488
	private const float MIN_ACCEL = 8.5;
	private const float MAX_ACCEL = 10;
	private const float MIN_ACCEL_FITNESS_MUL = 0.9;
	private const float KEEPER_MIN_ACCEL_FITNESS_MUL = 0.97;
	private float maximumSpeed; // 0x48C
	private const float MIN_SPEED = 7;
	private const float MAX_SPEED = 9;
	private const float MIN_SPEED_FITNESS_MUL = 0.82;
	private const float KEEPER_MIN_SPEED_FITNESS_MUL = 0.97;
	private int animationIndex; // 0x490
	public int cccount; // 0x494
	public float[] dribbleOpponentDist; // 0x498
	public float[] passDistShort; // 0x4A0
	public float[] passDistMixed; // 0x4A8
	public float[] passDistDirect; // 0x4B0
	public float[] passSideBothFlanks; // 0x4B8
	public float[] passSideMiddle; // 0x4C0
	public float[] passSideRightFlank; // 0x4C8
	public float[] passSideLeftFlank; // 0x4D0
	public float[] upfieldShort; // 0x4D8
	public float[] downfieldShort; // 0x4E0
	public float[] upfieldMixed; // 0x4E8
	public float[] downfieldMixed; // 0x4F0
	private const float BACKPASS_MAX_SPACE = 10;
	private float[] backpassDist; // 0x4F8
	private float[] backpassSpace; // 0x500
	private float passGroundFriction; // 0x508
	private float closestOppDist; // 0x50C
	public cPlayer.RotationData currRotationData; // 0x510
	public cPlayer.RotationData prevRotationData; // 0x518
	private bool gotRotationFromVel; // 0x520
	private float rotation; // 0x524
	public v3d targetRotv3d; // 0x528
	private float rotationDuration; // 0x530
	private float turnAmount; // 0x534
	private bool turnRight; // 0x538
	private bool turningToFacePassTarget; // 0x539
	private float verticalOffset; // 0x53C
	private Vector3 lastPivotPos; // 0x540
	private Vector3 currPivotPos; // 0x54C
	private float goalkeeperReadinessTarget; // 0x558
	private float goalkeeperReadiness; // 0x55C
	private float goalkeeperReadinessSmoothing; // 0x560
	private Vector2 ball2DPos; // 0x564
	private float newLayerWeight; // 0x56C
	private AnimatorTransitionInfo animTransition; // 0x570
	private AnimatorStateInfo currAnimState; // 0x590
	private AnimatorStateInfo nextAnimState; // 0x5B4
	private bool currStateIsOff; // 0x5D8
	private bool nextStateIsOff; // 0x5D9
	private float currentTimescale; // 0x5DC
	private v3d lookTargetPos; // 0x5E0
	private Vector3 lookTargetVector; // 0x5E8
	private float currentStrafe; // 0x5F4
	private float turnWeight; // 0x5F8
	private v3d postCollisionPosThisFrame; // 0x600
	private float[][] layerValues; // 0x608
	private AnimatorStateInfo stateInfoBase; // 0x610
	private AnimatorStateInfo stateInfoPass1; // 0x634
	private AnimatorStateInfo stateInfoPass2; // 0x658
	private AnimatorStateInfo stateInfoThrow; // 0x67C
	private AnimatorStateInfo stateInfoLowerBody; // 0x6A0
	private v3d lastActionPoint; // 0x6C8
	private v3d lastPrevActionPoint; // 0x6D0
	private v3d lastPitchPos; // 0x6D8
	private v3d lastActionPitchPos; // 0x6E0
	private float speedNow; // 0x6E8
	private tackleTypes[] roulTypes; // 0x6F0
	private cPlayerAnimation ballInteractionAnimation; // 0x6F8
	private int roleValue; // 0x700
	private v3d debugDivePos; // 0x708
	private float animDelay; // 0x710
	private cPlayerAnimation anim; // 0x718
	private PlayerAnimationData.ClipData currentClipData; // 0x720
	private PlayerAnimationData.ClipData prevClipData; // 0x728
	private int currAnimationIndex; // 0x730
	private int prevAnimationIndex; // 0x734
	private float clipLength; // 0x738
	private float prevClipLength; // 0x73C
	private float targetLayerWeight; // 0x740
	private float prevTargetLayerWeight; // 0x744
	private float animPow; // 0x748
	private float highestWeight; // 0x74C
	public bool windUpToAnimation; // 0x750
	private const float STATE_LIFETIME = 35;
	private float threatLevel; // 0x754
	private float wideThreat; // 0x758
	private float threatStartX; // 0x75C
	private const float wideEdgeEnd = 20.15;
	private const float wideEdgeStart = 25.15;
	private v3d threatRelativePos; // 0x760
	private v2d randomCirclePoint; // 0x768
	private float randomCircleA; // 0x770
	private float randomCircleR; // 0x774

	// Properties
	public bool StandOff { get; }
	public bool UsingLeftFoot { get; }

	// Methods

	// RVA: 0x111C1F0 Offset: 0x111C1F0 VA: 0x111C1F0
	public void SelectOffBallDecision(float interval) { }

	// RVA: 0x111C344 Offset: 0x111C344 VA: 0x111C344
	private void SelectAttackingPlan(float interval) { }

	// RVA: 0x111C3F4 Offset: 0x111C3F4 VA: 0x111C3F4
	private void SelectDefendingPlan(float interval) { }

	// RVA: 0x111C410 Offset: 0x111C410 VA: 0x111C410
	private void GetFollowFormationScore(bool attacking) { }

	// RVA: 0x111C4B4 Offset: 0x111C4B4 VA: 0x111C4B4
	private void GetPeelAwayScore(float interval) { }

	// RVA: 0x111CFE8 Offset: 0x111CFE8 VA: 0x111CFE8
	private void GetBetweenLinesScore(float interval) { }

	// RVA: 0x111DA7C Offset: 0x111DA7C VA: 0x111DA7C
	private void GetShowForPassScore(float interval) { }

	// RVA: 0x111F3C0 Offset: 0x111F3C0 VA: 0x111F3C0
	private void GetOverlappingRunScore(float interval) { }

	// RVA: 0x111F404 Offset: 0x111F404 VA: 0x111F404
	private void GetMidfieldRunScore(float interval) { }

	// RVA: 0x1120814 Offset: 0x1120814 VA: 0x1120814
	private bool HasRoleValidForIntoBoxRun() { }

	// RVA: 0x111FFDC Offset: 0x111FFDC VA: 0x111FFDC
	private void GetRunIntoBoxScore(float interval) { }

	// RVA: 0x111E708 Offset: 0x111E708 VA: 0x111E708
	private void GetSupportScore(float interval) { }

	// RVA: 0x1120804 Offset: 0x1120804 VA: 0x1120804
	private void GetDrawDefenderScore() { }

	// RVA: 0x1120808 Offset: 0x1120808 VA: 0x1120808
	private void GetCoverRunnerPositionScore() { }

	// RVA: 0x112080C Offset: 0x112080C VA: 0x112080C
	private void GetOneTwoScore() { }

	// RVA: 0x1120810 Offset: 0x1120810 VA: 0x1120810
	private void GetShieldDefenderScore() { }

	// RVA: 0x1120A0C Offset: 0x1120A0C VA: 0x1120A0C
	private void GetMarkPlayerScore() { }

	// RVA: 0x1120ADC Offset: 0x1120ADC VA: 0x1120ADC
	public void DetermineMarkingPriority(float interval) { }

	// RVA: 0x1120B18 Offset: 0x1120B18 VA: 0x1120B18
	public bool get_StandOff() { }

	// RVA: 0x1120B20 Offset: 0x1120B20 VA: 0x1120B20
	public bool get_UsingLeftFoot() { }

	// RVA: 0x1120C1C Offset: 0x1120C1C VA: 0x1120C1C
	public static cPlayer.Foot GetPreferredFoot(string footData) { }

	// RVA: 0x110B1E4 Offset: 0x110B1E4 VA: 0x110B1E4
	public bool CurrentlyIsOneOfTheseTacticalPos(Tactics.TacticalPos[] positions) { }

	// RVA: 0x1120CC0 Offset: 0x1120CC0 VA: 0x1120CC0
	public bool CurrentlyIsTacticalPos(Tactics.TacticalPos position) { }

	// RVA: 0x1120CD0 Offset: 0x1120CD0 VA: 0x1120CD0
	public void .ctor(cTeam team, SeFixtureInfo.SeFixtureInfoTeamData teamInfo, int playerNum, cSoccerEngine soccerEngine) { }

	// RVA: 0x1122104 Offset: 0x1122104 VA: 0x1122104 Slot: 4
	public override void update(float liveTime, cPersonEvent ev) { }

	// RVA: 0x11222B4 Offset: 0x11222B4 VA: 0x11222B4
	public void initState() { }

	// RVA: 0x1122D04 Offset: 0x1122D04 VA: 0x1122D04
	public float equalise(float attr, float bias = 0.5, float origin = 0.5) { }

	// RVA: 0x1122D1C Offset: 0x1122D1C VA: 0x1122D1C
	public formPlayerTypes getPlayerType() { }

	// RVA: 0x1122DB8 Offset: 0x1122DB8 VA: 0x1122DB8
	public float interceptPointList(List<int> idxList, v3d[] posList, int last, float timeStep, float tolerance, float flatTolerance, float speed = 0, float interval = 0, float extraTime = 0) { }

	// RVA: 0x1123358 Offset: 0x1123358 VA: 0x1123358
	public cPlayResult sliderInterceptPointList(List<int> idxList, v3d[] posList, int first, float timeStep, float tolerance, float speed = 0) { }

	// RVA: 0x11234EC Offset: 0x11234EC VA: 0x11234EC
	public float interceptPointDive(v3d ballPos, float t, float tolerance) { }

	// RVA: 0x112375C Offset: 0x112375C VA: 0x112375C
	public cInterceptPointGenResult interceptPointGen(p3d projectile, List<cPlayer> players, float timeStep, float tolerance, bool[] canHeader, string pruneUp = "", bool controlling = False, float interval = 0, float extraTime = 0) { }

	// RVA: 0x1124638 Offset: 0x1124638 VA: 0x1124638
	public cInterceptPointGenSingleResult interceptPointGenSingle(p3d projectile, float timeStep, float tolerance = 0, bool pruneUp = False, float interval = 0, float extraTime = 0) { }

	// RVA: 0x1124A3C Offset: 0x1124A3C VA: 0x1124A3C
	public float getInterceptPointTime(v3d vPoint, float interval = 0) { }

	// RVA: 0x1124C54 Offset: 0x1124C54 VA: 0x1124C54
	public float receiveBallTime(v3d ballPos, float minSpeed, float maxSpeed, float interval = 0) { }

	// RVA: 0x1124E68 Offset: 0x1124E68 VA: 0x1124E68
	public v3d receiveBallPos(v3d ballPos, float minSpeed, float maxSpeed, float interval = 0) { }

	// RVA: 0x1124FE0 Offset: 0x1124FE0 VA: 0x1124FE0
	public string indexToName(int index, bool isKeeper) { }

	// RVA: 0x1122B18 Offset: 0x1122B18 VA: 0x1122B18
	public float skewAttribute(float attr, float skew) { }

	// RVA: 0x112549C Offset: 0x112549C VA: 0x112549C
	public void calcFreshness() { }

	// RVA: 0x11255A0 Offset: 0x11255A0 VA: 0x11255A0
	public void updateWorkdone(float timeTaken) { }

	// RVA: 0x1125730 Offset: 0x1125730 VA: 0x1125730
	public void UpdateEnergy(float timeTaken) { }

	// RVA: 0x11259F0 Offset: 0x11259F0 VA: 0x11259F0
	public void injuryFreshness(float amount) { }

	// RVA: 0x1122BE8 Offset: 0x1122BE8 VA: 0x1122BE8
	public float fitnessToFreshness(float fitness) { }

	// RVA: 0x1122C8C Offset: 0x1122C8C VA: 0x1122C8C
	public float getFitness() { }

	// RVA: 0x1123170 Offset: 0x1123170 VA: 0x1123170
	public float maxAccel() { }

	// RVA: 0x11231C0 Offset: 0x11231C0 VA: 0x11231C0
	public float maxSpeed(bool useEnergy = True) { }

	// RVA: 0x1125A48 Offset: 0x1125A48 VA: 0x1125A48
	public float getSlowDribbleSpeed() { }

	// RVA: 0x1125AE8 Offset: 0x1125AE8 VA: 0x1125AE8
	public float dribbleKickLength() { }

	// RVA: 0x1125B40 Offset: 0x1125B40 VA: 0x1125B40
	public float dribbleError() { }

	// RVA: 0x1125B9C Offset: 0x1125B9C VA: 0x1125B9C
	public float GetReactionTime() { }

	// RVA: 0x1125C40 Offset: 0x1125C40 VA: 0x1125C40
	public cPlayerState saveState(cPlayerState oldState) { }

	// RVA: 0x1125DC0 Offset: 0x1125DC0 VA: 0x1125DC0
	public void loadState(cPlayerState state) { }

	// RVA: 0x1125F18 Offset: 0x1125F18 VA: 0x1125F18
	public void prepareNextState(float nextStateInterval, int teamPos) { }

	// RVA: 0x11265E8 Offset: 0x11265E8 VA: 0x11265E8
	public cPlayerAnimation GetAnimationAtTime(float interval = 0) { }

	// RVA: 0x1126728 Offset: 0x1126728 VA: 0x1126728
	public v3d GetActionPosition(cPlayerAnimation action, float nrmTime) { }

	// RVA: 0x1126A10 Offset: 0x1126A10 VA: 0x1126A10
	public float ratePlayerForRole(string role) { }

	// RVA: 0x1126B38 Offset: 0x1126B38 VA: 0x1126B38
	public cPlayResult freeKick(string type, Dictionary<string, object> options) { }

	// RVA: 0x112B108 Offset: 0x112B108 VA: 0x112B108
	public v3d getVecToGoal(float interval = 0) { }

	// RVA: 0x112B1F8 Offset: 0x112B1F8 VA: 0x112B1F8
	public cPlan debugSpotKicks() { }

	// RVA: 0x1127330 Offset: 0x1127330 VA: 0x1127330
	public Dictionary<string, object> selectAction(int specialShotType, List<int> ignore) { }

	// RVA: 0x1133658 Offset: 0x1133658 VA: 0x1133658
	public cPlan selectPlan(int specialShotType, float interval, List<int> ignore) { }

	// RVA: 0x11346DC Offset: 0x11346DC VA: 0x11346DC
	public cPlayResult selectKeeperAction() { }

	// RVA: 0x1132D50 Offset: 0x1132D50 VA: 0x1132D50
	public v3d findBestDribble(ref float dribbleScore, ref int dtype, bool creativity = False, float interval = 0) { }

	// RVA: 0x1134F60 Offset: 0x1134F60 VA: 0x1134F60
	public v3d findBestDribbleOld(ref float dribbleScore, bool creativity = False, float interval = 0) { }

	// RVA: 0x1135A7C Offset: 0x1135A7C VA: 0x1135A7C
	public v3d findBestControl(float interval = 0) { }

	// RVA: 0x1136000 Offset: 0x1136000 VA: 0x1136000
	public float getMaxPassSpeed() { }

	// RVA: 0x1136038 Offset: 0x1136038 VA: 0x1136038
	public p3d calcKick(v3d target, cRange speedRange, float launchAngle = 0.5235988, v3d curl, float friction = 0.2, float airFriction = 0.1, bool stayFlat = False, float interval = 0, v3d startPos) { }

	// RVA: 0x11365AC Offset: 0x11365AC VA: 0x11365AC
	public p3d calcKickFromAngle(float angle, v3d start, v3d end, float gravity = 9.81, v3d curl, float interval = 0) { }

	// RVA: 0x1136750 Offset: 0x1136750 VA: 0x1136750
	public p3d calcFreeBall(v3d velocity, float gravity = 9.81, v3d curl, float interval = 0, v3d startPos) { }

	// RVA: 0x1136A74 Offset: 0x1136A74 VA: 0x1136A74
	public bool passGoesThroughBox(v3d ourGoal, v3d passStart, v3d passDest) { }

	// RVA: 0x112C718 Offset: 0x112C718 VA: 0x112C718
	public void getBestPassScore(cDecisionResult decisionResult, ref float highScore, bool allowTurn = True, int specialType = 1, float interceptTime = 100, float interval = 0) { }

	// RVA: 0x1136E2C Offset: 0x1136E2C VA: 0x1136E2C
	public void offsetHeightFix(cFootTurnRes footTurn, v3d point) { }

	// RVA: 0x1131950 Offset: 0x1131950 VA: 0x1131950
	public void getBackPassScore(cDecisionResult decisionResult, bool inRange, ref float highScore, float interceptTime = 100, float interval = 0) { }

	// RVA: 0x1136EC0 Offset: 0x1136EC0 VA: 0x1136EC0
	public cPlayerPos getBestThrowScore() { }

	// RVA: 0x1137268 Offset: 0x1137268 VA: 0x1137268
	public List<cPlayer> getPlayersInRect(int goalDirection, v3d pos, float lowX, float highX, float lowY, float highY, float interval = 0) { }

	// RVA: 0x11374B0 Offset: 0x11374B0 VA: 0x11374B0
	public v3d getCrossCurl(v3d passPos, float interval = 0) { }

	// RVA: 0x1128D10 Offset: 0x1128D10 VA: 0x1128D10
	public Dictionary<string, object> crossBall(float xoffset, cDecisionData decisionData, float interval = 0) { }

	// RVA: 0x1137618 Offset: 0x1137618 VA: 0x1137618
	public Dictionary<string, object> controlClearance() { }

	// RVA: 0x112DCCC Offset: 0x112DCCC VA: 0x112DCCC
	public void getLongBallScore(cDecisionResult decisionResult, int shotType, ref float highScore, float interceptTime = 100, float interval = 0) { }

	// RVA: 0x11313A0 Offset: 0x11313A0 VA: 0x11313A0
	public void getSpaceBallScore(cDecisionResult decisionResult, ref float highScore, float interceptTime = 100, float interval = 0) { }

	// RVA: 0x112F788 Offset: 0x112F788 VA: 0x112F788
	public bool getHoldBallScore(cDecisionResult decisionResult, ref float highScore, float interval = 0) { }

	// RVA: 0x11309B0 Offset: 0x11309B0 VA: 0x11309B0
	public void getStandoffScore(cDecisionResult decisionResult, bool inRange, ref float highScore, float interval = 0) { }

	// RVA: 0x11380F8 Offset: 0x11380F8 VA: 0x11380F8
	public void fallOver() { }

	// RVA: 0x1134F38 Offset: 0x1134F38 VA: 0x1134F38
	public bool isOnGround(float interval = 0) { }

	// RVA: 0x113110C Offset: 0x113110C VA: 0x113110C
	public void getKeeperActionScore(cDecisionResult decisionResult, bool preselect, float interval = 0) { }

	// RVA: 0x11385FC Offset: 0x11385FC VA: 0x11385FC
	public v3d getPunchVelocity() { }

	// RVA: 0x1138774 Offset: 0x1138774 VA: 0x1138774
	public Dictionary<string, object> createDeadBallEngineStateInfo(cCollisionInfo collInfo) { }

	// RVA: 0x1138C44 Offset: 0x1138C44 VA: 0x1138C44
	public float formationsToPos(v3d pos, string teamInPlay, cFormation.cFormationOptions options) { }

	// RVA: 0x1138D7C Offset: 0x1138D7C VA: 0x1138D7C
	public void clampToPenaltyArea(v3d point, float delta) { }

	// RVA: 0x1138E00 Offset: 0x1138E00 VA: 0x1138E00
	public cPlayResult keeperPunchBall(Dictionary<string, object> info) { }

	// RVA: 0x113A3A4 Offset: 0x113A3A4 VA: 0x113A3A4
	public cPlayResult keeperCatchBall(bool jumpingCatch, int goalDir = 0, bool deflect = False) { }

	// RVA: 0x113AB78 Offset: 0x113AB78 VA: 0x113AB78
	public cPlayResult keeperDeflectBall(float controlTotal, int goalDir = 0) { }

	// RVA: 0x113B40C Offset: 0x113B40C VA: 0x113B40C
	public cPlayResult processKeeperMakingSave(bool shootout, int goalDir = 0) { }

	// RVA: 0x113BA84 Offset: 0x113BA84 VA: 0x113BA84
	public float keeperDive(v3d startPos, v3d target, float time, int goalDirection, v3d diveVector, bool penalty = False) { }

	// RVA: 0x113BFB0 Offset: 0x113BFB0 VA: 0x113BFB0
	public float checkShoot(int specialType, cDecisionData decisionData, float interval = 0) { }

	// RVA: 0x113D578 Offset: 0x113D578 VA: 0x113D578
	public float getShotAngle(float distToGoal, v3d shotVec) { }

	// RVA: 0x113D6A4 Offset: 0x113D6A4 VA: 0x113D6A4
	public float oldGetRotation(float time) { }

	// RVA: 0x113E368 Offset: 0x113E368 VA: 0x113E368
	public float getRotationToFaceTarget(v3d target, float time, bool updateRotType = True) { }

	// RVA: 0x113E258 Offset: 0x113E258 VA: 0x113E258
	public float getRotationToFaceReferee(float time) { }

	// RVA: 0x113E554 Offset: 0x113E554 VA: 0x113E554
	public float getRotationToFaceGoal(bool yourGoal) { }

	// RVA: 0x113E14C Offset: 0x113E14C VA: 0x113E14C
	public float getRotationToFacePoint(v3d pointToFace, float time) { }

	// RVA: 0x113E680 Offset: 0x113E680 VA: 0x113E680
	public void updateRotation(float interval) { }

	// RVA: 0x113E858 Offset: 0x113E858 VA: 0x113E858
	public void UpdateSpeedAndRotation(float liveTime) { }

	// RVA: 0x113F5E8 Offset: 0x113F5E8 VA: 0x113F5E8
	private float GetPlayerCurrentSpeed() { }

	// RVA: 0x113F6AC Offset: 0x113F6AC VA: 0x113F6AC
	public cPlayer.cShotAimRes selectFreekickAim(v3d ballPos, float goalDirection) { }

	// RVA: 0x11293D8 Offset: 0x11293D8 VA: 0x11293D8
	public cPlayResult shoot(Dictionary<string, object> options) { }

	// RVA: 0x11402FC Offset: 0x11402FC VA: 0x11402FC
	public bool checkDive(cPlayer kicker, cCollisionInfo collInfo, cPlayResult result, int goalDirection, v3d shotTarget, List<int> idxList, float timeStep = 0.0333333, bool penalty = False, bool shotOnTarget = True) { }

	// RVA: 0x1141060 Offset: 0x1141060 VA: 0x1141060
	public cPlayResult dribble(Dictionary<string, object> info) { }

	// RVA: 0x1142B4C Offset: 0x1142B4C VA: 0x1142B4C
	public tackleTypes getTackleType(cInterception intercept, v3d ballPos, float interval) { }

	// RVA: 0x1142AA0 Offset: 0x1142AA0 VA: 0x1142AA0
	public void createFoulCheck(cPlayer player, cPlayer interceptPlayer, tackleTypes type, Dictionary<string, object> engineStateInfo) { }

	// RVA: 0x1133FE4 Offset: 0x1133FE4 VA: 0x1133FE4
	public Dictionary<string, object> checkTackle(cDecisionResult decisionResult, float interval = 0) { }

	// RVA: 0x112B638 Offset: 0x112B638 VA: 0x112B638
	public Dictionary<string, object> checkBallControl(cDecisionResult decisionResult, float interval = 0) { }

	// RVA: 0x114315C Offset: 0x114315C VA: 0x114315C
	public Dictionary<string, object> controlHeader(float relSpeed, float interval = 0) { }

	// RVA: 0x1143F6C Offset: 0x1143F6C VA: 0x1143F6C
	public cPlayResult turnToAngle(Dictionary<string, object> info) { }

	// RVA: 0x1144588 Offset: 0x1144588 VA: 0x1144588
	public cPlayResult control(Dictionary<string, object> info) { }

	// RVA: 0x1144AF4 Offset: 0x1144AF4 VA: 0x1144AF4
	private PlayerAnimation ChooseBetweenHighKickAndChest(float time) { }

	// RVA: 0x1144B60 Offset: 0x1144B60 VA: 0x1144B60
	private PlayerAnimation GetTacklerAnim() { }

	// RVA: 0x1142DF8 Offset: 0x1142DF8 VA: 0x1142DF8
	private PlayerAnimation GetTackledAnim() { }

	// RVA: 0x113828C Offset: 0x113828C VA: 0x113828C
	private PlayerAnimation GetFoulAnim() { }

	// RVA: 0x1143AC0 Offset: 0x1143AC0 VA: 0x1143AC0
	public PlayerAnimation GetControlAnimation(ref bool needsAnimation, float contactTime) { }

	// RVA: 0x1144BA0 Offset: 0x1144BA0 VA: 0x1144BA0
	public void PlayControlAnimation(float contactTime) { }

	// RVA: 0x1144D04 Offset: 0x1144D04 VA: 0x1144D04
	public cPlayResult tackle(Dictionary<string, object> info) { }

	// RVA: 0x1127CA0 Offset: 0x1127CA0 VA: 0x1127CA0
	public cPlayResult pass(Dictionary<string, object> info) { }

	// RVA: 0x1134B28 Offset: 0x1134B28 VA: 0x1134B28
	public cPlayResult spaceBallAlongGround(Dictionary<string, object> info) { }

	// RVA: 0x1144E5C Offset: 0x1144E5C VA: 0x1144E5C
	public cPlayer.cTackleRes tackle(cPlayer interceptPlayer, cPlayer opposingPlayer, v3d tacklePos, float timeOffset) { }

	// RVA: 0x113904C Offset: 0x113904C VA: 0x113904C
	public cPlayResult interceptFreeBallNew(p3d projectile, float timeStep = 0.0333333, string pruneUp = "", bool challenge = True, bool block = True, List<cPlayer> ignore, bool throwin = False, bool dive = False, bool backPass = False, bool controlling = False) { }

	// RVA: 0x114540C Offset: 0x114540C VA: 0x114540C
	public void interceptRotate(v3d ballStartPos, v3d ballEndPos, float arrivalTime) { }

	// RVA: 0x114564C Offset: 0x114564C VA: 0x114564C
	public cPlayResult checkFoul(cFoul foul) { }

	// RVA: 0x1146FF4 Offset: 0x1146FF4 VA: 0x1146FF4
	public cPlayResult checkDelayedEvents() { }

	// RVA: 0x11382F4 Offset: 0x11382F4 VA: 0x11382F4
	public void pause(float time, indyTypes type = 4) { }

	// RVA: 0x11471F0 Offset: 0x11471F0 VA: 0x11471F0
	public cPlayResult orchestrate() { }

	// RVA: 0x1147830 Offset: 0x1147830 VA: 0x1147830
	public void endPlan() { }

	// RVA: 0x11481A0 Offset: 0x11481A0 VA: 0x11481A0
	public void runPlan(cPlan plan, Dictionary<string, object> actionInfo, float interval) { }

	// RVA: 0x11490AC Offset: 0x11490AC VA: 0x11490AC
	public void lineUpForKick(cFootTurnRes footTurn, float interval) { }

	// RVA: 0x11482E0 Offset: 0x11482E0 VA: 0x11482E0
	public void longKickPlan(cPlan plan, Dictionary<string, object> actionInfo, subPlan intent, float interval) { }

	// RVA: 0x11488E4 Offset: 0x11488E4 VA: 0x11488E4
	public void passPlan(cPlan plan, Dictionary<string, object> actionInfo, subPlan intent, float interval) { }

	// RVA: 0x11488E0 Offset: 0x11488E0 VA: 0x11488E0
	public void dribblePlan(cPlan plan, Dictionary<string, object> actionInfo, subPlan intent, float interval) { }

	// RVA: 0x1148DE0 Offset: 0x1148DE0 VA: 0x1148DE0
	public void shootPlan(cPlan plan, Dictionary<string, object> actionInfo, subPlan intent, float interval) { }

	// RVA: 0x1140120 Offset: 0x1140120 VA: 0x1140120
	public cPlayer.Foot chooseFoot(v3d ballPos, v3d kickTarget, float interval) { }

	// RVA: 0x1143D64 Offset: 0x1143D64 VA: 0x1143D64
	public v3d getOffsetFromBall(float angle, cPlayer.Foot foot, PlayerAnimation anim, float turnTime, bool animate = True) { }

	// RVA: 0x1128750 Offset: 0x1128750 VA: 0x1128750
	public cPlayResult longBall(Dictionary<string, object> info) { }

	// RVA: 0x11490D8 Offset: 0x11490D8 VA: 0x11490D8
	public cPlayResult longKick(v3d vTarget, float angle = -1, float radius = 0, string pruneUp = "", List<cPlayer> ignorePlayers, v3d curl, bool clampWidth = False, float distLimit = 1000, bool throwin = False) { }

	// RVA: 0x114784C Offset: 0x114784C VA: 0x114784C
	public cPlayResult holdBall(Dictionary<string, object> info) { }

	// RVA: 0x1147DD0 Offset: 0x1147DD0 VA: 0x1147DD0
	public cPlayResult standoff(Dictionary<string, object> info) { }

	// RVA: 0x1138000 Offset: 0x1138000 VA: 0x1138000
	public v3d blockPos(v3d vPoint, float dist = 2.5) { }

	// RVA: 0x113C894 Offset: 0x113C894 VA: 0x113C894
	public int selectShotType(float interval = 0) { }

	// RVA: 0x11494E4 Offset: 0x11494E4 VA: 0x11494E4
	public bool inControl() { }

	// RVA: 0x113C9B4 Offset: 0x113C9B4 VA: 0x113C9B4
	public cPlayer.cShotAimRes getShotAim(int goalDirection, v3d vToGoal, float distToGoal, int shotType, float interval = 0) { }

	// RVA: 0x113F8EC Offset: 0x113F8EC VA: 0x113F8EC
	public cPlayer.cShotAimRes selectShotAim(int goalDirection, v3d vToGoal, float distToGoal, int shotType, int specialType, bool shootout = False) { }

	// RVA: 0x1149528 Offset: 0x1149528 VA: 0x1149528
	public int selectShotSide(cInterceptors centreBlockers, cInterceptors lPostBlockers, cInterceptors rPostBlockers) { }

	// RVA: 0x114970C Offset: 0x114970C VA: 0x114970C
	public SeFixtureInfo.SePlayerInfo getCurrentAttributes() { }

	// RVA: 0x11306A0 Offset: 0x11306A0 VA: 0x11306A0
	public void getShotScore(cDecisionResult decisionResult, bool inRange, int specialShotType, ref float highScore, float interceptTime, float interval = 0) { }

	// RVA: 0x112FC84 Offset: 0x112FC84 VA: 0x112FC84
	public bool getDribbleScore(cDecisionResult decisionResult, bool inRange, v3d vToGoal, ref float highScore, float interval = 0) { }

	// RVA: 0x1146370 Offset: 0x1146370 VA: 0x1146370
	public Dictionary<string, object> checkForInjury(cInjuryProps injAttrs, cPlayer tackledPlayer, cPlayer interceptPlayer) { }

	// RVA: 0x112C4D0 Offset: 0x112C4D0 VA: 0x112C4D0
	public bool inShootingRange(v3d vPos, v3d vGoal) { }

	// RVA: 0x1149714 Offset: 0x1149714 VA: 0x1149714
	public void updateBrain(float time) { }

	// RVA: 0x1124434 Offset: 0x1124434 VA: 0x1124434
	public Tactics.PlayerRoles GetPlayerRole(bool getNew = False) { }

	// RVA: 0x11264BC Offset: 0x11264BC VA: 0x11264BC
	public Tactics.TacticalPos GetTacticalPos() { }

	// RVA: 0x11499C0 Offset: 0x11499C0 VA: 0x11499C0
	public void GetClosestOppPlayerDistance() { }

	// RVA: 0x113B2D8 Offset: 0x113B2D8 VA: 0x113B2D8
	private void AddKeeperDiveAnimation(cPlayer keeper, v3d diveVector, float interceptTime) { }

	// RVA: 0x113B1C8 Offset: 0x113B1C8 VA: 0x113B1C8
	private v3d CalculateDiveVector(v3d kickerStartPos, v3d keeperStartPos, v3d divePos) { }

	// RVA: 0x1138464 Offset: 0x1138464 VA: 0x1138464
	public void AddPlayerAnimation(PlayerAnimation anim, float time) { }

	// RVA: 0x113A230 Offset: 0x113A230 VA: 0x113A230
	public void AddPlayerAnimation(cPlayerAnimation animationToAdd) { }

	// RVA: 0x1142E58 Offset: 0x1142E58 VA: 0x1142E58
	public bool WillPlayerAnimationsOverlap(List<PlayerAnimation> animation_ids, float time) { }

	// RVA: 0x11266FC Offset: 0x11266FC VA: 0x11266FC
	private bool IsNonStateAnimation(PlayerAnimation animation) { }

	// RVA: 0x1149BA0 Offset: 0x1149BA0 VA: 0x1149BA0
	public void UpdateAnimations(float time) { }

	// RVA: 0x114A9B8 Offset: 0x114A9B8 VA: 0x114A9B8
	public void RemoveOldAnimations() { }

	// RVA: 0x114AAE8 Offset: 0x114AAE8 VA: 0x114AAE8
	public void RemoveEndAnimations() { }

	// RVA: 0x114A514 Offset: 0x114A514 VA: 0x114A514
	private void PlayPlayerAnimation(cPlayerAnimation trig, float matchTime) { }

	// RVA: 0x114AC24 Offset: 0x114AC24 VA: 0x114AC24
	public cTurnRes turnToFaceTarget(v3d start, v3d end, float[] kickArc, float interval, cFootTurnRes footTurnRes, PlayerAnimation anim = 12) { }

	// RVA: 0x1136B70 Offset: 0x1136B70 VA: 0x1136B70
	public cFootTurnRes chooseFootAndTurn(v3d startPos, v3d passDest, float[] kickArc, float interval, PlayerAnimation anim = 12) { }

	// RVA: 0x1136CA8 Offset: 0x1136CA8 VA: 0x1136CA8
	public v3d getBestInterceptPoint(v3d[] ballPoints, int firstIdx, int lastIdx, float timeStep, ref float bestTime) { }

	// RVA: 0x11400E4 Offset: 0x11400E4 VA: 0x11400E4
	public float getFlatTolerance() { }

	// RVA: 0x1136C60 Offset: 0x1136C60 VA: 0x1136C60
	public float getOffsideError() { }

	// RVA: 0x114AF00 Offset: 0x114AF00 VA: 0x114AF00 Slot: 8
	public override bool isPOB() { }

	// RVA: 0x114AF4C Offset: 0x114AF4C VA: 0x114AF4C Slot: 9
	public override bool isNextPOB() { }

	// RVA: 0x114AF98 Offset: 0x114AF98 VA: 0x114AF98
	public void runToNewRun(float time, float nextTime) { }

	// RVA: 0x114B260 Offset: 0x114B260 VA: 0x114B260
	public void debugTestRunContinuity() { }

	// RVA: 0x114B3C8 Offset: 0x114B3C8 VA: 0x114B3C8 Slot: 11
	public override int getPlayerNum() { }

	// RVA: 0x114B3D0 Offset: 0x114B3D0 VA: 0x114B3D0 Slot: 12
	public override cTeam getTeam() { }

	// RVA: 0x114B3D8 Offset: 0x114B3D8 VA: 0x114B3D8
	public float GetThreatLevel(v3d playerPos) { }

	// RVA: 0x114B6AC Offset: 0x114B6AC VA: 0x114B6AC
	public float AddAttributeNoise(float value, float attribute, float range, int noiseIndex, float min = 0, float max = 1) { }

	// RVA: 0x1120844 Offset: 0x1120844 VA: 0x1120844
	public v2d RandomPointInCircle(float radius, float xSize = 1, int noiseIndex1 = -1, int noiseIndex2 = -1) { }

	// RVA: 0x114B79C Offset: 0x114B79C VA: 0x114B79C Slot: 6
	public override v3d getPosition(float interval = 0) { }

	// RVA: 0x114B88C Offset: 0x114B88C VA: 0x114B88C Slot: 5
	public override v3d getVelocity(float interval = 0) { }

	// RVA: 0x114B970 Offset: 0x114B970 VA: 0x114B970
	private static void .cctor() { }
}

// Namespace: 
