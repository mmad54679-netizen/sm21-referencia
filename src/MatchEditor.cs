using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MatchEditor : MonoBehaviour
{
	public enum ToolBarSelection
	{
		SELECT,
		TOOLTIPS
	}

	private class DecisionBoxData
	{
		public cDecisionResult decision;

		public GameObject decisionBoxGameObject;

		public DecisionBoxData(cDecisionResult decisionResult, GameObject go)
		{
			throw null;
		}
	}

	private enum EditorFlagType
	{
		NONE,
		HOME_TEAM_RUNS,
		AWAY_TEAM_RUNS,
		BALL_POS_LINE,
		REVERT_ON_REGEN,
		SHOW_HOME_FITNESS,
		SHOW_AWAY_FITNESS
	}

	private class EditorFlagData
	{
		public bool enabled;

		public Toggle toggle;

		public bool drawn;

		public bool hidden;

		public EditorFlagType flagType;

		public EditorFlagData()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass127_0
	{
		public MatchEditor _003C_003E4__this;

		public InputField attrInputField;

		public SeFixtureInfo.PlayerAttribute attrVal;

		public _003C_003Ec__DisplayClass127_0()
		{
			throw null;
		}

		internal void _003CDrawAttributeBox_003Eb__0(string value)
		{
			throw null;
		}

		internal void _003CDrawAttributeBox_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass134_0
	{
		public int currentValue;

		public MatchEditor _003C_003E4__this;

		public cPlayer player;

		public SeFixtureInfo.TacticsRole playerRole;

		public _003C_003Ec__DisplayClass134_0()
		{
			throw null;
		}

		internal void _003CDrawTacticsData_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawTacticsData_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawTacticsData_003Eb__2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass139_0
	{
		public MatchEditor _003C_003E4__this;

		public SeFixtureInfo.TacticsOption tacticsOption;

		public _003C_003Ec__DisplayClass139_0()
		{
			throw null;
		}

		internal void _003CDrawTacticsSlider_003Eb__0(float sliderVal)
		{
			throw null;
		}

		internal void _003CDrawTacticsSlider_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass140_0
	{
		public byte currentValue;

		public SeFixtureInfo.TacticsInstType tacticsInstType;

		public MatchEditor _003C_003E4__this;

		public SeFixtureInfo.TacticsOption tacticsOption;

		public _003C_003Ec__DisplayClass140_0()
		{
			throw null;
		}

		internal void _003CDrawTacticsCycler_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawTacticsCycler_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawTacticsCycler_003Eb__2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass149_0
	{
		public MatchEditor _003C_003E4__this;

		public int index;

		public _003C_003Ec__DisplayClass149_0()
		{
			throw null;
		}

		internal void _003CDrawDecisionBox_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass153_0
	{
		public GameObject playerDecisionDropdownObject;

		public MatchEditor _003C_003E4__this;

		public _003C_003Ec__DisplayClass153_0()
		{
			throw null;
		}

		internal void _003CDrawPlayerDecisionDropdown_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass155_0
	{
		public MatchEditor _003C_003E4__this;

		public List<cScoreArrayData> scoreArrays;

		public Text nameText;

		public Text valueText;

		public _003C_003Ec__DisplayClass155_0()
		{
			throw null;
		}

		internal void _003CDrawScoreArrayRow_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawScoreArrayRow_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass183_0
	{
		public MatchEditor _003C_003E4__this;

		public PitchDecisionObject decisionObject;

		public _003C_003Ec__DisplayClass183_0()
		{
			throw null;
		}

		internal void _003CDrawDecisionSequenceBox_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass191_0
	{
		public MatchEditor _003C_003E4__this;

		public PropertyDrawer drawer;

		public cPlan plan;

		public bool isPlanNext;

		public _003C_003Ec__DisplayClass191_0()
		{
			throw null;
		}

		internal void _003CDrawPlanDrawer_003Eb__0()
		{
			throw null;
		}
	}

	private Transform editModePanel;

	private Transform timeLineControls;

	private Transform timeControls;

	private Transform cameraControls;

	private Transform toolBar;

	private Transform scorePanel;

	private Transform decisionSequence;

	private Transform editorFlags;

	private Transform editorFlagsContents;

	public static MatchEditor Instance;

	private Slider fovSlider;

	private Slider zoomSlider;

	private Slider tiltSlider;

	private Slider rotateSlider;

	private Text matchTimeText;

	private Text stateTimeText;

	private Text speedText;

	private Text tooltipText1;

	private Text tooltipText2;

	private Slider currentStateSlider;

	private Slider timelineSlider;

	private RectTransform liveLine;

	private RectTransform regenLine;

	private RectTransform tooltipBox;

	private Button jumpLiveButton;

	private Button regenFutureButton;

	private Button revertTimelineButton;

	private Button lastRegenButton;

	private CanvasGroup jumpLiveCG;

	private CanvasGroup regenFutureCG;

	private CanvasGroup revertTimelineCG;

	private CanvasGroup lastRegenCG;

	private GameObject pauseSymbol;

	private GameObject playSymbol;

	private Transform matchScorePanel;

	private Text homeScore;

	private Text awayScore;

	private Text timeBox;

	private Text attackers;

	private Text patience;

	private Image patienceFill;

	private Transform scrollViewContents;

	private PropertyDrawer playerDataDrawer;

	private PropertyDrawer attributeDrawer;

	private PropertyDrawer animationDataDrawer;

	private PropertyDrawer formationDataDrawer;

	private PropertyDrawer markingDataDrawer;

	private PropertyDrawer tacticsDataDrawer;

	private PropertyDrawer decisionDrawer;

	private PropertyDrawer planDrawer;

	private PropertyDrawer planNextDrawer;

	private PropertyDrawer stateInfoDrawer;

	private PropertyDrawer teamTacticsDrawer;

	private Dropdown cameraModeDropdown;

	private cPlayer lastHoveredPlayer;

	private cPlayer lastHoveredDecisionPlayer;

	private cPlayer selectedPlayer;

	private PitchDecisionObject lastHoveredEvent;

	private PitchDecisionObject selectedEvent;

	private PlayerDecisionDropdown hoveredDecisionData;

	private PlayerDecisionDropdown selectedDecisionData;

	private cPlan selectedPlan;

	private List<GameObject> homeFormationPositions;

	private List<GameObject> awayFormationPositions;

	private List<GameObject> homeFormationPositionsTemp;

	private List<GameObject> awayFormationPositionsTemp;

	private int currentSpeedSetting;

	private float[] debugMatchSpeedSettings;

	private int currentCamMode;

	private Transform cameraPanLocation;

	private MatchCamera editorCamera;

	private float currentTimelineLiveValue;

	private int selectedDecisionIndex;

	private DecisionBoxData[] currentDecisionBoxData;

	private List<GameObject> decisionObjects;

	private float lastDrawnStateTime;

	private float lastRegenTime;

	private bool regenedFuture;

	private bool playerAttrsModded;

	private bool playerTacticModded;

	private bool revertBeforeRegen;

	private bool showHomeFitness;

	private bool showAwayFitness;

	public ToolBarSelection currentToolBarSelection;

	private PitchDecisionObject planVisuals;

	public RectTransform[] UIColliders;

	private float scrollSensitivity;

	private float panningSensitivityX;

	private float panningSensitivityY;

	private float panningSensitivity;

	private Vector3 lastFrameMousePos;

	private Rect viewPortValidRect;

	private float newDebugTime;

	private float lastDebugTime;

	private bool forcedTimeChange;

	private float oldestStateStartTime;

	private float newestStateEndTime;

	private int[] currentLineup;

	private cTactics teamTactics;

	private string tacticsHomeAway;

	private Dictionary<cPlayer, Transform> dropDownContents;

	private EditorFlagData ED_homeTeamRuns;

	private EditorFlagData ED_awayTeamRuns;

	private EditorFlagData ED_ballPositionLine;

	private EditorFlagData ED_revertOnRegen;

	private EditorFlagData ED_showHomeFitness;

	private EditorFlagData ED_showAwayFitness;

	private List<EditorFlagData> editorFlagData;

	private float lastRunDrawTime;

	private bool valuesChanged;

	private float selectedDecisionTIme;

	public cPlayer LastHoveredPlayer
	{
		get
		{
			throw null;
		}
	}

	public cPlayer SelectedPlayer
	{
		get
		{
			throw null;
		}
	}

	public bool ShowHomeFitness
	{
		get
		{
			throw null;
		}
	}

	public bool ShowAwayFitness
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

	private void Start()
	{
		throw null;
	}

	private void RegenTimeLine()
	{
		throw null;
	}

	private void RevertTimeLine()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private void AdjustedTimelineSlider(float value)
	{
		throw null;
	}

	private void AdjustedCurrentStateSlider(float value)
	{
		throw null;
	}

	private void ChangeCameraMode(int cameraMode)
	{
		throw null;
	}

	private void ChangeCameraFOV(float target)
	{
		throw null;
	}

	private void ChangeCameraZoom(float target)
	{
		throw null;
	}

	private void ChangeCameraTilt(float target)
	{
		throw null;
	}

	private void ChangeCameraRotation(float target)
	{
		throw null;
	}

	public void HoverPlayer(cPlayer player)
	{
		throw null;
	}

	public void UnHoverPlayer(cPlayer player)
	{
		throw null;
	}

	public void SelectPlayer(cPlayer player)
	{
		throw null;
	}

	public void DeselectPlayer(cPlayer player)
	{
		throw null;
	}

	public void HoverEvent(PitchDecisionObject pitchEvent)
	{
		throw null;
	}

	public void UnHoverEvent(PitchDecisionObject pitchEvent)
	{
		throw null;
	}

	public void SelectEvent(PitchDecisionObject pitchEvent)
	{
		throw null;
	}

	public void DeselectEvent(PitchDecisionObject pitchEvent)
	{
		throw null;
	}

	public void DrawAttributes(cPlayer player)
	{
		throw null;
	}

	private void DrawAttributeBox(GameObject templateRow, SeFixtureInfo.AttributeType attrType, SeFixtureInfo.PlayerAttribute attrVal)
	{
		throw null;
	}

	private void AttributeModified(InputField inputBox, SeFixtureInfo.PlayerAttribute attrValue, int inputVal)
	{
		throw null;
	}

	public void DrawAnimationData(cPlayer player)
	{
		throw null;
	}

	public void DrawAnimationBox(GameObject templateRow, cPlayerAnimation anim)
	{
		throw null;
	}

	public void DrawFormationData(cPlayer player)
	{
		throw null;
	}

	private void DrawMarkingOption(GameObject templateDropdown, cPlayer.FormationMarking markingData)
	{
		throw null;
	}

	private void DrawMarkingOptionRow(GameObject templateBox, PropertyDrawer parent, string name, string value)
	{
		throw null;
	}

	public void DrawTacticsData(cPlayer player)
	{
		throw null;
	}

	public void DrawTeamTacticsData(cTeam team)
	{
		throw null;
	}

	private void DrawTacticsSlider(GameObject sliderRowTemplate, Transform parent, SeFixtureInfo.TacticsInstType tacticsInstType, SeFixtureInfo.TacticsOption tacticsOption)
	{
		throw null;
	}

	private void DrawTacticsCycler(GameObject sliderRowTemplate, Transform parent, SeFixtureInfo.TacticsInstType tacticsInstType, SeFixtureInfo.TacticsOption tacticsOption, bool isHome = true)
	{
		throw null;
	}

	private void TacticModified(SeFixtureInfo.TacticsOption attrValue, byte inputVal)
	{
		throw null;
	}

	private void RoleModified(SeFixtureInfo.TacticsRole attrValue, int inputVal)
	{
		throw null;
	}

	public void DrawFormationPositions(cPlayer player)
	{
		throw null;
	}

	public void HideFormationPositions(cPlayer player)
	{
		throw null;
	}

	public void DrawFormationZone(cPlayer player)
	{
		throw null;
	}

	public void HideFormationZone(cPlayer player)
	{
		throw null;
	}

	public void DrawDecisionData(cPlayerDecisions decisions)
	{
		throw null;
	}

	public GameObject DrawDecisionBox(GameObject templateRow, cDecisionResult decision, int index)
	{
		throw null;
	}

	public void DrawScoreBox(GameObject templateRow, cDecisionResult decision, Transform parent)
	{
		throw null;
	}

	public GameObject DrawDecisionRow(GameObject templateRow, string label, string dataToDisplay, Transform parent)
	{
		throw null;
	}

	public void DrawPlayerDecisionDropdown(GameObject templateRow, cPlayerSpecificDecisionData playerDecisionData, Transform parent)
	{
		throw null;
	}

	public Transform DrawEmptyPlayerDropdown(GameObject templateRow, cPlayerSpecificDecisionData playerDecisionData, Transform parent)
	{
		throw null;
	}

	public GameObject DrawScoreArrayRow(GameObject templateRow, List<cScoreArrayData> scoreArrays, Transform parent)
	{
		throw null;
	}

	public void SetDecisionSelected(int decisionIndex)
	{
		throw null;
	}

	public void ClearDecisionSelected()
	{
		throw null;
	}

	public void DrawEngineStates()
	{
		throw null;
	}

	public void DrawEngineStateInfo(GameObject templateRow, Dictionary<string, object> esi, string nameTag)
	{
		throw null;
	}

	public void DrawEngineStateRow(GameObject templateRow, string label, string dataToDisplay, Transform parent)
	{
		throw null;
	}

	public void ClearEngineStateData()
	{
		throw null;
	}

	public void DrawEditorFlags()
	{
		throw null;
	}

	private void AddEditorFlag(GameObject templateRow, string flagDescription, EditorFlagData flagData, EditorFlagType flagType)
	{
		throw null;
	}

	public Toggle DrawEditorFlagBox(GameObject templateRow, string flagName, bool boolReference)
	{
		throw null;
	}

	private void UpdateEditorFlagTriggers()
	{
		throw null;
	}

	private void DrawOnPitchData(cPlayer player, bool ignoreDecisionRedraw = false)
	{
		throw null;
	}

	private void HideOnPitchData(cPlayer player, bool individual = false)
	{
		throw null;
	}

	private void DrawBallPositionLine()
	{
		throw null;
	}

	private void HideBallPositionLine()
	{
		throw null;
	}

	public void DrawDecisions(List<cMatch.CapturedDecisionData> decisionData)
	{
		throw null;
	}

	public GameObject DrawDecisionSequenceBox(GameObject templateRow, cDecisionResult decision, PitchDecisionObject decisionObject)
	{
		throw null;
	}

	public void HideDecisions()
	{
		throw null;
	}

	private void DrawDecisionVisualisations(DecisionBoxData decisionBoxData)
	{
		throw null;
	}

	private void HideDecisionVisualisations()
	{
		throw null;
	}

	public void HoverDecision(PlayerDecisionDropdown decisionDropdown)
	{
		throw null;
	}

	public void UnHoverDecision(PlayerDecisionDropdown decisionDropdown)
	{
		throw null;
	}

	private void DrawHoveredDecisionVisuals(PlayerDecisionDropdown decisionDropdown)
	{
		throw null;
	}

	private void DrawPlan()
	{
		throw null;
	}

	private void DrawPlanDrawer(cPlan plan, PropertyDrawer drawer, bool isPlanNext)
	{
		throw null;
	}

	private void DrawPlanActionInfoRow(GameObject templateRow, KeyValuePair<string, object> actionInfo, Transform parent)
	{
		throw null;
	}

	private void HidePlan()
	{
		throw null;
	}

	private void DrawPlanVisuals(bool isPlanNext, Dictionary<string, object> options)
	{
		throw null;
	}

	public void HidePlanVisuals()
	{
		throw null;
	}

	public MatchEditor()
	{
		throw null;
	}

	private void _003CStart_003Eb__96_0(bool value)
	{
		throw null;
	}

	private void _003CStart_003Eb__96_1(bool value)
	{
		throw null;
	}

	private void _003CStart_003Eb__96_2()
	{
		throw null;
	}

	private void _003CStart_003Eb__96_3(int value)
	{
		throw null;
	}

	private void _003CStart_003Eb__96_4(float value)
	{
		throw null;
	}

	private void _003CStart_003Eb__96_5(float value)
	{
		throw null;
	}

	private void _003CStart_003Eb__96_6(float value)
	{
		throw null;
	}

	private void _003CStart_003Eb__96_7(float value)
	{
		throw null;
	}

	private void _003CStart_003Eb__96_8(float value)
	{
		throw null;
	}

	private void _003CStart_003Eb__96_9(float value)
	{
		throw null;
	}

	private void _003CStart_003Eb__96_10()
	{
		throw null;
	}

	private void _003CStart_003Eb__96_11()
	{
		throw null;
	}

	private void _003CStart_003Eb__96_12()
	{
		throw null;
	}

	private void _003CStart_003Eb__96_13()
	{
		throw null;
	}

	private void _003CStart_003Eb__96_14()
	{
		throw null;
	}

	private void _003CStart_003Eb__96_15()
	{
		throw null;
	}

	private void _003CStart_003Eb__96_16()
	{
		throw null;
	}

	private void _003CStart_003Eb__96_17()
	{
		throw null;
	}
}
