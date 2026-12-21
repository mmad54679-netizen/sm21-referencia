// namespace: (global)
// kind: class
// source: dump.cs lines 534690-534926

public class TacticsScreen : MonoBehaviour // TypeDefIndex: 10507
{
	// Fields
	private GameObject modalPanel; // 0x18
	private GameObject blankSpaceContainer; // 0x20
	private GameObject posZones; // 0x28
	private GameObject formationContainer; // 0x30
	private GameObject subsContainer; // 0x38
	private GameObject squadContainer; // 0x40
	private GameObject formationSelectPanel; // 0x48
	private GameObject saveFormationPanel; // 0x50
	private GameObject saveFormationPlayerContainer; // 0x58
	private GameObject saveInstructionContainer; // 0x60
	private Button saveSlot1Btn; // 0x68
	private Button saveSlot2Btn; // 0x70
	private Button saveSlot3Btn; // 0x78
	private Button formationPanelBtn; // 0x80
	private GameObject playerRolesPanel; // 0x88
	private Button playerRolesBtn; // 0x90
	private Button autoPickBtn; // 0x98
	private GameObject teamCohesion; // 0xA0
	public Text teamCohesionBeforeBoost; // 0xA8
	private GameObject instructionsScreen; // 0xB0
	private GameObject statsScreen; // 0xB8
	private Button instructionBtn; // 0xC0
	private Button StatsBtn; // 0xC8
	private Button saveFormationBtn; // 0xD0
	private Button boostsBtn; // 0xD8
	private GameObject boostPanel; // 0xE0
	private byte formationID; // 0xE8
	private byte widthStyle; // 0xE9
	private float menatalityValue; // 0xEC
	private float backlineValue; // 0xF0
	private int customFormationIDSelected; // 0xF4
	public static TacticsPlayer playerDragged; // 0x0
	public static bool RolesMode; // 0x8
	public static bool BoostsMode; // 0x9
	public static TacticsScreen.BoostType CurrentBoostType; // 0xC
	public Animator chemAnim; // 0xF8
	private bool initialised; // 0x100

	// Methods

	// RVA: 0x157474C Offset: 0x157474C VA: 0x157474C
	private void Start() { }

	// RVA: 0x15754DC Offset: 0x15754DC VA: 0x15754DC
	private void OnEnable() { }

	// RVA: 0x1575724 Offset: 0x1575724 VA: 0x1575724
	private void Update() { }

	// RVA: 0x157486C Offset: 0x157486C VA: 0x157486C
	public void InitTacticsScreen() { }

	// RVA: 0x1575648 Offset: 0x1575648 VA: 0x1575648
	public void UpdateTacticsScreen() { }

	// RVA: 0x15725AC Offset: 0x15725AC VA: 0x15725AC
	public void UpdateBoostsButtonValue() { }

	// RVA: 0x1577624 Offset: 0x1577624 VA: 0x1577624
	private void InitMainSceneTacticsScreen() { }

	// RVA: 0x15776B8 Offset: 0x15776B8 VA: 0x15776B8
	private void InitMatchTacticsScreen() { }

	// RVA: 0x1577AC8 Offset: 0x1577AC8 VA: 0x1577AC8
	private void AutoPickTeam() { }

	// RVA: 0x1576830 Offset: 0x1576830 VA: 0x1576830
	private void InitPlayersOnPitch() { }

	// RVA: 0x15763E4 Offset: 0x15763E4 VA: 0x15763E4
	private void InitBlankSpaces() { }

	// RVA: 0x1576CAC Offset: 0x1576CAC VA: 0x1576CAC
	private void InitSubs() { }

	// RVA: 0x1577904 Offset: 0x1577904 VA: 0x1577904
	private void InitSquad() { }

	// RVA: 0x1576E18 Offset: 0x1576E18 VA: 0x1576E18
	private void InitFormationPanel() { }

	// RVA: 0x1575884 Offset: 0x1575884 VA: 0x1575884
	private void InitSaveFormationPanel() { }

	// RVA: 0x1577B58 Offset: 0x1577B58 VA: 0x1577B58
	private void LoadCustomFormation(int formationID) { }

	// RVA: 0x1578070 Offset: 0x1578070 VA: 0x1578070
	private void DrawSaveFormationPlayers(int formationID, bool savedFormation = False) { }

	// RVA: 0x157840C Offset: 0x157840C VA: 0x157840C
	private void DrawSavedInstructions(cInstructions instructions) { }

	// RVA: 0x1578ACC Offset: 0x1578ACC VA: 0x1578ACC
	public void UpdateSoftSaveUI() { }

	// RVA: 0x1578D04 Offset: 0x1578D04 VA: 0x1578D04
	public void UpdateFormationUI() { }

	// RVA: 0x15790DC Offset: 0x15790DC VA: 0x15790DC
	private void UpdateSaveFormationBtns(int formationIDAssigned) { }

	// RVA: 0x15793FC Offset: 0x15793FC VA: 0x15793FC
	private void ShowSaveFormationPanel() { }

	// RVA: 0x157556C Offset: 0x157556C VA: 0x157556C
	private void CloseAllPanels() { }

	// RVA: 0x1579458 Offset: 0x1579458 VA: 0x1579458
	private void ShowFormationPanel() { }

	// RVA: 0x1577C88 Offset: 0x1577C88 VA: 0x1577C88
	public void ChangeFormation(byte formationID) { }

	// RVA: 0x15726B0 Offset: 0x15726B0 VA: 0x15726B0
	public void UpdateTeamCohesion(bool triggerAnim) { }

	// RVA: 0x1577554 Offset: 0x1577554 VA: 0x1577554
	public void UpdatateOldTeamCohesion() { }

	// RVA: 0x157949C Offset: 0x157949C VA: 0x157949C
	private void ShowTeamInstructions() { }

