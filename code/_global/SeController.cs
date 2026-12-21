// namespace: (global)
// kind: class
// source: dump.cs lines 448189-449472

public class SeController : MonoBehaviour // TypeDefIndex: 8574
{
	// Fields
	private static int NUM_PLAYERS; // 0x0
	public const int HIGHLIGHT_FULL = 0;
	public const int HIGHLIGHT_KEY = 1;
	public const int HIGHLIGHT_EXTENDED = 2;
	public const int HIGHLIGHT_COMMENTARY = 3;
	public const int HIGHLIGHT_DEBUG = 4;
	public const int HIGHLIGHT_NONE = 5;
	[HideInInspector] // RVA: 0xE3E370 Offset: 0xE3E370 VA: 0xE3E370
	public cDebugMatch debugMatch; // 0x18
	[HideInInspector] // RVA: 0xE3E380 Offset: 0xE3E380 VA: 0xE3E380
	public float debugReplayTime; // 0x20
	private debugMatch debugMatchScript; // 0x28
	[HideInInspector] // RVA: 0xE3E390 Offset: 0xE3E390 VA: 0xE3E390
	public float debugReplayBaseTime; // 0x30
	[HideInInspector] // RVA: 0xE3E3A0 Offset: 0xE3E3A0 VA: 0xE3E3A0
	public float debugFastForwardTime; // 0x34
	[HideInInspector] // RVA: 0xE3E3B0 Offset: 0xE3E3B0 VA: 0xE3E3B0
	public float debugReplayDelta; // 0x38
	[HideInInspector] // RVA: 0xE3E3C0 Offset: 0xE3E3C0 VA: 0xE3E3C0
	public bool debugReplayMatch; // 0x3C
	[HideInInspector] // RVA: 0xE3E3D0 Offset: 0xE3E3D0 VA: 0xE3E3D0
	public bool debugReplayInput; // 0x3D
	[HideInInspector] // RVA: 0xE3E3E0 Offset: 0xE3E3E0 VA: 0xE3E3E0
	public bool debugReplayPause; // 0x3E
	[HideInInspector] // RVA: 0xE3E3F0 Offset: 0xE3E3F0 VA: 0xE3E3F0
	public bool debugNoOffsides; // 0x3F
	[HideInInspector] // RVA: 0xE3E400 Offset: 0xE3E400 VA: 0xE3E400
	public bool debugNoBotTackle; // 0x40
	[HideInInspector] // RVA: 0xE3E410 Offset: 0xE3E410 VA: 0xE3E410
	public bool debugNoBotSlide; // 0x41
	[HideInInspector] // RVA: 0xE3E420 Offset: 0xE3E420 VA: 0xE3E420
	public bool debugNoBotPass; // 0x42
	[HideInInspector] // RVA: 0xE3E430 Offset: 0xE3E430 VA: 0xE3E430
	public bool debugNoPassError; // 0x43
	[HideInInspector] // RVA: 0xE3E440 Offset: 0xE3E440 VA: 0xE3E440
	public bool debugNoSpaceballError; // 0x44
	[HideInInspector] // RVA: 0xE3E450 Offset: 0xE3E450 VA: 0xE3E450
	public bool debugNoCrossError; // 0x45
	[HideInInspector] // RVA: 0xE3E460 Offset: 0xE3E460 VA: 0xE3E460
	public bool debugNoCornerError; // 0x46
	[HideInInspector] // RVA: 0xE3E470 Offset: 0xE3E470 VA: 0xE3E470
	public bool debugNoLongballError; // 0x47
	[HideInInspector] // RVA: 0xE3E480 Offset: 0xE3E480 VA: 0xE3E480
	public bool debugNoShotError; // 0x48
	[HideInInspector] // RVA: 0xE3E490 Offset: 0xE3E490 VA: 0xE3E490
	public bool debugNoShotCurl; // 0x49
	private const bool markingDefault = True;
	[HideInInspector] // RVA: 0xE3E4A0 Offset: 0xE3E4A0 VA: 0xE3E4A0
	public bool debugMarkingEnabled; // 0x4A
	private const bool pressureDefault = True;
	[HideInInspector] // RVA: 0xE3E4B0 Offset: 0xE3E4B0 VA: 0xE3E4B0
	public bool debugPressurePOBEnabled; // 0x4B
	[HideInInspector] // RVA: 0xE3E4C0 Offset: 0xE3E4C0 VA: 0xE3E4C0
	public bool debugKnobbleBots; // 0x4C
	[HideInInspector] // RVA: 0xE3E4D0 Offset: 0xE3E4D0 VA: 0xE3E4D0
	public float debugAutoShadowPOBDist; // 0x50
	[HideInInspector] // RVA: 0xE3E4E0 Offset: 0xE3E4E0 VA: 0xE3E4E0
	public bool debugReplayMouseHeld; // 0x54
	private bool debugJoystickHeld; // 0x55
	private Vector3 debugJoystickBase; // 0x58
	[HideInInspector] // RVA: 0xE3E4F0 Offset: 0xE3E4F0 VA: 0xE3E4F0
	public float debugReplayMouseXpos; // 0x64
	[HideInInspector] // RVA: 0xE3E500 Offset: 0xE3E500 VA: 0xE3E500
	public bool debugSpeedThrough; // 0x68
	[HideInInspector] // RVA: 0xE3E510 Offset: 0xE3E510 VA: 0xE3E510
	public bool debugSpotHome; // 0x69
	[HideInInspector] // RVA: 0xE3E520 Offset: 0xE3E520 VA: 0xE3E520
	public int debugSpotType; // 0x6C
	[HideInInspector] // RVA: 0xE3E530 Offset: 0xE3E530 VA: 0xE3E530
	public bool debugForcePenalty; // 0x70
	[HideInInspector] // RVA: 0xE3E540 Offset: 0xE3E540 VA: 0xE3E540
	public bool debugDeadballSpeedup; // 0x71
	[HideInInspector] // RVA: 0xE3E550 Offset: 0xE3E550 VA: 0xE3E550
	public bool debugSpotSide; // 0x72
	[HideInInspector] // RVA: 0xE3E560 Offset: 0xE3E560 VA: 0xE3E560
	public bool debugDribbleVelocity; // 0x73
	[HideInInspector] // RVA: 0xE3E570 Offset: 0xE3E570 VA: 0xE3E570
	public bool debugTriggerShootout; // 0x74
	[HideInInspector] // RVA: 0xE3E580 Offset: 0xE3E580 VA: 0xE3E580
	public Slider debugReplayTimeSlider; // 0x78
	[HideInInspector] // RVA: 0xE3E590 Offset: 0xE3E590 VA: 0xE3E590
	public Toggle debugReplayToggle; // 0x80
	[HideInInspector] // RVA: 0xE3E5A0 Offset: 0xE3E5A0 VA: 0xE3E5A0
	public Toggle debugRestartToggle; // 0x88
	[HideInInspector] // RVA: 0xE3E5B0 Offset: 0xE3E5B0 VA: 0xE3E5B0
	public Toggle debugInputToggle; // 0x90
	[HideInInspector] // RVA: 0xE3E5C0 Offset: 0xE3E5C0 VA: 0xE3E5C0
	public Toggle debugTeamToggle; // 0x98
	[HideInInspector] // RVA: 0xE3E5D0 Offset: 0xE3E5D0 VA: 0xE3E5D0
	public Vector3 debugJoystick; // 0xA0
	[HideInInspector] // RVA: 0xE3E5E0 Offset: 0xE3E5E0 VA: 0xE3E5E0
	private int[] debugForceFouls; // 0xB0
	[HideInInspector] // RVA: 0xE3E5F0 Offset: 0xE3E5F0 VA: 0xE3E5F0
	private int debugForceInjuries; // 0xB8
	[HideInInspector] // RVA: 0xE3E600 Offset: 0xE3E600 VA: 0xE3E600
	public float[] debugPlayerSpeedScale; // 0xC0
	[HideInInspector] // RVA: 0xE3E610 Offset: 0xE3E610 VA: 0xE3E610
	public float debugGameSpeed; // 0xC8
	[HideInInspector] // RVA: 0xE3E620 Offset: 0xE3E620 VA: 0xE3E620
	private bool debugUseAheadTime; // 0xCC
	[HideInInspector] // RVA: 0xE3E630 Offset: 0xE3E630 VA: 0xE3E630
	public bool debugTestRotation; // 0xCD
	[HideInInspector] // RVA: 0xE3E640 Offset: 0xE3E640 VA: 0xE3E640
	public bool debugSelectAction; // 0xCE
	[HideInInspector] // RVA: 0xE3E650 Offset: 0xE3E650 VA: 0xE3E650
	private bool debugFormationsFromOppositionPositions; // 0xCF
	public const int testCorners = 0;
	public const int testThrowIns = 1;
	public const int testGoalKicks = 2;
	public const int giveAway = 3;
	[HideInInspector] // RVA: 0xE3E660 Offset: 0xE3E660 VA: 0xE3E660
	public bool oldDebugReplayMatch; // 0xD0
	[HideInInspector] // RVA: 0xE3E670 Offset: 0xE3E670 VA: 0xE3E670
	public bool olddebugReplayInput; // 0xD1
	[HideInInspector] // RVA: 0xE3E680 Offset: 0xE3E680 VA: 0xE3E680
	public bool debugShowPlayerNames; // 0xD2
	private float debugTimeScale; // 0xD4
	public int seed; // 0xD8
	public GameObject instantMatchObjects; // 0xE0
	public GameObject ballPrefab; // 0xE8
	public GameObject pitchPrefab; // 0xF0
	public GameObject medicPrefab; // 0xF8
	public GameObject physioPrefab; // 0x100
	public GameObject refereeCardPrefab; // 0x108
	private GameObject linesmanFlag; // 0x110
	private Cloth[] linesmanFlagCloths; // 0x118
	private Material refereeCardMaterial; // 0x120
	private GameObject refereeCardInstance; // 0x128
	public GameObject playerDetailsPrefab; // 0x130
	private PlayerModelGenerator playerGen; // 0x138
	private SeController.PlayerVisuals[] team1Players; // 0x140
	private SeController.PlayerVisuals[] team2Players; // 0x148
	private float highestPlayerSpeed; // 0x150
	private float lowestPlayerSpeed; // 0x154
	[HideInInspector] // RVA: 0xE3E690 Offset: 0xE3E690 VA: 0xE3E690
	public bool refereeActionStarted; // 0x158
	private int lastRefereeState; // 0x15C
	[HideInInspector] // RVA: 0xE3E6A0 Offset: 0xE3E6A0 VA: 0xE3E6A0
	public SeController.PlayerVisuals refereeVisual; // 0x160
	private int[] lastLinesmenStates; // 0x168
	[HideInInspector] // RVA: 0xE3E6B0 Offset: 0xE3E6B0 VA: 0xE3E6B0
	public SeController.PlayerVisuals[] linesmenVisuals; // 0x170
	private GameObject medic; // 0x178
	private bool physioVisible; // 0x180
	private int lastPhysioState; // 0x184
	[HideInInspector] // RVA: 0xE3E6C0 Offset: 0xE3E6C0 VA: 0xE3E6C0
	public SeController.PlayerVisuals physioVisual; // 0x188
	private GameObject ball; // 0x190
	public LineRenderer ballDebugLine; // 0x198
	private GameObject ballAhead; // 0x1A0
	private GameObject tvTarget; // 0x1A8
	private GameObject panoramicTarget; // 0x1B0
	private GameObject standTarget; // 0x1B8
	private GameObject realBall; // 0x1C0
	private GameObject pitch; // 0x1C8
	[HideInInspector] // RVA: 0xE3E6D0 Offset: 0xE3E6D0 VA: 0xE3E6D0
	public Transform ballVisual; // 0x1D0
	public Transform ballLookTarget; // 0x1D8
	private v3d ballPos; // 0x1E0
	private v3d ballPosFuture; // 0x1E8
	private v3d ballToGoalPos; // 0x1F0
	private const float CAMERA_GOAL_LOCK_DISTANCE = 256;
	private int homeFormationIndex; // 0x1F8
	private int awayFormationIndex; // 0x1FC
	private FormationPosData[] homeFormation; // 0x200
	private FormationPosData[] awayFormation; // 0x208
	private float width; // 0x210
	private float length; // 0x214
	private float zPos; // 0x218
	private const float REAL_PITCH_W_SCALE = 1;
	private const float REAL_PITCH_L_SCALE = 1;
	private const float REAL_PITCH_H_SCALE = 1;
	private const float REAL_PITCH_W_OFFSET = 0;
	private const float REAL_PITCH_L_OFFSET = 0;
	private const float REAL_PITCH_H_OFFSET = -0.05;
	public cSoccerEngine sm; // 0x220
	public cMatch match; // 0x228
	public bool matchRunning; // 0x230
	public float time; // 0x234
	private float deltaTime; // 0x238
	private float timeScale; // 0x23C
	private float eventTimeScale; // 0x240
	private Quaternion ballRot; // 0x244
	private bool enteringHighlight; // 0x254
	private float liveTime; // 0x258
	private int timeInt; // 0x25C
	private int timeIntPrev; // 0x260
	private bool matchPausing; // 0x264
	private bool matchPaused; // 0x265
	private bool matchControlsShown; // 0x266
	private int speedLevel; // 0x268
	private float[] matchSpeeds; // 0x270
	private float topSpeed; // 0x278
	public SeController.MatchViewType currentMatchView; // 0x27C
	public SeController.MatchViewType currentHighlightView; // 0x280
	public SeController.CameraMode currentCameraMode; // 0x284
	[HideInInspector] // RVA: 0xE3E6E0 Offset: 0xE3E6E0 VA: 0xE3E6E0
	public SeController.eReplayType replaysEnabled; // 0x288
	[HideInInspector] // RVA: 0xE3E6F0 Offset: 0xE3E6F0 VA: 0xE3E6F0
	public float lastReplayTime; // 0x28C
	[HideInInspector] // RVA: 0xE3E700 Offset: 0xE3E700 VA: 0xE3E700
	public float replayBeginTime; // 0x290
	[HideInInspector] // RVA: 0xE3E710 Offset: 0xE3E710 VA: 0xE3E710
	public bool replayRequested; // 0x294
	[HideInInspector] // RVA: 0xE3E720 Offset: 0xE3E720 VA: 0xE3E720
	public float replayEndTime; // 0x298
	[HideInInspector] // RVA: 0xE3E730 Offset: 0xE3E730 VA: 0xE3E730
	public float replayResetTime; // 0x29C
	[HideInInspector] // RVA: 0xE3E740 Offset: 0xE3E740 VA: 0xE3E740
	public SeController.eMatchReplayPhase currentReplayPhase; // 0x2A0
	private GameObject replayUIOverlay; // 0x2A8
	private bool prevInReplay; // 0x2B0
	private bool currInReplay; // 0x2B1
	[HideInInspector] // RVA: 0xE3E750 Offset: 0xE3E750 VA: 0xE3E750
	public bool shownTransitionAnimation; // 0x2B2
	[HideInInspector] // RVA: 0xE3E760 Offset: 0xE3E760 VA: 0xE3E760
	public SeController.eReplayCameraID replayPart1Camera; // 0x2B4
	[HideInInspector] // RVA: 0xE3E770 Offset: 0xE3E770 VA: 0xE3E770
	public SeController.eReplayCameraID replayPart2Camera; // 0x2B8
	[HideInInspector] // RVA: 0xE3E780 Offset: 0xE3E780 VA: 0xE3E780
	public bool replayGoalLocation; // 0x2BC
	private Vector2 matchViewTimes; // 0x2C0
	public int highlightMode; // 0x2C8
	public bool quickMatchShowingHighlight; // 0x2CC
	private bool quickMatchHighlightsEnabled; // 0x2CD
	private bool quickMatchReplaysEnabled; // 0x2CE
	private Button quickGoalsButton; // 0x2D0
	private Button quickReplaysButton; // 0x2D8
	private float lastEventTime; // 0x2E0
	private int lastEventCount; // 0x2E4
	public Sprite pauseIcon; // 0x2E8
	public Sprite playIcon; // 0x2F0
	public Sprite soundOnIcon; // 0x2F8
	public Sprite soundOffIcon; // 0x300
	public Sprite yellowCard; // 0x308
	public Sprite redCard; // 0x310
	public Sprite secondYellow; // 0x318
	public Sprite goalIcon; // 0x320
	private bool overviewModeOn; // 0x328
	private bool tacticsOn; // 0x329
	private bool playerStatsOn; // 0x32A
	private bool injuredPlayer; // 0x32B
	private bool playerSentOff; // 0x32C
	private bool shootout; // 0x32D
	[HideInInspector] // RVA: 0xE3E790 Offset: 0xE3E790 VA: 0xE3E790
	public GameObject overviewScreen; // 0x330
	private GameObject tacticsGameObject; // 0x338
	[HideInInspector] // RVA: 0xE3E7A0 Offset: 0xE3E7A0 VA: 0xE3E7A0
	public GameObject playerStatsScreen; // 0x340
	private GameObject tacticsControls; // 0x348
	[HideInInspector] // RVA: 0xE3E7B0 Offset: 0xE3E7B0 VA: 0xE3E7B0
	public GameObject matchControlButtons; // 0x350
	private GameObject topPanel; // 0x358
	private GameObject overviewModePanel; // 0x360
	private TacticsScreen tacticsScreen; // 0x368
	private GameObject quickMatchScreen; // 0x370
	private bool quickMatchScreenExists; // 0x378
	[HideInInspector] // RVA: 0xE3E7C0 Offset: 0xE3E7C0 VA: 0xE3E7C0
	public GameObject liveTable; // 0x380
	[HideInInspector] // RVA: 0xE3E7D0 Offset: 0xE3E7D0 VA: 0xE3E7D0
	public GameObject statistics; // 0x388
	[HideInInspector] // RVA: 0xE3E7E0 Offset: 0xE3E7E0 VA: 0xE3E7E0
	public GameObject liveScores; // 0x390
	[HideInInspector] // RVA: 0xE3E7F0 Offset: 0xE3E7F0 VA: 0xE3E7F0
	public GameObject allGames; // 0x398
	private GameObject matchViewControls; // 0x3A0
	private GameObject stats; // 0x3A8
	private GameObject statsPanel; // 0x3B0
	private GameObject quickMatchStatsPanel; // 0x3B8
	private GameObject matchStatsPanel; // 0x3C0
	private List<LiveScoresOutput> seLiveScores; // 0x3C8
	private LiveScoresOutput currentPlayerFixtureStats; // 0x3D0
	private List<LiveTableOutput> seLiveTable; // 0x3D8
	private List<LiveScoresOutput> seAllGames; // 0x3E0
	private int liveScoresCounter; // 0x3E8
	private CanvasGroup[] scoreboard; // 0x3F0
	private CanvasGroup commentaryBar; // 0x3F8
	private bool narrowScreen; // 0x400
	private const float SCOREBOARD_FADE_START = -30;
	private const float SCOREBOARD_FADE_DISTANCE = -3;
	private const float COMMENTARY_FADE_START = 25;
	private const float COMMENTARY_FADE_DISTANCE = 3;
	private const float NAME_FADE_START = 12;
	private const float NAME_FADE_DISTANCE = 1;
	private float commentaryBoxBackgroundAlpha; // 0x404
	private bool commBarFlashing; // 0x408
	private float flashTimer; // 0x40C
	private bool flashDimmed; // 0x410
	private cCommentaryRes lastComRes; // 0x418
	private SeController.MatchView currentView; // 0x420
	private SeController.MatchView lastView; // 0x424
	private SeController.MatchPerspective currentPerspective; // 0x428
	private string homeAway; // 0x430
	private bool tacticsAllowed; // 0x438
	private bool statsActive; // 0x439
	private Toggle overviewToggle; // 0x440
	private Color overviewOnColour; // 0x448
	private Color overviewOffColour; // 0x458
	private int currentCam; // 0x468
	private Camera[] cameras; // 0x470
	private int TOTAL_CAMERAS; // 0x478
	private bool showDebugMarkings; // 0x47C
	private bool halfTimeTacticsShown; // 0x47D
	private bool extraTimeTacticsShown; // 0x47E
	private bool extraHalfTimeTacticsShown; // 0x47F
	private bool matchStarted; // 0x480
	private bool firstCommentaryShown; // 0x481
	private bool matchIntroStarted; // 0x482
	private bool matchOutroStarted; // 0x483
	private bool matchFullTimeOutroStarted; // 0x484
	private bool matchHalfTimeOutroStarted; // 0x485
	private bool shootoutEndOutroStarted; // 0x486
	[HideInInspector] // RVA: 0xE3E800 Offset: 0xE3E800 VA: 0xE3E800
	public bool realPlayerSize; // 0x487
	private bool completedFirstUpdate; // 0x488
	private GameObject matchCanvas; // 0x490
	private Canvas matchOverlayCanvas; // 0x498
	private GameObject matchOverlay; // 0x4A0
	private GameObject matchControls; // 0x4A8
	private GameObject screenHolder; // 0x4B0
	private GameObject skipOverlay; // 0x4B8
	private GameObject homePlayersPanel; // 0x4C0
	private GameObject awayPlayersPanel; // 0x4C8
	private GameObject homePlayerTemplate; // 0x4D0
	private GameObject homePlayerSubTemplate; // 0x4D8
	private GameObject awayPlayerTemplate; // 0x4E0
	private GameObject awayPlayerSubTemplate; // 0x4E8
	private float timeSinceLastStatsUpdate; // 0x4F0
	private bool matchFinished; // 0x4F4
	private float matchFinishTime; // 0x4F8
	private MatchAudio matchAudio; // 0x500
	public SeFixtureInfo seFixInfo; // 0x508
	private FixtureKitHelper fixtureKitHelper; // 0x510
	private MatchTimeOfDay weatherController; // 0x518
	private GameObject match3DUI; // 0x520
	private GameObject canvasOverlay; // 0x528
	[HideInInspector] // RVA: 0xE3E810 Offset: 0xE3E810 VA: 0xE3E810
	public bool nightMatch; // 0x530
	public bool useFloodLights; // 0x531
	private bool isUltraThinScreen; // 0x532
	private float screenMargin; // 0x534
	private float desktopScreenWidth; // 0x538
	private float desktopScreenHeight; // 0x53C
	private bool desktopResizeStarted; // 0x540
	public Fixture g_matchday_nextfix; // 0x548
	private short managedClubID; // 0x550
	[HideInInspector] // RVA: 0xE3E820 Offset: 0xE3E820 VA: 0xE3E820
	public string HomeColour1; // 0x558
	[HideInInspector] // RVA: 0xE3E830 Offset: 0xE3E830 VA: 0xE3E830
	public string HomeColour2; // 0x560
	[HideInInspector] // RVA: 0xE3E840 Offset: 0xE3E840 VA: 0xE3E840
	public string AwayHomeColour1; // 0x568
	[HideInInspector] // RVA: 0xE3E850 Offset: 0xE3E850 VA: 0xE3E850
	public string AwayHomeColour2; // 0x570
	[HideInInspector] // RVA: 0xE3E860 Offset: 0xE3E860 VA: 0xE3E860
	public string AwayColour1; // 0x578
	[HideInInspector] // RVA: 0xE3E870 Offset: 0xE3E870 VA: 0xE3E870
	public string AwayColour2; // 0x580
	[HideInInspector] // RVA: 0xE3E880 Offset: 0xE3E880 VA: 0xE3E880
	public string HomeLogoFilename; // 0x588
	[HideInInspector] // RVA: 0xE3E890 Offset: 0xE3E890 VA: 0xE3E890
	public string AwayLogoFilename; // 0x590
	public ClubKitStyle homeKitStyle; // 0x598
	public ClubKitStyle awayHomeKitStyle; // 0x59C
	public ClubKitStyle awayKitStyle; // 0x5A0
	private RNG Random; // 0x5A8
	public TacticInfo seTacticInfo; // 0x5B0
	public TacticAction seTacticAction; // 0x5B8
	[SpaceAttribute] // RVA: 0xE3E8A0 Offset: 0xE3E8A0 VA: 0xE3E8A0
	[HeaderAttribute] // RVA: 0xE3E8A0 Offset: 0xE3E8A0 VA: 0xE3E8A0
	[SpaceAttribute] // RVA: 0xE3E8A0 Offset: 0xE3E8A0 VA: 0xE3E8A0
	[HeaderAttribute] // RVA: 0xE3E8A0 Offset: 0xE3E8A0 VA: 0xE3E8A0
	public bool debugBallMover; // 0x5C0
	public Vector3 ballMoverPos; // 0x5C4
	[SpaceAttribute] // RVA: 0xE3E920 Offset: 0xE3E920 VA: 0xE3E920
	private Vector3 adjPosVisual; // 0x5D0
	private float dampedCameraPosZ; // 0x5DC
	private float dampedCameraPosX; // 0x5E0
	private float dampedCamerRot; // 0x5E4
	private GameObject debugOptions; // 0x5E8
	private bool debugOptionsVisible; // 0x5F0
	private bool generatedSettings; // 0x5F1
	private Transform debugScrollArea; // 0x5F8
	private Transform debugVarsArea; // 0x600
	private GameObject matchEditScreen; // 0x608
	private bool inEditMode; // 0x610
	private bool tacticsOpen; // 0x611
	private Random globalRand; // 0x618
	public bool IsSpectator; // 0x620
	private bool isHome; // 0x621
	private bool flipPitch; // 0x622
	private bool swappedEnds; // 0x623
	[HideInInspector] // RVA: 0xE3E930 Offset: 0xE3E930 VA: 0xE3E930
	private cPlayer lastPlayerHoldingBall; // 0x628
	private int lastToControl; // 0x630
	private int lastTeamControlling; // 0x634
	[HideInInspector] // RVA: 0xE3E940 Offset: 0xE3E940 VA: 0xE3E940
	public bool dribbling; // 0x638
	[HideInInspector] // RVA: 0xE3E950 Offset: 0xE3E950 VA: 0xE3E950
	private int lastPlayerOnBall; // 0x63C
	private float cameraSmoothness; // 0x640
	private float ballHeightMultiplier; // 0x644
	[HideInInspector] // RVA: 0xE3E960 Offset: 0xE3E960 VA: 0xE3E960
	public GameObject transformHelper; // 0x648
	[HideInInspector] // RVA: 0xE3E970 Offset: 0xE3E970 VA: 0xE3E970
	public GameObject transformHelper2; // 0x650
	[HideInInspector] // RVA: 0xE3E980 Offset: 0xE3E980 VA: 0xE3E980
	public GameObject transformHelper3; // 0x658
	public GameObject crowdLookTarget; // 0x660
	public SeController.ObjectBeingControlled controlledObject; // 0x668
	public static SeController instance; // 0x8
	private string[] teamStrings; // 0x670
	private GameObject homeStaticGoalNetting; // 0x678
	private GameObject homeDynamicGoalNetting; // 0x680
	private GameObject awayStaticGoalNetting; // 0x688
	private GameObject awayDynamicGoalNetting; // 0x690
	private GameObject positiveGoalDirReplayAimer; // 0x698
	private GameObject negativeGoalDirReplayAimer; // 0x6A0
	private Text homeScoreText; // 0x6A8
	private Text awayScoreText; // 0x6B0
	private Text homeScoreOverviewText; // 0x6B8
	private Text awayScoreOverviewText; // 0x6C0
	private Text homeQuickScoreText; // 0x6C8
	private Text awayQuickScoreText; // 0x6D0
	private GameObject playArrow; // 0x6D8
	private bool inDeadballSpeedup; // 0x6E0
	private bool enteredRealtime; // 0x6E1
	private bool enteringRealtime; // 0x6E2
	[HideInInspector] // RVA: 0xE3E990 Offset: 0xE3E990 VA: 0xE3E990
	public static Vector3 localPos; // 0x10
	[HideInInspector] // RVA: 0xE3E9A0 Offset: 0xE3E9A0 VA: 0xE3E9A0
	public static Vector3 localEuler; // 0x1C
	[HideInInspector] // RVA: 0xE3E9B0 Offset: 0xE3E9B0 VA: 0xE3E9B0
	public static Vector3 localScale; // 0x28
	[HideInInspector] // RVA: 0xE3E9C0 Offset: 0xE3E9C0 VA: 0xE3E9C0
	public static float UnityDeltaTime; // 0x34
	public static readonly v3d centerSpotPos; // 0x38
	private bool skipButtonPressed; // 0x6E3
	private bool skipActionPerformed; // 0x6E4
	private bool skipButtonShown; // 0x6E5
	private SeController.SkipReason currentSkip; // 0x6E8
	private Vector3 adjPosAhead; // 0x6EC
	private Vector3 adjPos; // 0x6F8
	private string matchDataProjectFilePath; // 0x708
	private Sprite homeClubLogoSprite; // 0x710
	private Sprite awayClubLogoSprite; // 0x718
	private Game fakeGame; // 0x720
	private StadiumCrowd stadiumCrowd; // 0x728
	private StadiumGenerator stadiumController; // 0x730
	public Texture2D defaultBadge; // 0x738
	private Texture2D homeBadge; // 0x740
	private Texture2D awayBadge; // 0x748
	private Texture2D leagueBadge; // 0x750
	private Texture2D homeSponsor; // 0x758
	private Texture2D awaySponsor; // 0x760
	public Texture2D defaultSponsor; // 0x768
	public Texture2D defaultLogo; // 0x770
	public List<AnimationClip> playerIdles; // 0x778
	private double currentPlayerRandomIdle; // 0x780
	public cTactics homeTactics; // 0x788
	public cTactics awayTactics; // 0x790
	private const float TACTICS_SAMPLE_RATE = 1;
	private float tacticsSampleTime; // 0x798
	public cPlayer homeCaptain; // 0x7A0
	public cPlayer awayCaptain; // 0x7A8
	private bool started; // 0x7B0
	private bool madeSub; // 0x7B1
	private bool goalFixture; // 0x7B2
	private cPlayer player1; // 0x7B8
	private cPlayer player; // 0x7C0
	private v3d pos; // 0x7C8
	private cTeam team1; // 0x7D0
	private cTeam currentTeam; // 0x7D8
	private cTeam teamNotInPlay; // 0x7E0
	private bool onBallSoon; // 0x7E8
	private IKControl.IKLookTarget intendedIKLookTarget; // 0x7EC
	private Transform intendedLookTarget; // 0x7F0
	private bool forceLookTargetSet; // 0x7F8
	private float homeCD1; // 0x7FC
	private float homeCD2; // 0x800
	private float awayCD1; // 0x804
	private float awayCD2; // 0x808
	private int homeCD1Pl; // 0x80C
	private int homeCD2Pl; // 0x810
	private int awayCD1Pl; // 0x814
	private int awayCD2Pl; // 0x818
	private float ballRelativePosition; // 0x81C
	private float crowdStandDistance; // 0x820
	private float crowdSitDistance; // 0x824
	private float ballDistanceToGoal; // 0x828
	private float crowdStandRadius; // 0x82C
	private float crowdSitRadius; // 0x830
	public cManyMatches manyMatches; // 0x838
	private bool setupStatsObjects; // 0x840
	private static cPlayerStats[] homePlayers; // 0x40
	private static cPlayerStats[] awayPlayers; // 0x48
	private SeController.cVisualPlayerStats[] liveHomePlayers; // 0x848
	private SeController.cVisualPlayerStats[] liveAwayPlayers; // 0x850
	private const string EMPTY_STAT_STRING = "-";
	private ScrollRect homeQuickEvents; // 0x858
	private ScrollRect awayQuickEvents; // 0x860
	private bool setupQuickEventScrollRects; // 0x868
	private int numElements; // 0x86C
	private GameObject debugSliderRow; // 0x870
	private GameObject debugBoolRow; // 0x878
	private GameObject debugDividerRow; // 0x880
	private GameObject debugPrintRow; // 0x888
	private GameObject debugPrintMultiline; // 0x890
	private GameObject debugDropdownRow; // 0x898
	private GameObject debugButtonRow; // 0x8A0
	public Dictionary<int, Slider> sliders; // 0x8A8
	private Dictionary<int, Toggle> toggles; // 0x8B0
	private Dictionary<int, Dropdown> dropdowns; // 0x8B8
	private Dictionary<int, Text> vars; // 0x8C0
	private Dictionary<string, float> animationDelays; // 0x8C8
	private Dictionary<string, float> animationSpeeds; // 0x8D0
	private float cameraSpeedSmoothing; // 0x8D8
	private float cameraSpeedChange; // 0x8DC
	private Vector4 currentViewportLimits; // 0x8E0
	private bool isSpecialCameraCase; // 0x8F0
	private float cameraTargetSpeed; // 0x8F4
	private bool penaltyCamSetUp; // 0x8F8
	private MatchCamera currentPenaltyCam; // 0x900
	private int penDir; // 0x908
	private const float REPLAY_START_DELAY = 3;
	private const float REPLAY_PART_1_DURATION = 9;
	private const float REPLAY_PART_2_DURATION = 7;
	private cPlayer currCaptain; // 0x910

