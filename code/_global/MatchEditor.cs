// namespace: (global)
// kind: class
// source: dump.cs lines 446582-447012

public class MatchEditor : MonoBehaviour // TypeDefIndex: 8536
{
	// Fields
	private Transform editModePanel; // 0x18
	private Transform timeLineControls; // 0x20
	private Transform timeControls; // 0x28
	private Transform cameraControls; // 0x30
	private Transform toolBar; // 0x38
	private Transform scorePanel; // 0x40
	private Transform decisionSequence; // 0x48
	private Transform editorFlags; // 0x50
	private Transform editorFlagsContents; // 0x58
	public static MatchEditor Instance; // 0x0
	private Slider fovSlider; // 0x60
	private Slider zoomSlider; // 0x68
	private Slider tiltSlider; // 0x70
	private Slider rotateSlider; // 0x78
	private Text matchTimeText; // 0x80
	private Text stateTimeText; // 0x88
	private Text speedText; // 0x90
	private Text tooltipText1; // 0x98
	private Text tooltipText2; // 0xA0
	private Slider currentStateSlider; // 0xA8
	private Slider timelineSlider; // 0xB0
	private RectTransform liveLine; // 0xB8
	private RectTransform regenLine; // 0xC0
	private RectTransform tooltipBox; // 0xC8
	private Button jumpLiveButton; // 0xD0
	private Button regenFutureButton; // 0xD8
	private Button revertTimelineButton; // 0xE0
	private Button lastRegenButton; // 0xE8
	private CanvasGroup jumpLiveCG; // 0xF0
	private CanvasGroup regenFutureCG; // 0xF8
	private CanvasGroup revertTimelineCG; // 0x100
	private CanvasGroup lastRegenCG; // 0x108
	private GameObject pauseSymbol; // 0x110
	private GameObject playSymbol; // 0x118
	private Transform matchScorePanel; // 0x120
	private Text homeScore; // 0x128
	private Text awayScore; // 0x130
	private Text timeBox; // 0x138
	private Text attackers; // 0x140
	private Text patience; // 0x148
	private Image patienceFill; // 0x150
	private Transform scrollViewContents; // 0x158
	private PropertyDrawer playerDataDrawer; // 0x160
	private PropertyDrawer attributeDrawer; // 0x168
	private PropertyDrawer animationDataDrawer; // 0x170
	private PropertyDrawer formationDataDrawer; // 0x178
	private PropertyDrawer markingDataDrawer; // 0x180
	private PropertyDrawer tacticsDataDrawer; // 0x188
	private PropertyDrawer decisionDrawer; // 0x190
	private PropertyDrawer planDrawer; // 0x198
	private PropertyDrawer planNextDrawer; // 0x1A0
	private PropertyDrawer stateInfoDrawer; // 0x1A8
	private PropertyDrawer teamTacticsDrawer; // 0x1B0
	private Dropdown cameraModeDropdown; // 0x1B8
	private cPlayer lastHoveredPlayer; // 0x1C0
	private cPlayer lastHoveredDecisionPlayer; // 0x1C8
	private cPlayer selectedPlayer; // 0x1D0
	private PitchDecisionObject lastHoveredEvent; // 0x1D8
	private PitchDecisionObject selectedEvent; // 0x1E0
	private PlayerDecisionDropdown hoveredDecisionData; // 0x1E8
	private PlayerDecisionDropdown selectedDecisionData; // 0x1F0
	private cPlan selectedPlan; // 0x1F8
	private List<GameObject> homeFormationPositions; // 0x200
	private List<GameObject> awayFormationPositions; // 0x208
	private List<GameObject> homeFormationPositionsTemp; // 0x210
	private List<GameObject> awayFormationPositionsTemp; // 0x218
	private int currentSpeedSetting; // 0x220
	private float[] debugMatchSpeedSettings; // 0x228
	private int currentCamMode; // 0x230
	private Transform cameraPanLocation; // 0x238
	private MatchCamera editorCamera; // 0x240
	private float currentTimelineLiveValue; // 0x248
	private int selectedDecisionIndex; // 0x24C
	private MatchEditor.DecisionBoxData[] currentDecisionBoxData; // 0x250
	private List<GameObject> decisionObjects; // 0x258
	private float lastDrawnStateTime; // 0x260
	private float lastRegenTime; // 0x264
	private bool regenedFuture; // 0x268
	private bool playerAttrsModded; // 0x269
	private bool playerTacticModded; // 0x26A
	private bool revertBeforeRegen; // 0x26B
	private bool showHomeFitness; // 0x26C
	private bool showAwayFitness; // 0x26D
	public MatchEditor.ToolBarSelection currentToolBarSelection; // 0x270
	private PitchDecisionObject planVisuals; // 0x278
	public RectTransform[] UIColliders; // 0x280
	private float scrollSensitivity; // 0x288
	private float panningSensitivityX; // 0x28C
	private float panningSensitivityY; // 0x290
	private float panningSensitivity; // 0x294
	private Vector3 lastFrameMousePos; // 0x298
	private Rect viewPortValidRect; // 0x2A4
	private float newDebugTime; // 0x2B4
	private float lastDebugTime; // 0x2B8
	private bool forcedTimeChange; // 0x2BC
	private float oldestStateStartTime; // 0x2C0
	private float newestStateEndTime; // 0x2C4
	private int[] currentLineup; // 0x2C8
	private cTactics teamTactics; // 0x2D0
	private string tacticsHomeAway; // 0x2D8
	private Dictionary<cPlayer, Transform> dropDownContents; // 0x2E0
	private MatchEditor.EditorFlagData ED_homeTeamRuns; // 0x2E8
	private MatchEditor.EditorFlagData ED_awayTeamRuns; // 0x2F0
	private MatchEditor.EditorFlagData ED_ballPositionLine; // 0x2F8
	private MatchEditor.EditorFlagData ED_revertOnRegen; // 0x300
	private MatchEditor.EditorFlagData ED_showHomeFitness; // 0x308
	private MatchEditor.EditorFlagData ED_showAwayFitness; // 0x310
	private List<MatchEditor.EditorFlagData> editorFlagData; // 0x318
	private float lastRunDrawTime; // 0x320
	private bool valuesChanged; // 0x324
	private float selectedDecisionTIme; // 0x328