	// RVA: 0x15794E0 Offset: 0x15794E0 VA: 0x15794E0
	private void ShowStatsScreen() { }

	// RVA: 0x1575374 Offset: 0x1575374 VA: 0x1575374
	public void ReInitialiseTactics() { }

	// RVA: 0x1579524 Offset: 0x1579524 VA: 0x1579524
	private void ToggleRolesMode() { }

	// RVA: 0x15798D8 Offset: 0x15798D8 VA: 0x15798D8
	private void SelectBoost(TacticsScreen.BoostType boost) { }

	// RVA: 0x157996C Offset: 0x157996C VA: 0x157996C
	private void ToggleBoostMode() { }

	// RVA: 0x15796C0 Offset: 0x15796C0 VA: 0x15796C0
	private void SwitchBoostImage() { }

	// RVA: 0x1579AAC Offset: 0x1579AAC VA: 0x1579AAC
	public void .ctor() { }

	// RVA: 0x1579AB4 Offset: 0x1579AB4 VA: 0x1579AB4
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FE3C Offset: 0xE5FE3C VA: 0xE5FE3C
	// RVA: 0x1579AB8 Offset: 0x1579AB8 VA: 0x1579AB8
	private void <InitTacticsScreen>b__41_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FE4C Offset: 0xE5FE4C VA: 0xE5FE4C
	// RVA: 0x1579ABC Offset: 0x1579ABC VA: 0x1579ABC
	private void <InitTacticsScreen>b__41_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FE5C Offset: 0xE5FE5C VA: 0xE5FE5C
	// RVA: 0x1579AC0 Offset: 0x1579AC0 VA: 0x1579AC0
	private void <InitTacticsScreen>b__41_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FE6C Offset: 0xE5FE6C VA: 0xE5FE6C
	// RVA: 0x1579AE4 Offset: 0x1579AE4 VA: 0x1579AE4
	private void <InitTacticsScreen>b__41_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FE7C Offset: 0xE5FE7C VA: 0xE5FE7C
	// RVA: 0x1579AE8 Offset: 0x1579AE8 VA: 0x1579AE8
	private void <InitTacticsScreen>b__41_4() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FE8C Offset: 0xE5FE8C VA: 0xE5FE8C
	// RVA: 0x1579AEC Offset: 0x1579AEC VA: 0x1579AEC
	private void <InitTacticsScreen>b__41_5() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FE9C Offset: 0xE5FE9C VA: 0xE5FE9C
	// RVA: 0x1579AF0 Offset: 0x1579AF0 VA: 0x1579AF0
	private void <InitTacticsScreen>b__41_6() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FEAC Offset: 0xE5FEAC VA: 0xE5FEAC
	// RVA: 0x1579B14 Offset: 0x1579B14 VA: 0x1579B14
	private void <InitTacticsScreen>b__41_7() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FEBC Offset: 0xE5FEBC VA: 0xE5FEBC
	// RVA: 0x1579B18 Offset: 0x1579B18 VA: 0x1579B18
	private void <InitTacticsScreen>b__41_8() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FECC Offset: 0xE5FECC VA: 0xE5FECC
	// RVA: 0x1579B20 Offset: 0x1579B20 VA: 0x1579B20
	private void <InitTacticsScreen>b__41_9() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FEDC Offset: 0xE5FEDC VA: 0xE5FEDC
	// RVA: 0x1579B28 Offset: 0x1579B28 VA: 0x1579B28
	private void <InitTacticsScreen>b__41_10() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FEEC Offset: 0xE5FEEC VA: 0xE5FEEC
	// RVA: 0x1579B30 Offset: 0x1579B30 VA: 0x1579B30
	private void <InitTacticsScreen>b__41_11() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FEFC Offset: 0xE5FEFC VA: 0xE5FEFC
	// RVA: 0x1579B38 Offset: 0x1579B38 VA: 0x1579B38
	private void <InitTacticsScreen>b__41_12() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FF0C Offset: 0xE5FF0C VA: 0xE5FF0C
	// RVA: 0x1579B40 Offset: 0x1579B40 VA: 0x1579B40
	private void <InitTacticsScreen>b__41_13() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FF1C Offset: 0xE5FF1C VA: 0xE5FF1C
	// RVA: 0x1579B44 Offset: 0x1579B44 VA: 0x1579B44
	private void <InitMatchTacticsScreen>b__45_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FF2C Offset: 0xE5FF2C VA: 0xE5FF2C
	// RVA: 0x1579B68 Offset: 0x1579B68 VA: 0x1579B68
	private void <InitMatchTacticsScreen>b__45_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FF3C Offset: 0xE5FF3C VA: 0xE5FF3C
	// RVA: 0x1579B8C Offset: 0x1579B8C VA: 0x1579B8C
	private void <InitSaveFormationPanel>b__52_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FF4C Offset: 0xE5FF4C VA: 0xE5FF4C
	// RVA: 0x1579B94 Offset: 0x1579B94 VA: 0x1579B94
	private void <InitSaveFormationPanel>b__52_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FF5C Offset: 0xE5FF5C VA: 0xE5FF5C
	// RVA: 0x1579B9C Offset: 0x1579B9C VA: 0x1579B9C
	private void <InitSaveFormationPanel>b__52_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FF6C Offset: 0xE5FF6C VA: 0xE5FF6C
	// RVA: 0x1579BA4 Offset: 0x1579BA4 VA: 0x1579BA4
	private void <InitSaveFormationPanel>b__52_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FF7C Offset: 0xE5FF7C VA: 0xE5FF7C
	// RVA: 0x1579C30 Offset: 0x1579C30 VA: 0x1579C30
	private void <InitSaveFormationPanel>b__52_4() { }
}

// Namespace: 