	// Properties
	public int[] DebugForceFouls { get; }
	public int DebugForceInjuries { get; }
	public bool UseNewF2B { get; }
	[HideInInspector] // RVA: 0xE6AFD0 Offset: 0xE6AFD0 VA: 0xE6AFD0
	public float TimeScale { get; }
	public bool IsMatchPaused { get; }
	public int SpeedLevel { get; }
	public bool IsInReplay { get; }
	public Vector2 MatchViewTimes { get; }
	public bool InFastMode { get; }
	public bool AllowQuickMatchReplays { get; }
	public bool HasFinishedMatch { get; }
	public FixtureKitHelper FixtureKitHelper { get; }
	public bool InEditMode { get; }
	public bool IsHome { get; set; }
	public StadiumGenerator StadiumController { get; }
	public Texture2D HomeBadge { get; }
	public Texture2D AwayBadge { get; }
	public Texture2D LeagueBadge { get; }
	public Texture2D HomeSponsor { get; }
	public Texture2D AwaySponsor { get; }
	public cTactics YourTactics { get; }
	public cTactics OppTactics { get; }
	public bool Started { get; }

	// Methods

	// RVA: 0x1062198 Offset: 0x1062198 VA: 0x1062198
	public int[] get_DebugForceFouls() { }

	// RVA: 0x10621A0 Offset: 0x10621A0 VA: 0x10621A0
	public int get_DebugForceInjuries() { }