	// Properties
	public cPlayer LastHoveredPlayer { get; }
	public cPlayer SelectedPlayer { get; }
	public bool ShowHomeFitness { get; }
	public bool ShowAwayFitness { get; }

	// Methods

	// RVA: 0x1455654 Offset: 0x1455654 VA: 0x1455654
	public cPlayer get_LastHoveredPlayer() { }

	// RVA: 0x145565C Offset: 0x145565C VA: 0x145565C
	public cPlayer get_SelectedPlayer() { }

	// RVA: 0x1455664 Offset: 0x1455664 VA: 0x1455664
	public bool get_ShowHomeFitness() { }

	// RVA: 0x145566C Offset: 0x145566C VA: 0x145566C
	public bool get_ShowAwayFitness() { }

	// RVA: 0x1455674 Offset: 0x1455674 VA: 0x1455674
	private void Awake() { }

	// RVA: 0x1455740 Offset: 0x1455740 VA: 0x1455740
	private void Start() { }

	// RVA: 0x1456B6C Offset: 0x1456B6C VA: 0x1456B6C
	private void RegenTimeLine() { }

	// RVA: 0x1456D20 Offset: 0x1456D20 VA: 0x1456D20
	private void RevertTimeLine() { }

	// RVA: 0x1456F18 Offset: 0x1456F18 VA: 0x1456F18
	private void Update() { }

	// RVA: 0x145ABC4 Offset: 0x145ABC4 VA: 0x145ABC4
	private void AdjustedTimelineSlider(float value) { }

