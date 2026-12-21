using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SeController : MonoBehaviour
{
	public enum MatchViewType
	{
		View_3D = 1,
		View_2D
	}

	public enum CameraMode
	{
		TV,
		Panoramic,
		Overview,
		Stand
	}

	public enum eReplayType
	{
		Enabled = 1,
		Disabled
	}

	public enum eMatchReplayPhase
	{
		NONE,
		PART_1,
		PART_2
	}

	public enum eReplayCameraID
	{
		REPLAY_FOLLOW_BALL,
		REPLAY_CROWD,
		REPLAY_CROWD_BEHIND,
		REPLAY_BEHIND_GOAL,
		REPLAY_OPPOSITE_END,
		REPLAY_GOAL_LINE,
		REPLAY_ABOVE_GOAL
	}

	private enum MatchView
	{
		Pitch,
		Overview,
		Tactics
	}

	private enum StatsView
	{
		Statistics,
		LiveScores,
		LiveTable,
		OtherGames
	}

	private enum MatchPerspective
	{
		Overview,
		Real
	}

	public class KeeperAnimation
	{
		public cPlayer keeper;

		public bool wrongway;

		public bool catching;

		public float distanceToBall;

		public float time;

		public KeeperAnimation(cPlayer player, bool wrong)
		{
			throw null;
		}

		public KeeperAnimation(cPlayer player, bool catchit, bool wrong)
		{
			throw null;
		}

		public void SetKeeperDiveTime(float timeToDive)
		{
			throw null;
		}
	}

	public enum ObjectBeingControlled
	{
		PLAYER,
		SET_PIECE_TARGET
	}

	public enum PlayerAnimLayers
	{
		BASE_LAYER,
		UPPER_BODY,
		UPPER_BODY_NO_ROOT,
		REFEREE,
		LINESMAN,
		PHYSIO,
		READY_TO_ACT,
		ACTIONS_PREV,
		ACTIONS_CURR
	}

	public enum SkipReason
	{
		NONE,
		REFEREE,
		PHYSIO,
		SUB,
		GOAL_CELEBRATION,
		REPLAY,
		PREMATCH_LINEUP,
		POSTMATCH,
		HALFTIME,
		SUBS
	}

	public class PlayerVisuals
	{
		public GameObject playerObject;

		public Transform playerObjectTransform;

		public GameObject playerPivot;

		public Transform playerPivotTransform;

		public GameObject playerAnimObject;

		public GameObject playerDetails;

		public SkinnedMeshRenderer playerMesh;

		public PlayerDetailsCircleController playerCircle;

		public Animator playerAnimator;

		public Transform playerAnimatorTransform;

		public AnimatorOverrideController animatorOverrides;

		public IKControl playerIK;

		public Transform playerHead;

		public GameObject playerArmBand;

		public float playerHeight;

		public PlayerVisuals()
		{
			throw null;
		}
	}

	public enum PitchPlayerType
	{
		HOME_GOALKEEPER,
		AWAY_GOALKEEPER,
		HOME_GOALKEEPER_1,
		AWAY_GOALKEEPER_1,
		HOME_GOALKEEPER_2,
		AWAY_GOALKEEPER_2,
		HOME_GOALKEEPER_3,
		AWAY_GOALKEEPER_3,
		HOME_PLAYER,
		AWAY_PLAYER,
		REFEREE,
		PHYSIO,
		MEDIC,
		LINESMAN
	}

	public class pitchDebugPoint
	{
		public v3d point;

		public Color color;

		public pitchDebugPoint(v3d p)
		{
			throw null;
		}

		public pitchDebugPoint(v3d p, Color c)
		{
			throw null;
		}
	}

	private class cVisualPlayerStats
	{
		public float performance;

		public Text playerRating;

		public float fitness;

		public Text playerFitness;

		public Transform playerRow;

		public GameObject playerSub;

		public bool playerOn;

		public cVisualPlayerStats()
		{
			throw null;
		}
	}

	public enum MatchResult
	{
		WON,
		DRAW,
		LOST
	}

	public enum PlayDirection
	{
		NONE,
		MOVING_LEFT_TO_RIGHT,
		MOVING_RIGHT_TO_LEFT
	}

	private sealed class _003CAsyncStart2_003Ed__430 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SeController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CAsyncStart2_003Ed__430(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003CAsyncStart1_003Ed__431 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SeController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CAsyncStart1_003Ed__431(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003CDisableAnimatorLater_003Ed__436 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Animator animator;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CDisableAnimatorLater_003Ed__436(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003CLoadBackToMainScene_003Ed__439 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CLoadBackToMainScene_003Ed__439(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003CResizeDesktopScreen_003Ed__453 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SeController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CResizeDesktopScreen_003Ed__453(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action _003C_003E9__457_0;

		public static Action _003C_003E9__457_1;

		public static Action _003C_003E9__457_2;

		public static Action _003C_003E9__457_3;

		public static Func<LiveTableOutput, int> _003C_003E9__580_0;

		public static Func<LiveTableOutput, int> _003C_003E9__580_1;

		public static Func<LiveTableOutput, int> _003C_003E9__581_0;

		public static Func<LiveTableOutput, int> _003C_003E9__581_1;

		public static Func<LiveTableOutput, string> _003C_003E9__581_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CUpdate_003Eb__457_0()
		{
			throw null;
		}

		internal void _003CUpdate_003Eb__457_1()
		{
			throw null;
		}

		internal void _003CUpdate_003Eb__457_2()
		{
			throw null;
		}

		internal void _003CUpdate_003Eb__457_3()
		{
			throw null;
		}

		internal int _003CUpdateLivetable_003Eb__580_0(LiveTableOutput value)
		{
			throw null;
		}

		internal int _003CUpdateLivetable_003Eb__580_1(LiveTableOutput value)
		{
			throw null;
		}

		internal int _003CUpdateLivetable_003Eb__581_0(LiveTableOutput value)
		{
			throw null;
		}

		internal int _003CUpdateLivetable_003Eb__581_1(LiveTableOutput value)
		{
			throw null;
		}

		internal string _003CUpdateLivetable_003Eb__581_2(LiveTableOutput value)
		{
			throw null;
		}
	}

	private sealed class _003CShowMatchOverDialog_003Ed__458 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

		public SeController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CShowMatchOverDialog_003Ed__458(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003CPauseGame_003Ed__535 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SeController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CPauseGame_003Ed__535(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass546_0
	{
		public int localValue;

		public SeController _003C_003E4__this;

		public _003C_003Ec__DisplayClass546_0()
		{
			throw null;
		}

		internal void _003CSetupMatchControls_003Eb__14(bool value)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass561_0
	{
		public SeController _003C_003E4__this;

		public short homeClubID;

		public _003C_003Ec__DisplayClass561_0()
		{
			throw null;
		}

		internal void _003CInitMatchOverlay_003Eb__0()
		{
			throw null;
		}

		internal void _003CInitMatchOverlay_003Eb__1()
		{
			throw null;
		}

		internal void _003CInitMatchOverlay_003Eb__2()
		{
			throw null;
		}

		internal void _003CInitMatchOverlay_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass573_0
	{
		public int i;

		public _003C_003Ec__DisplayClass573_0()
		{
			throw null;
		}

		internal bool _003CUpdatePlayerStats_003Eb__0(cSubStats x)
		{
			throw null;
		}

		internal bool _003CUpdatePlayerStats_003Eb__1(cSubStats x)
		{
			throw null;
		}
	}

	private sealed class _003CAdjustLast5PossesionForDesktop_003Ed__595 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CAdjustLast5PossesionForDesktop_003Ed__595(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass618_0
	{
		public Action methodToRun;

		public _003C_003Ec__DisplayClass618_0()
		{
			throw null;
		}

		internal void _003CEditableButton_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003CAutoCloseTactics_003Ed__628 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SeController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CAutoCloseTactics_003Ed__628(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private static int NUM_PLAYERS;

	public const int HIGHLIGHT_FULL = 0;

	public const int HIGHLIGHT_KEY = 1;

	public const int HIGHLIGHT_EXTENDED = 2;

	public const int HIGHLIGHT_COMMENTARY = 3;

	public const int HIGHLIGHT_DEBUG = 4;

	public const int HIGHLIGHT_NONE = 5;

	public cDebugMatch debugMatch;

	public float debugReplayTime;

	private debugMatch debugMatchScript;

	public float debugReplayBaseTime;

	public float debugFastForwardTime;

	public float debugReplayDelta;

	public bool debugReplayMatch;

	public bool debugReplayInput;

	public bool debugReplayPause;

	public bool debugNoOffsides;

	public bool debugNoBotTackle;

	public bool debugNoBotSlide;

	public bool debugNoBotPass;

	public bool debugNoPassError;

	public bool debugNoSpaceballError;

	public bool debugNoCrossError;

	public bool debugNoCornerError;

	public bool debugNoLongballError;

	public bool debugNoShotError;

	public bool debugNoShotCurl;

	private const bool markingDefault = true;

	public bool debugMarkingEnabled;

	private const bool pressureDefault = true;

	public bool debugPressurePOBEnabled;

	public bool debugKnobbleBots;

	public float debugAutoShadowPOBDist;

	public bool debugReplayMouseHeld;

	private bool debugJoystickHeld;

	private Vector3 debugJoystickBase;

	public float debugReplayMouseXpos;

	public bool debugSpeedThrough;

	public bool debugSpotHome;

	public int debugSpotType;

	public bool debugForcePenalty;

	public bool debugDeadballSpeedup;

	public bool debugSpotSide;

	public bool debugDribbleVelocity;

	public bool debugTriggerShootout;

	public Slider debugReplayTimeSlider;

	public Toggle debugReplayToggle;

	public Toggle debugRestartToggle;

	public Toggle debugInputToggle;

	public Toggle debugTeamToggle;

	public Vector3 debugJoystick;

	private int[] debugForceFouls;

	private int debugForceInjuries;

	public float[] debugPlayerSpeedScale;

	public float debugGameSpeed;

	private bool debugUseAheadTime;

	public bool debugTestRotation;

	public bool debugSelectAction;

	private bool debugFormationsFromOppositionPositions;

	public const int testCorners = 0;

	public const int testThrowIns = 1;

	public const int testGoalKicks = 2;

	public const int giveAway = 3;

	public bool oldDebugReplayMatch;

	public bool olddebugReplayInput;

	public bool debugShowPlayerNames;

	private float debugTimeScale;

	public int seed;

	public GameObject instantMatchObjects;

	public GameObject ballPrefab;

	public GameObject pitchPrefab;

	public GameObject medicPrefab;

	public GameObject physioPrefab;

	public GameObject refereeCardPrefab;

	private GameObject linesmanFlag;

	private Cloth[] linesmanFlagCloths;

	private Material refereeCardMaterial;

	private GameObject refereeCardInstance;

	public GameObject playerDetailsPrefab;

	private PlayerModelGenerator playerGen;

	private PlayerVisuals[] team1Players;

	private PlayerVisuals[] team2Players;

	private float highestPlayerSpeed;

	private float lowestPlayerSpeed;

	public bool refereeActionStarted;

	private int lastRefereeState;

	public PlayerVisuals refereeVisual;

	private int[] lastLinesmenStates;

	public PlayerVisuals[] linesmenVisuals;

	private GameObject medic;

	private bool physioVisible;

	private int lastPhysioState;

	public PlayerVisuals physioVisual;

	private GameObject ball;

	public LineRenderer ballDebugLine;

	private GameObject ballAhead;

	private GameObject tvTarget;

	private GameObject panoramicTarget;

	private GameObject standTarget;

	private GameObject realBall;

	private GameObject pitch;

	public Transform ballVisual;

	public Transform ballLookTarget;

	private v3d ballPos;

	private v3d ballPosFuture;

	private v3d ballToGoalPos;

	private const float CAMERA_GOAL_LOCK_DISTANCE = 256f;

	private int homeFormationIndex;

	private int awayFormationIndex;

	private FormationPosData[] homeFormation;

	private FormationPosData[] awayFormation;

	private float width;

	private float length;

	private float zPos;

	private const float REAL_PITCH_W_SCALE = 1f;

	private const float REAL_PITCH_L_SCALE = 1f;

	private const float REAL_PITCH_H_SCALE = 1f;

	private const float REAL_PITCH_W_OFFSET = 0f;

	private const float REAL_PITCH_L_OFFSET = 0f;

	private const float REAL_PITCH_H_OFFSET = -0.05f;

	public cSoccerEngine sm;

	public cMatch match;

	public bool matchRunning;

	public float time;

	private float deltaTime;

	private float timeScale;

	private float eventTimeScale;

	private Quaternion ballRot;

	private bool enteringHighlight;

	private float liveTime;

	private int timeInt;

	private int timeIntPrev;

	private bool matchPausing;

	private bool matchPaused;

	private bool matchControlsShown;

	private int speedLevel;

	private float[] matchSpeeds;

	private float topSpeed;

	public MatchViewType currentMatchView;

	public MatchViewType currentHighlightView;

	public CameraMode currentCameraMode;

	public eReplayType replaysEnabled;

	public float lastReplayTime;

	public float replayBeginTime;

	public bool replayRequested;

	public float replayEndTime;

	public float replayResetTime;

	public eMatchReplayPhase currentReplayPhase;

	private GameObject replayUIOverlay;

	private bool prevInReplay;

	private bool currInReplay;

	public bool shownTransitionAnimation;

	public eReplayCameraID replayPart1Camera;

	public eReplayCameraID replayPart2Camera;

	public bool replayGoalLocation;

	private Vector2 matchViewTimes;

	public int highlightMode;

	public bool quickMatchShowingHighlight;

	private bool quickMatchHighlightsEnabled;

	private bool quickMatchReplaysEnabled;

	private Button quickGoalsButton;

	private Button quickReplaysButton;

	private float lastEventTime;

	private int lastEventCount;

	public Sprite pauseIcon;

	public Sprite playIcon;

	public Sprite soundOnIcon;

	public Sprite soundOffIcon;

	public Sprite yellowCard;

	public Sprite redCard;

	public Sprite secondYellow;

	public Sprite goalIcon;

	private bool overviewModeOn;

	private bool tacticsOn;

	private bool playerStatsOn;

	private bool injuredPlayer;

	private bool playerSentOff;

	private bool shootout;

	public GameObject overviewScreen;

	private GameObject tacticsGameObject;

	public GameObject playerStatsScreen;

	private GameObject tacticsControls;

	public GameObject matchControlButtons;

	private GameObject topPanel;

	private GameObject overviewModePanel;

	private TacticsScreen tacticsScreen;

	private GameObject quickMatchScreen;

	private bool quickMatchScreenExists;

	public GameObject liveTable;

	public GameObject statistics;

	public GameObject liveScores;

	public GameObject allGames;

	private GameObject matchViewControls;

	private GameObject stats;

	private GameObject statsPanel;

	private GameObject quickMatchStatsPanel;

	private GameObject matchStatsPanel;

	private List<LiveScoresOutput> seLiveScores;

	private LiveScoresOutput currentPlayerFixtureStats;

	private List<LiveTableOutput> seLiveTable;

	private List<LiveScoresOutput> seAllGames;

	private int liveScoresCounter;

	private CanvasGroup[] scoreboard;

	private CanvasGroup commentaryBar;

	private bool narrowScreen;

	private const float SCOREBOARD_FADE_START = -30f;

	private const float SCOREBOARD_FADE_DISTANCE = -3f;

	private const float COMMENTARY_FADE_START = 25f;

	private const float COMMENTARY_FADE_DISTANCE = 3f;

	private const float NAME_FADE_START = 12f;

	private const float NAME_FADE_DISTANCE = 1f;

	private float commentaryBoxBackgroundAlpha;

	private bool commBarFlashing;

	private float flashTimer;

	private bool flashDimmed;

	private cCommentaryRes lastComRes;

	private MatchView currentView;

	private MatchView lastView;

	private MatchPerspective currentPerspective;

	private string homeAway;

	private bool tacticsAllowed;

	private bool statsActive;

	private Toggle overviewToggle;

	private Color overviewOnColour;

	private Color overviewOffColour;

	private int currentCam;

	private Camera[] cameras;

	private int TOTAL_CAMERAS;

	private bool showDebugMarkings;

	private bool halfTimeTacticsShown;

	private bool extraTimeTacticsShown;

	private bool extraHalfTimeTacticsShown;

	private bool matchStarted;

	private bool firstCommentaryShown;

	private bool matchIntroStarted;

	private bool matchOutroStarted;

	private bool matchFullTimeOutroStarted;

	private bool matchHalfTimeOutroStarted;

	private bool shootoutEndOutroStarted;

	public bool realPlayerSize;

	private bool completedFirstUpdate;

	private GameObject matchCanvas;

	private Canvas matchOverlayCanvas;

	private GameObject matchOverlay;

	private GameObject matchControls;

	private GameObject screenHolder;

	private GameObject skipOverlay;

	private GameObject homePlayersPanel;

	private GameObject awayPlayersPanel;

	private GameObject homePlayerTemplate;

	private GameObject homePlayerSubTemplate;

	private GameObject awayPlayerTemplate;

	private GameObject awayPlayerSubTemplate;

	private float timeSinceLastStatsUpdate;

	private bool matchFinished;

	private float matchFinishTime;

	private MatchAudio matchAudio;

	public SeFixtureInfo seFixInfo;

	private FixtureKitHelper fixtureKitHelper;

	private MatchTimeOfDay weatherController;

	private GameObject match3DUI;

	private GameObject canvasOverlay;

	public bool nightMatch;

	public bool useFloodLights;

	private bool isUltraThinScreen;

	private float screenMargin;

	private float desktopScreenWidth;

	private float desktopScreenHeight;

	private bool desktopResizeStarted;

	public Fixture g_matchday_nextfix;

	private short managedClubID;

	public string HomeColour1;

	public string HomeColour2;

	public string AwayHomeColour1;

	public string AwayHomeColour2;

	public string AwayColour1;

	public string AwayColour2;

	public string HomeLogoFilename;

	public string AwayLogoFilename;

	public ClubKitStyle homeKitStyle;

	public ClubKitStyle awayHomeKitStyle;

	public ClubKitStyle awayKitStyle;

	private RNG Random;

	public TacticInfo seTacticInfo;

	public TacticAction seTacticAction;

	public bool debugBallMover;

	public Vector3 ballMoverPos;

	private Vector3 adjPosVisual;

	private float dampedCameraPosZ;

	private float dampedCameraPosX;

	private float dampedCamerRot;

	private GameObject debugOptions;

	private bool debugOptionsVisible;

	private bool generatedSettings;

	private Transform debugScrollArea;

	private Transform debugVarsArea;

	private GameObject matchEditScreen;

	private bool inEditMode;

	private bool tacticsOpen;

	private System.Random globalRand;

	public bool IsSpectator;

	private bool isHome;

	private bool flipPitch;

	private bool swappedEnds;

	private cPlayer lastPlayerHoldingBall;

	private int lastToControl;

	private int lastTeamControlling;

	public bool dribbling;

	private int lastPlayerOnBall;

	private float cameraSmoothness;

	private float ballHeightMultiplier;

	public GameObject transformHelper;

	public GameObject transformHelper2;

	public GameObject transformHelper3;

	public GameObject crowdLookTarget;

	public ObjectBeingControlled controlledObject;

	public static SeController instance;

	private string[] teamStrings;

	private GameObject homeStaticGoalNetting;

	private GameObject homeDynamicGoalNetting;

	private GameObject awayStaticGoalNetting;

	private GameObject awayDynamicGoalNetting;

	private GameObject positiveGoalDirReplayAimer;

	private GameObject negativeGoalDirReplayAimer;

	private Text homeScoreText;

	private Text awayScoreText;

	private Text homeScoreOverviewText;

	private Text awayScoreOverviewText;

	private Text homeQuickScoreText;

	private Text awayQuickScoreText;

	private GameObject playArrow;

	private bool inDeadballSpeedup;

	private bool enteredRealtime;

	private bool enteringRealtime;

	public static Vector3 localPos;

	public static Vector3 localEuler;

	public static Vector3 localScale;

	public static float UnityDeltaTime;

	public static readonly v3d centerSpotPos;

	private bool skipButtonPressed;

	private bool skipActionPerformed;

	private bool skipButtonShown;

	private SkipReason currentSkip;

	private Vector3 adjPosAhead;

	private Vector3 adjPos;

	private string matchDataProjectFilePath;

	private Sprite homeClubLogoSprite;

	private Sprite awayClubLogoSprite;

	private Game fakeGame;

	private StadiumCrowd stadiumCrowd;

	private StadiumGenerator stadiumController;

	public Texture2D defaultBadge;

	private Texture2D homeBadge;

	private Texture2D awayBadge;

	private Texture2D leagueBadge;

	private Texture2D homeSponsor;

	private Texture2D awaySponsor;

	public Texture2D defaultSponsor;

	public Texture2D defaultLogo;

	public List<AnimationClip> playerIdles;

	private double currentPlayerRandomIdle;

	public cTactics homeTactics;

	public cTactics awayTactics;

	private const float TACTICS_SAMPLE_RATE = 1f;

	private float tacticsSampleTime;

	public cPlayer homeCaptain;

	public cPlayer awayCaptain;

	private bool started;

	private bool madeSub;

	private bool goalFixture;

	private cPlayer player1;

	private cPlayer player;

	private v3d pos;

	private cTeam team1;

	private cTeam currentTeam;

	private cTeam teamNotInPlay;

	private bool onBallSoon;

	private IKControl.IKLookTarget intendedIKLookTarget;

	private Transform intendedLookTarget;

	private bool forceLookTargetSet;

	private float homeCD1;

	private float homeCD2;

	private float awayCD1;

	private float awayCD2;

	private int homeCD1Pl;

	private int homeCD2Pl;

	private int awayCD1Pl;

	private int awayCD2Pl;

	private float ballRelativePosition;

	private float crowdStandDistance;

	private float crowdSitDistance;

	private float ballDistanceToGoal;

	private float crowdStandRadius;

	private float crowdSitRadius;

	public cManyMatches manyMatches;

	private bool setupStatsObjects;

	private static cPlayerStats[] homePlayers;

	private static cPlayerStats[] awayPlayers;

	private cVisualPlayerStats[] liveHomePlayers;

	private cVisualPlayerStats[] liveAwayPlayers;

	private const string EMPTY_STAT_STRING = "-";

	private ScrollRect homeQuickEvents;

	private ScrollRect awayQuickEvents;

	private bool setupQuickEventScrollRects;

	private int numElements;

	private GameObject debugSliderRow;

	private GameObject debugBoolRow;

	private GameObject debugDividerRow;

	private GameObject debugPrintRow;

	private GameObject debugPrintMultiline;

	private GameObject debugDropdownRow;

	private GameObject debugButtonRow;

	public Dictionary<int, Slider> sliders;

	private Dictionary<int, Toggle> toggles;

	private Dictionary<int, Dropdown> dropdowns;

	private Dictionary<int, Text> vars;

	private Dictionary<string, float> animationDelays;

	private Dictionary<string, float> animationSpeeds;

	private float cameraSpeedSmoothing;

	private float cameraSpeedChange;

	private Vector4 currentViewportLimits;

	private bool isSpecialCameraCase;

	private float cameraTargetSpeed;

	private bool penaltyCamSetUp;

	private MatchCamera currentPenaltyCam;

	private int penDir;

	private const float REPLAY_START_DELAY = 3f;

	private const float REPLAY_PART_1_DURATION = 9f;

	private const float REPLAY_PART_2_DURATION = 7f;

	private cPlayer currCaptain;

	public int[] DebugForceFouls
	{
		get
		{
			throw null;
		}
	}

	public int DebugForceInjuries
	{
		get
		{
			throw null;
		}
	}

	public bool UseNewF2B
	{
		get
		{
			throw null;
		}
	}

	public float TimeScale
	{
		get
		{
			throw null;
		}
	}

	public bool IsMatchPaused
	{
		get
		{
			throw null;
		}
	}

	public int SpeedLevel
	{
		get
		{
			throw null;
		}
	}

	public bool IsInReplay
	{
		get
		{
			throw null;
		}
	}

	public Vector2 MatchViewTimes
	{
		get
		{
			throw null;
		}
	}

	public bool InFastMode
	{
		get
		{
			throw null;
		}
	}

	public bool AllowQuickMatchReplays
	{
		get
		{
			throw null;
		}
	}

	public bool HasFinishedMatch
	{
		get
		{
			throw null;
		}
	}

	public FixtureKitHelper FixtureKitHelper
	{
		get
		{
			throw null;
		}
	}

	public bool InEditMode
	{
		get
		{
			throw null;
		}
	}

	public bool IsHome
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public StadiumGenerator StadiumController
	{
		get
		{
			throw null;
		}
	}

	public Texture2D HomeBadge
	{
		get
		{
			throw null;
		}
	}

	public Texture2D AwayBadge
	{
		get
		{
			throw null;
		}
	}

	public Texture2D LeagueBadge
	{
		get
		{
			throw null;
		}
	}

	public Texture2D HomeSponsor
	{
		get
		{
			throw null;
		}
	}

	public Texture2D AwaySponsor
	{
		get
		{
			throw null;
		}
	}

	public cTactics YourTactics
	{
		get
		{
			throw null;
		}
	}

	public cTactics OppTactics
	{
		get
		{
			throw null;
		}
	}

	public bool Started
	{
		get
		{
			throw null;
		}
	}

	private void Awake()
	{
		throw null;
	}

	private IEnumerator AsyncStart2()
	{
		throw null;
	}

	private IEnumerator AsyncStart1()
	{
		throw null;
	}

	private void StartSeController()
	{
		throw null;
	}

	private void GeneratePlayerModel(ref PlayerVisuals visual, SeFixtureInfo.SePlayerInfo player, PitchPlayerType type, string badgePath, short clubID = 0)
	{
		throw null;
	}

	private IEnumerator DisableAnimatorLater(Animator animator)
	{
		throw null;
	}

	public void SetMatchProperties()
	{
		throw null;
	}

	public void LoadBackToMainMenu()
	{
		throw null;
	}

	private IEnumerator LoadBackToMainScene()
	{
		throw null;
	}

	public void initMatch(SeFixtureInfo fixInfo)
	{
		throw null;
	}

	public void changeHomeFormation(int formationIndex)
	{
		throw null;
	}

	public void changeAwayFormation(int formationIndex)
	{
		throw null;
	}

	public v3d GetPlayerPosition(cPlayer player, float liveTime)
	{
		throw null;
	}

	public static Vector3 pitchToScreen(v3d v, bool useHeight = false)
	{
		throw null;
	}

	public static Vector3 pitchToScreen(Vector3 v, bool useHeight = false, bool makeNew = true)
	{
		throw null;
	}

	private PlayerVisuals getPlayerFromIndex(int team, int index)
	{
		throw null;
	}

	private string GetTeamTypeString(bool isHome)
	{
		throw null;
	}

	public void slowDebug()
	{
		throw null;
	}

	public void debugSetName(GameObject player, string text)
	{
		throw null;
	}

	public float debugReplay(float timeScale, float dt)
	{
		throw null;
	}

	public void debugPrint()
	{
		throw null;
	}

	public void debugMatchEnd()
	{
		throw null;
	}

	private IEnumerator ResizeDesktopScreen()
	{
		throw null;
	}

	private void AddStartGameDrawPoints()
	{
		throw null;
	}

	private void UpdateLiveTableStats(int index)
	{
		throw null;
	}

	private void UpdateLiveScore(int minute, float time)
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private IEnumerator ShowMatchOverDialog(float delay)
	{
		throw null;
	}

	public void UpdateAllPlayersVisbility()
	{
		throw null;
	}

	private void UpdateRefAndLinesmmenVisibility()
	{
		throw null;
	}

	private bool YourTeamInPossession()
	{
		throw null;
	}

	public void ChangeEnds()
	{
		throw null;
	}

	public void liveUpdate(cState state)
	{
		throw null;
	}

	private void UpdateAllPlayers()
	{
		throw null;
	}

	private void ClampPlayers()
	{
		throw null;
	}

	public bool IsFreeBall()
	{
		throw null;
	}

	public bool IsPass()
	{
		throw null;
	}

	public void MakePlayerShoot(cPlayer player)
	{
		throw null;
	}

	public void ResetMainAnimatorLayer(cPlayer player)
	{
		throw null;
	}

	public void MakePlayerPass(cPlayer player, float power)
	{
		throw null;
	}

	public void MakePlayerTackle(cPlayer player)
	{
		throw null;
	}

	public void MakePlayerStopCelebrating(cPlayer player)
	{
		throw null;
	}

	public void MakePlayerDoCelebration(cPlayer player, cSoccerEngine.celebTypes type)
	{
		throw null;
	}

	public void MakePlayerDoFlourish(cPlayer player, cSoccerEngine.flourishTypes flourishType)
	{
		throw null;
	}

	public void MakePlayerDoBackgroundFlourish(cPlayer player, cSoccerEngine.backgroundFlourishTypes flourishType)
	{
		throw null;
	}

	public void MakePlayerUpset(cPlayer player, bool repeat = false)
	{
		throw null;
	}

	private void RandomiseDisappointment(Animator playerAnimator, bool repeat = false)
	{
		throw null;
	}

	public void MakePlayerStopBeingUpset(cPlayer player)
	{
		throw null;
	}

	public void MakePlayerClap(cPlayer player, bool high = false)
	{
		throw null;
	}

	public void MakePlayerStopClapping(cPlayer player)
	{
		throw null;
	}

	public void MakePlayerStandingHeader(cPlayer player)
	{
		throw null;
	}

	public void MakePlayerJumpingHeader(cPlayer player)
	{
		throw null;
	}

	public void MakePlayerVolley(cPlayer player)
	{
		throw null;
	}

	public void MakePlayerControlBall(cPlayer player)
	{
		throw null;
	}

	public void MakePlayerThrowIn(cPlayer player)
	{
		throw null;
	}

	public void MakePlayerDropKick(cPlayer player)
	{
		throw null;
	}

	public void MakePlayerLongThrow(cPlayer player)
	{
		throw null;
	}

	public void MakePlayerShortThrow(cPlayer player)
	{
		throw null;
	}

	public void MakePlayerWallJump(cPlayer player)
	{
		throw null;
	}

	public void MakeKeeperGetUp(cPlayer player)
	{
		throw null;
	}

	public void MakePlayerFallOver(cPlayer player)
	{
		throw null;
	}

	public void SetPlayerFouledState(cPlayer player, bool fouled)
	{
		throw null;
	}

	public void SetPlayerInjured(cPlayer player)
	{
		throw null;
	}

	public void SetPlayerReadyToAct(cPlayer player, bool ready)
	{
		throw null;
	}

	public void MakePlayerJumpToSave(cPlayer player)
	{
		throw null;
	}

	public void MakePlayerDiveHigh(cPlayer player, bool diveLeft = false)
	{
		throw null;
	}

	public void MakePlayerDiveMid(cPlayer player, bool diveLeft = false)
	{
		throw null;
	}

	public void MakePlayerDiveLow(cPlayer player, bool diveLeft = false)
	{
		throw null;
	}

	public void MakePlayerPrepare(cPlayer player, v3d pos, bool diveLeft = false)
	{
		throw null;
	}

	public void MakePlayerDive(cPlayer player, v3d pos, bool diveLeft = false)
	{
		throw null;
	}

	public void MakePlayerStandingSave(cPlayer player, bool diveLeft = false)
	{
		throw null;
	}

	public void MakePlayerCatchHigh(cPlayer player)
	{
		throw null;
	}

	public void MakePlayerCatchMid(cPlayer player)
	{
		throw null;
	}

	public void MakePlayerCatchLow(cPlayer player)
	{
		throw null;
	}

	private void UpdateCrowd()
	{
		throw null;
	}

	private void UpdateCrowdTeam(StadiumCrowd.Team crowdTeam, string you, string opp)
	{
		throw null;
	}

	private void UpdateEvents()
	{
		throw null;
	}

	private void SwitchToReplayCamera(eReplayCameraID replayCam)
	{
		throw null;
	}

	public float CurrentTimeThisState()
	{
		throw null;
	}

	public IEnumerator PauseGame()
	{
		throw null;
	}

	public void UnPauseGame()
	{
		throw null;
	}

	public void ToggleSound()
	{
		throw null;
	}

	public void BackButton()
	{
		throw null;
	}

	public Transform GetOppositionGoalTransform(string homeAway, bool far = false)
	{
		throw null;
	}

	public Transform GetClosestGoalToBall()
	{
		throw null;
	}

	public GameObject DrawDebugPoint(pitchDebugPoint pitchDebugPoint, bool transparent = false)
	{
		throw null;
	}

	public void DrawGoalDebugPoints()
	{
		throw null;
	}

	public void speedButton()
	{
		throw null;
	}

	public void highlightButton(int mode)
	{
		throw null;
	}

	public void SetupMatchControls()
	{
		throw null;
	}

	public void SetMatchControlsVisible(bool visible)
	{
		throw null;
	}

	private void CheckForcedTactics()
	{
		throw null;
	}

	private void RemoveShadow(int playerID)
	{
		throw null;
	}

	private void ConfirmTacticChanges(int homeClubID)
	{
		throw null;
	}

	private void ResetTacticBtnOnclick()
	{
		throw null;
	}

	private void CancelTacticsChanges()
	{
		throw null;
	}

	public void CloseTactics()
	{
		throw null;
	}

	public bool IsTacticsOpen()
	{
		throw null;
	}

	private void SetUpSideBar()
	{
		throw null;
	}

	private void ChangeOverView(StatsView statsView)
	{
		throw null;
	}

	private void ChangeView(MatchView matchView, bool manuallyChanged = false)
	{
		throw null;
	}

	private void ShowStatsOverlay()
	{
		throw null;
	}

	private void HideStatsOverlay()
	{
		throw null;
	}

	private void CheckOverviewForReenable()
	{
		throw null;
	}

	private void InitMatchOverlay(SeFixtureInfo fixInfo)
	{
		throw null;
	}

	private void InitMatchStatsView(SeFixtureInfo fixInfo)
	{
		throw null;
	}

	private void InitOverview(SeFixtureInfo fixInfo)
	{
		throw null;
	}

	private bool CheckForShootout(int state)
	{
		throw null;
	}

	private void InitPlayerStatsView(SeFixtureInfo fixInfo)
	{
		throw null;
	}

	private void UpdatePlayerStats()
	{
		throw null;
	}

	private void SetPlayerStatsCardimage(cPlayerStats player, Transform playerRow)
	{
		throw null;
	}

	private void DrawLiveGoalEvent(int minute)
	{
		throw null;
	}

	private void DrawAllCurrentGamesPlayed()
	{
		throw null;
	}

	private void DrawLeagueTablesTesting(bool continentalCup)
	{
		throw null;
	}

	private void drawLeagueRow(GameObject currRow, short ClubID, int index, int pos)
	{
		throw null;
	}

	private void UpDateAllCurrentGamesPlayed(int minute, float time)
	{
		throw null;
	}

	private void UpdateLivetable(short[] ClubID, int livesScoresIndex, bool continentalCup)
	{
		throw null;
	}

	private void UpdateLivetable(short[] ClubID, int livesScoresIndex)
	{
		throw null;
	}

	private void DrawleaguePositionChange(GameObject currRow, int index, bool firstDraw)
	{
		throw null;
	}

	private void CreateMatchEventUI(string team, int playerIx, int state, int goalType = 0)
	{
		throw null;
	}

	private void UpdateMatchEvents(string team, int playerIx, string state, int goalType = 0)
	{
		throw null;
	}

	private void updateMatchStats()
	{
		throw null;
	}

	private void UpdateStatsPanel(Transform statsPanel)
	{
		throw null;
	}

	private void UpdateCameraZoom()
	{
		throw null;
	}

	private void updateStatsBarWidth(GameObject statBar, float homeValue, float awayValue)
	{
		throw null;
	}

	private void NextCamera()
	{
		throw null;
	}

	private void ShowTopCam()
	{
		throw null;
	}

	private void DrawCurrentCam()
	{
		throw null;
	}

	private IEnumerator AdjustLast5PossesionForDesktop()
	{
		throw null;
	}

	public void SettingsToggled()
	{
		throw null;
	}

	public void OpenMatchEditor()
	{
		throw null;
	}

	public void CloseMatchEditor()
	{
		throw null;
	}

	public void UpdateRuntimeVars()
	{
		throw null;
	}

	public Slider EditableSlider(string varName, ref float varUsed, float minVal, float maxVal)
	{
		throw null;
	}

	private Toggle EditableBool(string varName, ref bool varUsed)
	{
		throw null;
	}

	private void EditableTitle(string text)
	{
		throw null;
	}

	private void WatchVar(string varName, string var)
	{
		throw null;
	}

	private void WatchVarMultiline(string varName, string var)
	{
		throw null;
	}

	private Dropdown EditableDropdown(string varName, string[] dropdownOptions, ref int valueUpdated)
	{
		throw null;
	}

	private Button EditableButton(string buttonText, Action methodToRun)
	{
		throw null;
	}

	public void DrawCircleOnPitch(v3d pos, float radius, float timeVisible = 2f)
	{
		throw null;
	}

	public v3d GetPointOnCircle(v3d center, float radius, float delta, float angle)
	{
		throw null;
	}

	public PlayerVisuals GetPlayerVisual(int playerNum, bool homeTeam)
	{
		throw null;
	}

	public cPlayer GetPlayerOnBall()
	{
		throw null;
	}

	public cPlayer GetNextPlayerOnBall()
	{
		throw null;
	}

	public PlayerVisuals GetPlayerOnBallVisual()
	{
		throw null;
	}

	public PlayerVisuals GetNextPlayerOnBallVisual()
	{
		throw null;
	}

	public void HideBall()
	{
		throw null;
	}

	public void ShowBall()
	{
		throw null;
	}

	private IEnumerator AutoCloseTactics()
	{
		throw null;
	}

	public MatchResult GetMatchResult()
	{
		throw null;
	}

	public bool IsValidPlayerLookState()
	{
		throw null;
	}

	public void CalculatePlayerAnimationDelays()
	{
		throw null;
	}

	public float GetAnimationLength(PlayerAnimation animType)
	{
		throw null;
	}

	public float GetAnimationDelay(PlayerAnimation animType)
	{
		throw null;
	}

	private void SkipButtonPressed()
	{
		throw null;
	}

	private void ShowSkipButton()
	{
		throw null;
	}

	public void HideSkipButton()
	{
		throw null;
	}

	private void ShouldHideSkipButton(SkipReason reason)
	{
		throw null;
	}

	public void ShouldShowSkipButton(SkipReason reason)
	{
		throw null;
	}

	public void UpdateCamera()
	{
		throw null;
	}

	public PlayDirection CalculatePlayDirection()
	{
		throw null;
	}

	private Vector3 SetGoalCutsceneCamPosition(v3d runStartPos, v3d pitchPos, Transform lookTarget)
	{
		throw null;
	}

	private void SetCrowdLookTargetPosition(Vector3 pitchPos)
	{
		throw null;
	}

	public Vector3 GetClosestPosToPointOnRect(Vector3 point, Vector3 bounds)
	{
		throw null;
	}

	public byte GetPlayerFitness(int playerID)
	{
		throw null;
	}

	private void RequestReplay()
	{
		throw null;
	}

	private void StartReplay()
	{
		throw null;
	}

	public float EndReplay()
	{
		throw null;
	}

	public void PlayReplayCameraTransition()
	{
		throw null;
	}

	private void RandomiseReplayCameraAngles()
	{
		throw null;
	}

	private void ResetPlayerAnimations(float time)
	{
		throw null;
	}

	private void HardResetPlayerAnimators(cPlayer player, float time)
	{
		throw null;
	}

	private void ClearAnimationPlayedFlag(cPlayer player, float time)
	{
		throw null;
	}

	private void ResetPlayerAnimationFlags(cPlayer player)
	{
		throw null;
	}

	public void UpdateCaptainsArmbands()
	{
		throw null;
	}

	public int GetTrophyCutSceneTeam()
	{
		throw null;
	}

	public SeController()
	{
		throw null;
	}

	static SeController()
	{
		throw null;
	}

	private void _003CStartSeController_003Eb__432_0()
	{
		throw null;
	}

	private void _003CStartSeController_003Eb__432_1()
	{
		throw null;
	}

	private void _003CStartSeController_003Eb__432_2()
	{
		throw null;
	}

	private void _003CStartSeController_003Eb__432_3()
	{
		throw null;
	}

	private void _003CSetupMatchControls_003Eb__546_0()
	{
		throw null;
	}

	private void _003CSetupMatchControls_003Eb__546_1(bool value)
	{
		throw null;
	}

	private void _003CSetupMatchControls_003Eb__546_2(bool value)
	{
		throw null;
	}

	private void _003CSetupMatchControls_003Eb__546_3(bool value)
	{
		throw null;
	}

	private void _003CSetupMatchControls_003Eb__546_4(bool value)
	{
		throw null;
	}

	private void _003CSetupMatchControls_003Eb__546_5(bool value)
	{
		throw null;
	}

	private void _003CSetupMatchControls_003Eb__546_6(bool value)
	{
		throw null;
	}

	private void _003CSetupMatchControls_003Eb__546_7(bool value)
	{
		throw null;
	}

	private void _003CSetupMatchControls_003Eb__546_8(bool value)
	{
		throw null;
	}

	private void _003CSetupMatchControls_003Eb__546_9(bool value)
	{
		throw null;
	}

	private void _003CSetupMatchControls_003Eb__546_10(bool value)
	{
		throw null;
	}

	private void _003CSetupMatchControls_003Eb__546_11(bool value)
	{
		throw null;
	}

	private void _003CSetupMatchControls_003Eb__546_12(bool value)
	{
		throw null;
	}

	private void _003CSetupMatchControls_003Eb__546_13(bool value)
	{
		throw null;
	}

	private void _003CSetUpSideBar_003Eb__555_0()
	{
		throw null;
	}

	private void _003CInitMatchStatsView_003Eb__562_0()
	{
		throw null;
	}

	private void _003CInitMatchStatsView_003Eb__562_1()
	{
		throw null;
	}

	private void _003CInitMatchStatsView_003Eb__562_2()
	{
		throw null;
	}

	private void _003CInitMatchStatsView_003Eb__562_3()
	{
		throw null;
	}

	private void _003CUpdateRuntimeVars_003Eb__600_0()
	{
		throw null;
	}

	private void _003CUpdateRuntimeVars_003Eb__600_1()
	{
		throw null;
	}

	private void _003CUpdateRuntimeVars_003Eb__600_2()
	{
		throw null;
	}
}