	// RVA: 0x10621A8 Offset: 0x10621A8 VA: 0x10621A8
	public bool get_UseNewF2B() { }

	// RVA: 0x10621B0 Offset: 0x10621B0 VA: 0x10621B0
	public float get_TimeScale() { }

	// RVA: 0x10621C0 Offset: 0x10621C0 VA: 0x10621C0
	public bool get_IsMatchPaused() { }

	// RVA: 0x10621C8 Offset: 0x10621C8 VA: 0x10621C8
	public int get_SpeedLevel() { }

	// RVA: 0x10621D0 Offset: 0x10621D0 VA: 0x10621D0
	public bool get_IsInReplay() { }

	// RVA: 0x10621E0 Offset: 0x10621E0 VA: 0x10621E0
	public Vector2 get_MatchViewTimes() { }

	// RVA: 0x10621EC Offset: 0x10621EC VA: 0x10621EC
	public bool get_InFastMode() { }

	// RVA: 0x1062210 Offset: 0x1062210 VA: 0x1062210
	public bool get_AllowQuickMatchReplays() { }

	// RVA: 0x1062218 Offset: 0x1062218 VA: 0x1062218
	public bool get_HasFinishedMatch() { }

	// RVA: 0x1062220 Offset: 0x1062220 VA: 0x1062220
	public FixtureKitHelper get_FixtureKitHelper() { }