	// RVA: 0x145AC5C Offset: 0x145AC5C VA: 0x145AC5C
	private void AdjustedCurrentStateSlider(float value) { }

	// RVA: 0x145ACF4 Offset: 0x145ACF4 VA: 0x145ACF4
	private void ChangeCameraMode(int cameraMode) { }

	// RVA: 0x145AED4 Offset: 0x145AED4 VA: 0x145AED4
	private void ChangeCameraFOV(float target) { }

	// RVA: 0x145AF44 Offset: 0x145AF44 VA: 0x145AF44
	private void ChangeCameraZoom(float target) { }

	// RVA: 0x145AFB4 Offset: 0x145AFB4 VA: 0x145AFB4
	private void ChangeCameraTilt(float target) { }

	// RVA: 0x145B024 Offset: 0x145B024 VA: 0x145B024
	private void ChangeCameraRotation(float target) { }

	// RVA: 0x145A92C Offset: 0x145A92C VA: 0x145A92C
	public void HoverPlayer(cPlayer player) { }

	// RVA: 0x145A8E8 Offset: 0x145A8E8 VA: 0x145A8E8
	public void UnHoverPlayer(cPlayer player) { }

	// RVA: 0x1456E68 Offset: 0x1456E68 VA: 0x1456E68
	public void SelectPlayer(cPlayer player) { }

	// RVA: 0x145A974 Offset: 0x145A974 VA: 0x145A974
	public void DeselectPlayer(cPlayer player) { }

	// RVA: 0x145AA8C Offset: 0x145AA8C VA: 0x145AA8C
	public void HoverEvent(PitchDecisionObject pitchEvent) { }

	// RVA: 0x145AA54 Offset: 0x145AA54 VA: 0x145AA54
	public void UnHoverEvent(PitchDecisionObject pitchEvent) { }

	// RVA: 0x145AAC8 Offset: 0x145AAC8 VA: 0x145AAC8
	public void SelectEvent(PitchDecisionObject pitchEvent) { }

	// RVA: 0x145AA08 Offset: 0x145AA08 VA: 0x145AA08
	public void DeselectEvent(PitchDecisionObject pitchEvent) { }

	// RVA: 0x145B094 Offset: 0x145B094 VA: 0x145B094
	public void DrawAttributes(cPlayer player) { }

	// RVA: 0x145CB00 Offset: 0x145CB00 VA: 0x145CB00
	private void DrawAttributeBox(GameObject templateRow, SeFixtureInfo.AttributeType attrType, SeFixtureInfo.PlayerAttribute attrVal) { }

	// RVA: 0x145D0D0 Offset: 0x145D0D0 VA: 0x145D0D0
	private void AttributeModified(InputField inputBox, SeFixtureInfo.PlayerAttribute attrValue, int inputVal) { }

	// RVA: 0x1458F2C Offset: 0x1458F2C VA: 0x1458F2C
	public void DrawAnimationData(cPlayer player) { }

	// RVA: 0x145D128 Offset: 0x145D128 VA: 0x145D128
	public void DrawAnimationBox(GameObject templateRow, cPlayerAnimation anim) { }

	// RVA: 0x145A1D4 Offset: 0x145A1D4 VA: 0x145A1D4
	public void DrawFormationData(cPlayer player) { }

	// RVA: 0x145D644 Offset: 0x145D644 VA: 0x145D644
	private void DrawMarkingOption(GameObject templateDropdown, cPlayer.FormationMarking markingData) { }

	// RVA: 0x145D964 Offset: 0x145D964 VA: 0x145D964
	private void DrawMarkingOptionRow(GameObject templateBox, PropertyDrawer parent, string name, string value) { }

	// RVA: 0x145B580 Offset: 0x145B580 VA: 0x145B580
	public void DrawTacticsData(cPlayer player) { }