	// RVA: 0x1062228 Offset: 0x1062228 VA: 0x1062228
	public bool get_InEditMode() { }

	// RVA: 0x1062230 Offset: 0x1062230 VA: 0x1062230
	public bool get_IsHome() { }

	// RVA: 0x1062238 Offset: 0x1062238 VA: 0x1062238
	public void set_IsHome(bool value) { }

	// RVA: 0x1062250 Offset: 0x1062250 VA: 0x1062250
	public StadiumGenerator get_StadiumController() { }

	// RVA: 0x1062258 Offset: 0x1062258 VA: 0x1062258
	public Texture2D get_HomeBadge() { }

	// RVA: 0x1062260 Offset: 0x1062260 VA: 0x1062260
	public Texture2D get_AwayBadge() { }

	// RVA: 0x1062268 Offset: 0x1062268 VA: 0x1062268
	public Texture2D get_LeagueBadge() { }

	// RVA: 0x1062270 Offset: 0x1062270 VA: 0x1062270
	public Texture2D get_HomeSponsor() { }

	// RVA: 0x1062278 Offset: 0x1062278 VA: 0x1062278
	public Texture2D get_AwaySponsor() { }

	// RVA: 0x1062280 Offset: 0x1062280 VA: 0x1062280
	public cTactics get_YourTactics() { }

	// RVA: 0x10622EC Offset: 0x10622EC VA: 0x10622EC
	public cTactics get_OppTactics() { }

	// RVA: 0x1062358 Offset: 0x1062358 VA: 0x1062358
	public bool get_Started() { }

	// RVA: 0x1062360 Offset: 0x1062360 VA: 0x1062360
	private void Awake() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4D0B4 Offset: 0xE4D0B4 VA: 0xE4D0B4
	// RVA: 0x106699C Offset: 0x106699C VA: 0x106699C
	private IEnumerator AsyncStart2() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4D118 Offset: 0xE4D118 VA: 0xE4D118
	// RVA: 0x1062570 Offset: 0x1062570 VA: 0x1062570
	private IEnumerator AsyncStart1() { }

	// RVA: 0x10625E0 Offset: 0x10625E0 VA: 0x10625E0
	private void StartSeController() { }

	// RVA: 0x106AB04 Offset: 0x106AB04 VA: 0x106AB04
	private void GeneratePlayerModel(ref SeController.PlayerVisuals visual, SeFixtureInfo.SePlayerInfo player, SeController.PitchPlayerType type, string badgePath, short clubID = 0) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4D17C Offset: 0xE4D17C VA: 0xE4D17C
	// RVA: 0x107037C Offset: 0x107037C VA: 0x107037C
	private IEnumerator DisableAnimatorLater(Animator animator) { }

	// RVA: 0x1066A0C Offset: 0x1066A0C VA: 0x1066A0C
	public void SetMatchProperties() { }

	// RVA: 0x10703EC Offset: 0x10703EC VA: 0x10703EC
	public void LoadBackToMainMenu() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4D1E0 Offset: 0xE4D1E0 VA: 0xE4D1E0
	// RVA: 0x10705F0 Offset: 0x10705F0 VA: 0x10705F0
	private IEnumerator LoadBackToMainScene() { }

	// RVA: 0x106B51C Offset: 0x106B51C VA: 0x106B51C
	public void initMatch(SeFixtureInfo fixInfo) { }

	// RVA: 0x1070650 Offset: 0x1070650 VA: 0x1070650
	public void changeHomeFormation(int formationIndex) { }

	// RVA: 0x1070654 Offset: 0x1070654 VA: 0x1070654
	public void changeAwayFormation(int formationIndex) { }

	// RVA: 0x1070658 Offset: 0x1070658 VA: 0x1070658
	public v3d GetPlayerPosition(cPlayer player, float liveTime) { }

	// RVA: 0x1070678 Offset: 0x1070678 VA: 0x1070678
	public static Vector3 pitchToScreen(v3d v, bool useHeight = False) { }

	// RVA: 0x1070724 Offset: 0x1070724 VA: 0x1070724
	public static Vector3 pitchToScreen(Vector3 v, bool useHeight = False, bool makeNew = True) { }

	// RVA: 0x1070858 Offset: 0x1070858 VA: 0x1070858
	private SeController.PlayerVisuals getPlayerFromIndex(int team, int index) { }

	// RVA: 0x10708A0 Offset: 0x10708A0 VA: 0x10708A0
	private string GetTeamTypeString(bool isHome) { }

	// RVA: 0x10708FC Offset: 0x10708FC VA: 0x10708FC
	public void slowDebug() { }

	// RVA: 0x1070908 Offset: 0x1070908 VA: 0x1070908
	public void debugSetName(GameObject player, string text) { }

	// RVA: 0x1070A60 Offset: 0x1070A60 VA: 0x1070A60
	public float debugReplay(float timeScale, float dt) { }

	// RVA: 0x107103C Offset: 0x107103C VA: 0x107103C
	public void debugPrint() { }

	// RVA: 0x10710E8 Offset: 0x10710E8 VA: 0x10710E8
	public void debugMatchEnd() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4D244 Offset: 0xE4D244 VA: 0xE4D244
	// RVA: 0x107153C Offset: 0x107153C VA: 0x107153C
	private IEnumerator ResizeDesktopScreen() { }

	// RVA: 0x10684B8 Offset: 0x10684B8 VA: 0x10684B8
	private void AddStartGameDrawPoints() { }

	// RVA: 0x10715AC Offset: 0x10715AC VA: 0x10715AC
	private void UpdateLiveTableStats(int index) { }

	// RVA: 0x1072214 Offset: 0x1072214 VA: 0x1072214
	private void UpdateLiveScore(int minute, float time) { }

	// RVA: 0x10744EC Offset: 0x10744EC VA: 0x10744EC
	private void Update() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4D2A8 Offset: 0xE4D2A8 VA: 0xE4D2A8
	// RVA: 0x107E8F8 Offset: 0x107E8F8 VA: 0x107E8F8
	private IEnumerator ShowMatchOverDialog(float delay) { }

	// RVA: 0x107F1E4 Offset: 0x107F1E4 VA: 0x107F1E4
	public void UpdateAllPlayersVisbility() { }

	// RVA: 0x107E62C Offset: 0x107E62C VA: 0x107E62C
	private void UpdateRefAndLinesmmenVisibility() { }

	// RVA: 0x107BFF4 Offset: 0x107BFF4 VA: 0x107BFF4
	private bool YourTeamInPossession() { }

	// RVA: 0x107F768 Offset: 0x107F768 VA: 0x107F768
	public void ChangeEnds() { }

	// RVA: 0x107F778 Offset: 0x107F778 VA: 0x107F778
	public void liveUpdate(cState state) { }

	// RVA: 0x107C068 Offset: 0x107C068 VA: 0x107C068
	private void UpdateAllPlayers() { }

	// RVA: 0x10824A8 Offset: 0x10824A8 VA: 0x10824A8
	private void ClampPlayers() { }

	// RVA: 0x10820A0 Offset: 0x10820A0 VA: 0x10820A0
	public bool IsFreeBall() { }

	// RVA: 0x1082818 Offset: 0x1082818 VA: 0x1082818
	public bool IsPass() { }

	// RVA: 0x1082854 Offset: 0x1082854 VA: 0x1082854
	public void MakePlayerShoot(cPlayer player) { }

	// RVA: 0x10828BC Offset: 0x10828BC VA: 0x10828BC
	public void ResetMainAnimatorLayer(cPlayer player) { }

	// RVA: 0x1082924 Offset: 0x1082924 VA: 0x1082924
	public void MakePlayerPass(cPlayer player, float power) { }

	// RVA: 0x10829B8 Offset: 0x10829B8 VA: 0x10829B8
	public void MakePlayerTackle(cPlayer player) { }

	// RVA: 0x10821D0 Offset: 0x10821D0 VA: 0x10821D0
	public void MakePlayerStopCelebrating(cPlayer player) { }