	// RVA: 0x145BA48 Offset: 0x145BA48 VA: 0x145BA48
	public void DrawTeamTacticsData(cTeam team) { }

	// RVA: 0x145DAD4 Offset: 0x145DAD4 VA: 0x145DAD4
	private void DrawTacticsSlider(GameObject sliderRowTemplate, Transform parent, SeFixtureInfo.TacticsInstType tacticsInstType, SeFixtureInfo.TacticsOption tacticsOption) { }

	// RVA: 0x145E22C Offset: 0x145E22C VA: 0x145E22C
	private void DrawTacticsCycler(GameObject sliderRowTemplate, Transform parent, SeFixtureInfo.TacticsInstType tacticsInstType, SeFixtureInfo.TacticsOption tacticsOption, bool isHome = True) { }

	// RVA: 0x145E8F0 Offset: 0x145E8F0 VA: 0x145E8F0
	private void TacticModified(SeFixtureInfo.TacticsOption attrValue, byte inputVal) { }

	// RVA: 0x145E9B8 Offset: 0x145E9B8 VA: 0x145E9B8
	private void RoleModified(SeFixtureInfo.TacticsRole attrValue, int inputVal) { }

	// RVA: 0x145EA78 Offset: 0x145EA78 VA: 0x145EA78
	public void DrawFormationPositions(cPlayer player) { }

	// RVA: 0x145F8A4 Offset: 0x145F8A4 VA: 0x145F8A4
	public void HideFormationPositions(cPlayer player) { }

	// RVA: 0x145FD14 Offset: 0x145FD14 VA: 0x145FD14
	public void DrawFormationZone(cPlayer player) { }

	// RVA: 0x145FF80 Offset: 0x145FF80 VA: 0x145FF80
	public void HideFormationZone(cPlayer player) { }

	// RVA: 0x145C404 Offset: 0x145C404 VA: 0x145C404
	public void DrawDecisionData(cPlayerDecisions decisions) { }

	// RVA: 0x145FFAC Offset: 0x145FFAC VA: 0x145FFAC
	public GameObject DrawDecisionBox(GameObject templateRow, cDecisionResult decision, int index) { }

	// RVA: 0x14606B8 Offset: 0x14606B8 VA: 0x14606B8
	public void DrawScoreBox(GameObject templateRow, cDecisionResult decision, Transform parent) { }

	// RVA: 0x1460D84 Offset: 0x1460D84 VA: 0x1460D84
	public GameObject DrawDecisionRow(GameObject templateRow, string label, string dataToDisplay, Transform parent) { }

	// RVA: 0x1460EDC Offset: 0x1460EDC VA: 0x1460EDC
	public void DrawPlayerDecisionDropdown(GameObject templateRow, cPlayerSpecificDecisionData playerDecisionData, Transform parent) { }

	// RVA: 0x1461784 Offset: 0x1461784 VA: 0x1461784
	public Transform DrawEmptyPlayerDropdown(GameObject templateRow, cPlayerSpecificDecisionData playerDecisionData, Transform parent) { }

	// RVA: 0x1461AA0 Offset: 0x1461AA0 VA: 0x1461AA0
	public GameObject DrawScoreArrayRow(GameObject templateRow, List<cScoreArrayData> scoreArrays, Transform parent) { }

	// RVA: 0x145C87C Offset: 0x145C87C VA: 0x145C87C
	public void SetDecisionSelected(int decisionIndex) { }

	// RVA: 0x1461DAC Offset: 0x1461DAC VA: 0x1461DAC
	public void ClearDecisionSelected() { }

	// RVA: 0x1459B90 Offset: 0x1459B90 VA: 0x1459B90
	public void DrawEngineStates() { }

	// RVA: 0x1462420 Offset: 0x1462420 VA: 0x1462420
	public void DrawEngineStateInfo(GameObject templateRow, Dictionary<string, object> esi, string nameTag) { }