	// RVA: 0x1082A70 Offset: 0x1082A70 VA: 0x1082A70
	public void MakePlayerDoCelebration(cPlayer player, cSoccerEngine.celebTypes type) { }

	// RVA: 0x1082DF0 Offset: 0x1082DF0 VA: 0x1082DF0
	public void MakePlayerDoFlourish(cPlayer player, cSoccerEngine.flourishTypes flourishType) { }

	// RVA: 0x1082FB0 Offset: 0x1082FB0 VA: 0x1082FB0
	public void MakePlayerDoBackgroundFlourish(cPlayer player, cSoccerEngine.backgroundFlourishTypes flourishType) { }

	// RVA: 0x10821A0 Offset: 0x10821A0 VA: 0x10821A0
	public void MakePlayerUpset(cPlayer player, bool repeat = False) { }

	// RVA: 0x10830E4 Offset: 0x10830E4 VA: 0x10830E4
	private void RandomiseDisappointment(Animator playerAnimator, bool repeat = False) { }

	// RVA: 0x1082294 Offset: 0x1082294 VA: 0x1082294
	public void MakePlayerStopBeingUpset(cPlayer player) { }

	// RVA: 0x1082304 Offset: 0x1082304 VA: 0x1082304
	public void MakePlayerClap(cPlayer player, bool high = False) { }

	// RVA: 0x10823B8 Offset: 0x10823B8 VA: 0x10823B8
	public void MakePlayerStopClapping(cPlayer player) { }

	// RVA: 0x1083290 Offset: 0x1083290 VA: 0x1083290
	public void MakePlayerStandingHeader(cPlayer player) { }

	// RVA: 0x10832F8 Offset: 0x10832F8 VA: 0x10832F8
	public void MakePlayerJumpingHeader(cPlayer player) { }

	// RVA: 0x10833C0 Offset: 0x10833C0 VA: 0x10833C0
	public void MakePlayerVolley(cPlayer player) { }

	// RVA: 0x1083428 Offset: 0x1083428 VA: 0x1083428
	public void MakePlayerControlBall(cPlayer player) { }

	// RVA: 0x10834F8 Offset: 0x10834F8 VA: 0x10834F8
	public void MakePlayerThrowIn(cPlayer player) { }

	// RVA: 0x1083560 Offset: 0x1083560 VA: 0x1083560
	public void MakePlayerDropKick(cPlayer player) { }

	// RVA: 0x10835C8 Offset: 0x10835C8 VA: 0x10835C8
	public void MakePlayerLongThrow(cPlayer player) { }

	// RVA: 0x1083630 Offset: 0x1083630 VA: 0x1083630
	public void MakePlayerShortThrow(cPlayer player) { }

	// RVA: 0x1083698 Offset: 0x1083698 VA: 0x1083698
	public void MakePlayerWallJump(cPlayer player) { }

	// RVA: 0x1083700 Offset: 0x1083700 VA: 0x1083700
	public void MakeKeeperGetUp(cPlayer player) { }

	// RVA: 0x108376C Offset: 0x108376C VA: 0x108376C
	public void MakePlayerFallOver(cPlayer player) { }

	// RVA: 0x1082428 Offset: 0x1082428 VA: 0x1082428
	public void SetPlayerFouledState(cPlayer player, bool fouled) { }

	// RVA: 0x10837D4 Offset: 0x10837D4 VA: 0x10837D4
	public void SetPlayerInjured(cPlayer player) { }

	// RVA: 0x1082120 Offset: 0x1082120 VA: 0x1082120
	public void SetPlayerReadyToAct(cPlayer player, bool ready) { }

	// RVA: 0x1083848 Offset: 0x1083848 VA: 0x1083848
	public void MakePlayerJumpToSave(cPlayer player) { }

	// RVA: 0x10838B0 Offset: 0x10838B0 VA: 0x10838B0
	public void MakePlayerDiveHigh(cPlayer player, bool diveLeft = False) { }

	// RVA: 0x108395C Offset: 0x108395C VA: 0x108395C
	public void MakePlayerDiveMid(cPlayer player, bool diveLeft = False) { }

	// RVA: 0x1083A08 Offset: 0x1083A08 VA: 0x1083A08
	public void MakePlayerDiveLow(cPlayer player, bool diveLeft = False) { }

	// RVA: 0x1083AB4 Offset: 0x1083AB4 VA: 0x1083AB4
	public void MakePlayerPrepare(cPlayer player, v3d pos, bool diveLeft = False) { }

	// RVA: 0x1083B50 Offset: 0x1083B50 VA: 0x1083B50
	public void MakePlayerDive(cPlayer player, v3d pos, bool diveLeft = False) { }

	// RVA: 0x1083C74 Offset: 0x1083C74 VA: 0x1083C74
	public void MakePlayerStandingSave(cPlayer player, bool diveLeft = False) { }

	// RVA: 0x1083D10 Offset: 0x1083D10 VA: 0x1083D10
	public void MakePlayerCatchHigh(cPlayer player) { }

	// RVA: 0x1083D78 Offset: 0x1083D78 VA: 0x1083D78
	public void MakePlayerCatchMid(cPlayer player) { }

	// RVA: 0x1083DE0 Offset: 0x1083DE0 VA: 0x1083DE0
	public void MakePlayerCatchLow(cPlayer player) { }

	// RVA: 0x107E5B0 Offset: 0x107E5B0 VA: 0x107E5B0
	private void UpdateCrowd() { }

	// RVA: 0x1083E48 Offset: 0x1083E48 VA: 0x1083E48
	private void UpdateCrowdTeam(StadiumCrowd.Team crowdTeam, string you, string opp) { }

	// RVA: 0x106EB0C Offset: 0x106EB0C VA: 0x106EB0C
	private void UpdateEvents() { }

	// RVA: 0x108472C Offset: 0x108472C VA: 0x108472C
	private void SwitchToReplayCamera(SeController.eReplayCameraID replayCam) { }

	// RVA: 0x1084C58 Offset: 0x1084C58 VA: 0x1084C58
	public float CurrentTimeThisState() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4D30C Offset: 0xE4D30C VA: 0xE4D30C
	// RVA: 0x107906C Offset: 0x107906C VA: 0x107906C
	public IEnumerator PauseGame() { }

	// RVA: 0x1078E58 Offset: 0x1078E58 VA: 0x1078E58
	public void UnPauseGame() { }

	// RVA: 0x1084D28 Offset: 0x1084D28 VA: 0x1084D28
	public void ToggleSound() { }

	// RVA: 0x1084E30 Offset: 0x1084E30 VA: 0x1084E30
	public void BackButton() { }

	// RVA: 0x106B28C Offset: 0x106B28C VA: 0x106B28C
	public Transform GetOppositionGoalTransform(string homeAway, bool far = False) { }

	// RVA: 0x1084E94 Offset: 0x1084E94 VA: 0x1084E94
	public Transform GetClosestGoalToBall() { }

	// RVA: 0x1084F40 Offset: 0x1084F40 VA: 0x1084F40
	public GameObject DrawDebugPoint(SeController.pitchDebugPoint pitchDebugPoint, bool transparent = False) { }

	// RVA: 0x1085128 Offset: 0x1085128 VA: 0x1085128
	public void DrawGoalDebugPoints() { }

	// RVA: 0x108585C Offset: 0x108585C VA: 0x108585C
	public void speedButton() { }

	// RVA: 0x1085984 Offset: 0x1085984 VA: 0x1085984
	public void highlightButton(int mode) { }

	// RVA: 0x10699A0 Offset: 0x10699A0 VA: 0x10699A0
	public void SetupMatchControls() { }

	// RVA: 0x1078C74 Offset: 0x1078C74 VA: 0x1078C74
	public void SetMatchControlsVisible(bool visible) { }

	// RVA: 0x107EC14 Offset: 0x107EC14 VA: 0x107EC14
	private void CheckForcedTactics() { }

	// RVA: 0x1085E3C Offset: 0x1085E3C VA: 0x1085E3C
	private void RemoveShadow(int playerID) { }

	// RVA: 0x1085F8C Offset: 0x1085F8C VA: 0x1085F8C
	private void ConfirmTacticChanges(int homeClubID) { }

	// RVA: 0x10864D8 Offset: 0x10864D8 VA: 0x10864D8
	private void ResetTacticBtnOnclick() { }

	// RVA: 0x1086568 Offset: 0x1086568 VA: 0x1086568
	private void CancelTacticsChanges() { }

	// RVA: 0x1084E90 Offset: 0x1084E90 VA: 0x1084E90
	public void CloseTactics() { }

	// RVA: 0x1086858 Offset: 0x1086858 VA: 0x1086858
	public bool IsTacticsOpen() { }

	// RVA: 0x106C614 Offset: 0x106C614 VA: 0x106C614
	private void SetUpSideBar() { }

	// RVA: 0x1086860 Offset: 0x1086860 VA: 0x1086860
	private void ChangeOverView(SeController.StatsView statsView) { }

	// RVA: 0x1069374 Offset: 0x1069374 VA: 0x1069374
	private void ChangeView(SeController.MatchView matchView, bool manuallyChanged = False) { }

	// RVA: 0x1086C14 Offset: 0x1086C14 VA: 0x1086C14
	private void ShowStatsOverlay() { }

	// RVA: 0x1084CE8 Offset: 0x1084CE8 VA: 0x1084CE8
	private void HideStatsOverlay() { }

	// RVA: 0x1084278 Offset: 0x1084278 VA: 0x1084278
	private void CheckOverviewForReenable() { }

	// RVA: 0x106B6E4 Offset: 0x106B6E4 VA: 0x106B6E4
	private void InitMatchOverlay(SeFixtureInfo fixInfo) { }

	// RVA: 0x106C8B8 Offset: 0x106C8B8 VA: 0x106C8B8
	private void InitMatchStatsView(SeFixtureInfo fixInfo) { }

	// RVA: 0x1086C58 Offset: 0x1086C58 VA: 0x1086C58
	private void InitOverview(SeFixtureInfo fixInfo) { }

	// RVA: 0x107AF60 Offset: 0x107AF60 VA: 0x107AF60
	private bool CheckForShootout(int state) { }

	// RVA: 0x106DFB8 Offset: 0x106DFB8 VA: 0x106DFB8
	private void InitPlayerStatsView(SeFixtureInfo fixInfo) { }

	// RVA: 0x107AFE0 Offset: 0x107AFE0 VA: 0x107AFE0
	private void UpdatePlayerStats() { }

	// RVA: 0x1086F68 Offset: 0x1086F68 VA: 0x1086F68
	private void SetPlayerStatsCardimage(cPlayerStats player, Transform playerRow) { }

	// RVA: 0x1072468 Offset: 0x1072468 VA: 0x1072468
	private void DrawLiveGoalEvent(int minute) { }

	// RVA: 0x1068CE8 Offset: 0x1068CE8 VA: 0x1068CE8
	private void DrawAllCurrentGamesPlayed() { }

	// RVA: 0x1068834 Offset: 0x1068834 VA: 0x1068834
	private void DrawLeagueTablesTesting(bool continentalCup) { }

	// RVA: 0x108707C Offset: 0x108707C VA: 0x108707C
	private void drawLeagueRow(GameObject currRow, short ClubID, int index, int pos) { }

	// RVA: 0x1074034 Offset: 0x1074034 VA: 0x1074034
	private void UpDateAllCurrentGamesPlayed(int minute, float time) { }

	// RVA: 0x10814F0 Offset: 0x10814F0 VA: 0x10814F0
	private void UpdateLivetable(short[] ClubID, int livesScoresIndex, bool continentalCup) { }

	// RVA: 0x10731D8 Offset: 0x10731D8 VA: 0x10731D8
	private void UpdateLivetable(short[] ClubID, int livesScoresIndex) { }

	// RVA: 0x108754C Offset: 0x108754C VA: 0x108754C
	private void DrawleaguePositionChange(GameObject currRow, int index, bool firstDraw) { }

	// RVA: 0x1080AA4 Offset: 0x1080AA4 VA: 0x1080AA4
	private void CreateMatchEventUI(string team, int playerIx, int state, int goalType = 0) { }

	// RVA: 0x108043C Offset: 0x108043C VA: 0x108043C
	private void UpdateMatchEvents(string team, int playerIx, string state, int goalType = 0) { }

	// RVA: 0x107AF78 Offset: 0x107AF78 VA: 0x107AF78
	private void updateMatchStats() { }

	// RVA: 0x10877BC Offset: 0x10877BC VA: 0x10877BC
	private void UpdateStatsPanel(Transform statsPanel) { }

	// RVA: 0x1088664 Offset: 0x1088664 VA: 0x1088664
	private void UpdateCameraZoom() { }

	// RVA: 0x1088368 Offset: 0x1088368 VA: 0x1088368
	private void updateStatsBarWidth(GameObject statBar, float homeValue, float awayValue) { }

	// RVA: 0x1088738 Offset: 0x1088738 VA: 0x1088738
	private void NextCamera() { }

	// RVA: 0x10887C4 Offset: 0x10887C4 VA: 0x10887C4
	private void ShowTopCam() { }

	// RVA: 0x1088924 Offset: 0x1088924 VA: 0x1088924
	private void DrawCurrentCam() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4D370 Offset: 0xE4D370 VA: 0xE4D370
	// RVA: 0x1088A94 Offset: 0x1088A94 VA: 0x1088A94
	private IEnumerator AdjustLast5PossesionForDesktop() { }

	// RVA: 0x1088AF4 Offset: 0x1088AF4 VA: 0x1088AF4
	public void SettingsToggled() { }

	// RVA: 0x1088BEC Offset: 0x1088BEC VA: 0x1088BEC
	public void OpenMatchEditor() { }

	// RVA: 0x1088CF0 Offset: 0x1088CF0 VA: 0x1088CF0
	public void CloseMatchEditor() { }

	// RVA: 0x10790F8 Offset: 0x10790F8 VA: 0x10790F8
	public void UpdateRuntimeVars() { }

	// RVA: 0x1089090 Offset: 0x1089090 VA: 0x1089090
	public Slider EditableSlider(string varName, ref float varUsed, float minVal, float maxVal) { }

	// RVA: 0x1088E4C Offset: 0x1088E4C VA: 0x1088E4C
	private Toggle EditableBool(string varName, ref bool varUsed) { }

	// RVA: 0x1089404 Offset: 0x1089404 VA: 0x1089404
	private void EditableTitle(string text) { }

	// RVA: 0x1089AF4 Offset: 0x1089AF4 VA: 0x1089AF4
	private void WatchVar(string varName, string var) { }

	// RVA: 0x1089D34 Offset: 0x1089D34 VA: 0x1089D34
	private void WatchVarMultiline(string varName, string var) { }

	// RVA: 0x1089554 Offset: 0x1089554 VA: 0x1089554
	private Dropdown EditableDropdown(string varName, string[] dropdownOptions, ref int valueUpdated) { }

	// RVA: 0x10898EC Offset: 0x10898EC VA: 0x10898EC
	private Button EditableButton(string buttonText, Action methodToRun) { }

	// RVA: 0x1089F28 Offset: 0x1089F28 VA: 0x1089F28
	public void DrawCircleOnPitch(v3d pos, float radius, float timeVisible = 2) { }

	// RVA: 0x108A0F8 Offset: 0x108A0F8 VA: 0x108A0F8
	public v3d GetPointOnCircle(v3d center, float radius, float delta, float angle) { }

	// RVA: 0x108A1E0 Offset: 0x108A1E0 VA: 0x108A1E0
	public SeController.PlayerVisuals GetPlayerVisual(int playerNum, bool homeTeam) { }

	// RVA: 0x108A22C Offset: 0x108A22C VA: 0x108A22C
	public cPlayer GetPlayerOnBall() { }

	// RVA: 0x108A2B8 Offset: 0x108A2B8 VA: 0x108A2B8
	public cPlayer GetNextPlayerOnBall() { }

	// RVA: 0x108A344 Offset: 0x108A344 VA: 0x108A344
	public SeController.PlayerVisuals GetPlayerOnBallVisual() { }

	// RVA: 0x108A3B8 Offset: 0x108A3B8 VA: 0x108A3B8
	public SeController.PlayerVisuals GetNextPlayerOnBallVisual() { }

	// RVA: 0x108A42C Offset: 0x108A42C VA: 0x108A42C
	public void HideBall() { }

	// RVA: 0x107BD98 Offset: 0x107BD98 VA: 0x107BD98
	public void ShowBall() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4D3D4 Offset: 0xE4D3D4 VA: 0xE4D3D4
	// RVA: 0x1085DCC Offset: 0x1085DCC VA: 0x1085DCC
	private IEnumerator AutoCloseTactics() { }

	// RVA: 0x108A45C Offset: 0x108A45C VA: 0x108A45C
	public SeController.MatchResult GetMatchResult() { }

	// RVA: 0x108A5C4 Offset: 0x108A5C4 VA: 0x108A5C4
	public bool IsValidPlayerLookState() { }

	// RVA: 0x106E8CC Offset: 0x106E8CC VA: 0x106E8CC
	public void CalculatePlayerAnimationDelays() { }

	// RVA: 0x108A66C Offset: 0x108A66C VA: 0x108A66C
	public float GetAnimationLength(PlayerAnimation animType) { }

	// RVA: 0x108A714 Offset: 0x108A714 VA: 0x108A714
	public float GetAnimationDelay(PlayerAnimation animType) { }

	// RVA: 0x10790DC Offset: 0x10790DC VA: 0x10790DC
	private void SkipButtonPressed() { }