	// RVA: 0x14628A8 Offset: 0x14628A8 VA: 0x14628A8
	public void DrawEngineStateRow(GameObject templateRow, string label, string dataToDisplay, Transform parent) { }

	// RVA: 0x14629F8 Offset: 0x14629F8 VA: 0x14629F8
	public void ClearEngineStateData() { }

	// RVA: 0x1456A34 Offset: 0x1456A34 VA: 0x1456A34
	public void DrawEditorFlags() { }

	// RVA: 0x14629FC Offset: 0x14629FC VA: 0x14629FC
	private void AddEditorFlag(GameObject templateRow, string flagDescription, MatchEditor.EditorFlagData flagData, MatchEditor.EditorFlagType flagType) { }

	// RVA: 0x1462A98 Offset: 0x1462A98 VA: 0x1462A98
	public Toggle DrawEditorFlagBox(GameObject templateRow, string flagName, bool boolReference) { }

	// RVA: 0x1459144 Offset: 0x1459144 VA: 0x1459144
	private void UpdateEditorFlagTriggers() { }

	// RVA: 0x145A0E4 Offset: 0x145A0E4 VA: 0x145A0E4
	private void DrawOnPitchData(cPlayer player, bool ignoreDecisionRedraw = False) { }

	// RVA: 0x145C38C Offset: 0x145C38C VA: 0x145C38C
	private void HideOnPitchData(cPlayer player, bool individual = False) { }

	// RVA: 0x1462BB4 Offset: 0x1462BB4 VA: 0x1462BB4
	private void DrawBallPositionLine() { }

	// RVA: 0x1462CE8 Offset: 0x1462CE8 VA: 0x1462CE8
	private void HideBallPositionLine() { }

	// RVA: 0x1462D74 Offset: 0x1462D74 VA: 0x1462D74
	public void DrawDecisions(List<cMatch.CapturedDecisionData> decisionData) { }

	// RVA: 0x14633CC Offset: 0x14633CC VA: 0x14633CC
	public GameObject DrawDecisionSequenceBox(GameObject templateRow, cDecisionResult decision, PitchDecisionObject decisionObject) { }

	// RVA: 0x14632B4 Offset: 0x14632B4 VA: 0x14632B4
	public void HideDecisions() { }

	// RVA: 0x1461DD4 Offset: 0x1461DD4 VA: 0x1461DD4
	private void DrawDecisionVisualisations(MatchEditor.DecisionBoxData decisionBoxData) { }

	// RVA: 0x145CA14 Offset: 0x145CA14 VA: 0x145CA14
	private void HideDecisionVisualisations() { }

	// RVA: 0x1463574 Offset: 0x1463574 VA: 0x1463574
	public void HoverDecision(PlayerDecisionDropdown decisionDropdown) { }

	// RVA: 0x1463824 Offset: 0x1463824 VA: 0x1463824
	public void UnHoverDecision(PlayerDecisionDropdown decisionDropdown) { }

	// RVA: 0x1463634 Offset: 0x1463634 VA: 0x1463634
	private void DrawHoveredDecisionVisuals(PlayerDecisionDropdown decisionDropdown) { }

	// RVA: 0x145A02C Offset: 0x145A02C VA: 0x145A02C
	private void DrawPlan() { }

	// RVA: 0x1463988 Offset: 0x1463988 VA: 0x1463988
	private void DrawPlanDrawer(cPlan plan, PropertyDrawer drawer, bool isPlanNext) { }

	// RVA: 0x1463E04 Offset: 0x1463E04 VA: 0x1463E04
	private void DrawPlanActionInfoRow(GameObject templateRow, KeyValuePair<string, object> actionInfo, Transform parent) { }

	// RVA: 0x1464080 Offset: 0x1464080 VA: 0x1464080
	private void HidePlan() { }

	// RVA: 0x1464084 Offset: 0x1464084 VA: 0x1464084
	private void DrawPlanVisuals(bool isPlanNext, Dictionary<string, object> options) { }