	// RVA: 0x108A8AC Offset: 0x108A8AC VA: 0x108A8AC
	private void ShowSkipButton() { }

	// RVA: 0x108A884 Offset: 0x108A884 VA: 0x108A884
	public void HideSkipButton() { }

	// RVA: 0x107E868 Offset: 0x107E868 VA: 0x107E868
	private void ShouldHideSkipButton(SeController.SkipReason reason) { }

	// RVA: 0x107E884 Offset: 0x107E884 VA: 0x107E884
	public void ShouldShowSkipButton(SeController.SkipReason reason) { }

	// RVA: 0x106F0E0 Offset: 0x106F0E0 VA: 0x106F0E0
	public void UpdateCamera() { }

	// RVA: 0x108A8E0 Offset: 0x108A8E0 VA: 0x108A8E0
	public SeController.PlayDirection CalculatePlayDirection() { }

	// RVA: 0x1084384 Offset: 0x1084384 VA: 0x1084384
	private Vector3 SetGoalCutsceneCamPosition(v3d runStartPos, v3d pitchPos, Transform lookTarget) { }

	// RVA: 0x1084608 Offset: 0x1084608 VA: 0x1084608
	private void SetCrowdLookTargetPosition(Vector3 pitchPos) { }

	// RVA: 0x108A96C Offset: 0x108A96C VA: 0x108A96C
	public Vector3 GetClosestPosToPointOnRect(Vector3 point, Vector3 bounds) { }

	// RVA: 0x108ABA0 Offset: 0x108ABA0 VA: 0x108ABA0
	public byte GetPlayerFitness(int playerID) { }

	// RVA: 0x107F06C Offset: 0x107F06C VA: 0x107F06C
	private void RequestReplay() { }

	// RVA: 0x107F11C Offset: 0x107F11C VA: 0x107F11C
	private void StartReplay() { }

	// RVA: 0x107BD18 Offset: 0x107BD18 VA: 0x107BD18
	public float EndReplay() { }

	// RVA: 0x108ADC8 Offset: 0x108ADC8 VA: 0x108ADC8
	public void PlayReplayCameraTransition() { }

	// RVA: 0x108AED8 Offset: 0x108AED8 VA: 0x108AED8
	private void RandomiseReplayCameraAngles() { }

	// RVA: 0x107BDC8 Offset: 0x107BDC8 VA: 0x107BDC8
	private void ResetPlayerAnimations(float time) { }

	// RVA: 0x108AFF0 Offset: 0x108AFF0 VA: 0x108AFF0
	private void HardResetPlayerAnimators(cPlayer player, float time) { }

	// RVA: 0x108B0FC Offset: 0x108B0FC VA: 0x108B0FC
	private void ClearAnimationPlayedFlag(cPlayer player, float time) { }

	// RVA: 0x108B1D0 Offset: 0x108B1D0 VA: 0x108B1D0
	private void ResetPlayerAnimationFlags(cPlayer player) { }

	// RVA: 0x106B3A8 Offset: 0x106B3A8 VA: 0x106B3A8
	public void UpdateCaptainsArmbands() { }

	// RVA: 0x107E978 Offset: 0x107E978 VA: 0x107E978
	public int GetTrophyCutSceneTeam() { }

	// RVA: 0x108B224 Offset: 0x108B224 VA: 0x108B224
	public void .ctor() { }

	// RVA: 0x108B788 Offset: 0x108B788 VA: 0x108B788
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D438 Offset: 0xE4D438 VA: 0xE4D438
	// RVA: 0x108B81C Offset: 0x108B81C VA: 0x108B81C
	private void <StartSeController>b__432_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D448 Offset: 0xE4D448 VA: 0xE4D448
	// RVA: 0x108B8D8 Offset: 0x108B8D8 VA: 0x108B8D8
	private void <StartSeController>b__432_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D458 Offset: 0xE4D458 VA: 0xE4D458
	// RVA: 0x108B940 Offset: 0x108B940 VA: 0x108B940
	private void <StartSeController>b__432_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D468 Offset: 0xE4D468 VA: 0xE4D468
	// RVA: 0x108BA50 Offset: 0x108BA50 VA: 0x108BA50
	private void <StartSeController>b__432_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D478 Offset: 0xE4D478 VA: 0xE4D478
	// RVA: 0x108BB40 Offset: 0x108BB40 VA: 0x108BB40
	private void <SetupMatchControls>b__546_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D488 Offset: 0xE4D488 VA: 0xE4D488
	// RVA: 0x108BB48 Offset: 0x108BB48 VA: 0x108BB48
	private void <SetupMatchControls>b__546_1(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D498 Offset: 0xE4D498 VA: 0xE4D498
	// RVA: 0x108BC10 Offset: 0x108BC10 VA: 0x108BC10
	private void <SetupMatchControls>b__546_2(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D4A8 Offset: 0xE4D4A8 VA: 0xE4D4A8
	// RVA: 0x108BCD8 Offset: 0x108BCD8 VA: 0x108BCD8
	private void <SetupMatchControls>b__546_3(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D4B8 Offset: 0xE4D4B8 VA: 0xE4D4B8
	// RVA: 0x108BDA0 Offset: 0x108BDA0 VA: 0x108BDA0
	private void <SetupMatchControls>b__546_4(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D4C8 Offset: 0xE4D4C8 VA: 0xE4D4C8
	// RVA: 0x108BE68 Offset: 0x108BE68 VA: 0x108BE68
	private void <SetupMatchControls>b__546_5(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D4D8 Offset: 0xE4D4D8 VA: 0xE4D4D8
	// RVA: 0x108BF2C Offset: 0x108BF2C VA: 0x108BF2C
	private void <SetupMatchControls>b__546_6(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D4E8 Offset: 0xE4D4E8 VA: 0xE4D4E8
	// RVA: 0x108BFF4 Offset: 0x108BFF4 VA: 0x108BFF4
	private void <SetupMatchControls>b__546_7(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D4F8 Offset: 0xE4D4F8 VA: 0xE4D4F8
	// RVA: 0x108C0BC Offset: 0x108C0BC VA: 0x108C0BC
	private void <SetupMatchControls>b__546_8(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D508 Offset: 0xE4D508 VA: 0xE4D508
	// RVA: 0x108C138 Offset: 0x108C138 VA: 0x108C138
	private void <SetupMatchControls>b__546_9(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D518 Offset: 0xE4D518 VA: 0xE4D518
	// RVA: 0x108C1B4 Offset: 0x108C1B4 VA: 0x108C1B4
	private void <SetupMatchControls>b__546_10(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D528 Offset: 0xE4D528 VA: 0xE4D528
	// RVA: 0x108C22C Offset: 0x108C22C VA: 0x108C22C
	private void <SetupMatchControls>b__546_11(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D538 Offset: 0xE4D538 VA: 0xE4D538
	// RVA: 0x108C2A8 Offset: 0x108C2A8 VA: 0x108C2A8
	private void <SetupMatchControls>b__546_12(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D548 Offset: 0xE4D548 VA: 0xE4D548
	// RVA: 0x108C324 Offset: 0x108C324 VA: 0x108C324
	private void <SetupMatchControls>b__546_13(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D558 Offset: 0xE4D558 VA: 0xE4D558
	// RVA: 0x108C3A0 Offset: 0x108C3A0 VA: 0x108C3A0
	private void <SetUpSideBar>b__555_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D568 Offset: 0xE4D568 VA: 0xE4D568
	// RVA: 0x108C420 Offset: 0x108C420 VA: 0x108C420
	private void <InitMatchStatsView>b__562_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D578 Offset: 0xE4D578 VA: 0xE4D578
	// RVA: 0x108C428 Offset: 0x108C428 VA: 0x108C428
	private void <InitMatchStatsView>b__562_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D588 Offset: 0xE4D588 VA: 0xE4D588
	// RVA: 0x108C430 Offset: 0x108C430 VA: 0x108C430
	private void <InitMatchStatsView>b__562_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D598 Offset: 0xE4D598 VA: 0xE4D598
	// RVA: 0x108C438 Offset: 0x108C438 VA: 0x108C438
	private void <InitMatchStatsView>b__562_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D5A8 Offset: 0xE4D5A8 VA: 0xE4D5A8
	// RVA: 0x108C440 Offset: 0x108C440 VA: 0x108C440
	private void <UpdateRuntimeVars>b__600_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D5B8 Offset: 0xE4D5B8 VA: 0xE4D5B8
	// RVA: 0x108C474 Offset: 0x108C474 VA: 0x108C474
	private void <UpdateRuntimeVars>b__600_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D5C8 Offset: 0xE4D5C8 VA: 0xE4D5C8
	// RVA: 0x108C494 Offset: 0x108C494 VA: 0x108C494
	private void <UpdateRuntimeVars>b__600_2() { }
}

// Namespace: 