	// RVA: 0x1463D60 Offset: 0x1463D60 VA: 0x1463D60
	public void HidePlanVisuals() { }

	// RVA: 0x14646DC Offset: 0x14646DC VA: 0x14646DC
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CF10 Offset: 0xE4CF10 VA: 0xE4CF10
	// RVA: 0x1464900 Offset: 0x1464900 VA: 0x1464900
	private void <Start>b__96_0(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CF20 Offset: 0xE4CF20 VA: 0xE4CF20
	// RVA: 0x146490C Offset: 0x146490C VA: 0x146490C
	private void <Start>b__96_1(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CF30 Offset: 0xE4CF30 VA: 0xE4CF30
	// RVA: 0x146491C Offset: 0x146491C VA: 0x146491C
	private void <Start>b__96_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CF40 Offset: 0xE4CF40 VA: 0xE4CF40
	// RVA: 0x1464A18 Offset: 0x1464A18 VA: 0x1464A18
	private void <Start>b__96_3(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CF50 Offset: 0xE4CF50 VA: 0xE4CF50
	// RVA: 0x1464A1C Offset: 0x1464A1C VA: 0x1464A1C
	private void <Start>b__96_4(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CF60 Offset: 0xE4CF60 VA: 0xE4CF60
	// RVA: 0x1464A20 Offset: 0x1464A20 VA: 0x1464A20
	private void <Start>b__96_5(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CF70 Offset: 0xE4CF70 VA: 0xE4CF70
	// RVA: 0x1464A24 Offset: 0x1464A24 VA: 0x1464A24
	private void <Start>b__96_6(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CF80 Offset: 0xE4CF80 VA: 0xE4CF80
	// RVA: 0x1464A28 Offset: 0x1464A28 VA: 0x1464A28
	private void <Start>b__96_7(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CF90 Offset: 0xE4CF90 VA: 0xE4CF90
	// RVA: 0x1464A2C Offset: 0x1464A2C VA: 0x1464A2C
	private void <Start>b__96_8(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CFA0 Offset: 0xE4CFA0 VA: 0xE4CFA0
	// RVA: 0x1464A30 Offset: 0x1464A30 VA: 0x1464A30
	private void <Start>b__96_9(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CFB0 Offset: 0xE4CFB0 VA: 0xE4CFB0
	// RVA: 0x1464A34 Offset: 0x1464A34 VA: 0x1464A34
	private void <Start>b__96_10() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CFC0 Offset: 0xE4CFC0 VA: 0xE4CFC0
	// RVA: 0x1464AB8 Offset: 0x1464AB8 VA: 0x1464AB8
	private void <Start>b__96_11() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CFD0 Offset: 0xE4CFD0 VA: 0xE4CFD0
	// RVA: 0x1464ABC Offset: 0x1464ABC VA: 0x1464ABC
	private void <Start>b__96_12() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CFE0 Offset: 0xE4CFE0 VA: 0xE4CFE0
	// RVA: 0x1464AC0 Offset: 0x1464AC0 VA: 0x1464AC0
	private void <Start>b__96_13() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CFF0 Offset: 0xE4CFF0 VA: 0xE4CFF0
	// RVA: 0x1464AD4 Offset: 0x1464AD4 VA: 0x1464AD4
	private void <Start>b__96_14() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D000 Offset: 0xE4D000 VA: 0xE4D000
	// RVA: 0x1464C04 Offset: 0x1464C04 VA: 0x1464C04
	private void <Start>b__96_15() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D010 Offset: 0xE4D010 VA: 0xE4D010
	// RVA: 0x1464D38 Offset: 0x1464D38 VA: 0x1464D38
	private void <Start>b__96_16() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D020 Offset: 0xE4D020 VA: 0xE4D020
	// RVA: 0x1464E88 Offset: 0x1464E88 VA: 0x1464E88
	private void <Start>b__96_17() { }
}

// Namespace: 
