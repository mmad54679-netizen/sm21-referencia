// namespace: (global)
// kind: class
// source: dump.cs lines 541633-541874

public class MenuSideBar : MonoBehaviour // TypeDefIndex: 10694
{
	// Fields
	public float secondsTakenToOpen; // 0x18
	public float easing; // 0x1C
	public float slideOffset; // 0x20
	public float minScale; // 0x24
	private Camera sideBarCamera; // 0x28
	private GraphicRaycaster sideBarRaycaster; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE47E20 Offset: 0xE47E20 VA: 0xE47E20
	private bool <Showing>k__BackingField; // 0x38
	private Camera menuCamera; // 0x40
	private CameraViewportOffsetter menuViewportOffsetter; // 0x48
	private bool gotFacilitiesCamera; // 0x50
	private bool arrowLeft; // 0x51
	private Camera facilitiesCamera; // 0x58
	private CameraViewportOffsetter facilitiesViewportOffsetter; // 0x60
	private CameraViewportOffsetter facilitiesOverlayViewportOffsetter; // 0x68
	private Vector3 menuCameraPosition; // 0x70
	private GraphicRaycaster[] gameCanvasRaycasters; // 0x80
	private GraphicRaycaster[] overlayCanvasRaycasters; // 0x88
	private GraphicRaycaster[] backgroundCanvasRaycasters; // 0x90
	private bool[] gameCanvasRaycasterStates; // 0x98
	private bool[] overlayCanvasRaycasterStates; // 0xA0
	private bool[] backgroundCanvasRaycasterStates; // 0xA8
	private Rect viewPortValidRect; // 0xB0
	private float t; // 0xC0
	private bool doneMoving; // 0xC4
	private RectTransform sideBarRect; // 0xC8
	private Vector2 sideBarIndent; // 0xD0
	private Vector2 sideBarPosition; // 0xD8
	private Vector3 sideBarScale; // 0xE0
	public static MenuSideBar instance; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE47E30 Offset: 0xE47E30 VA: 0xE47E30
	private bool <NavBarHasBeenSetUp>k__BackingField; // 0xEC
	private const int CLUB_TAB_DISPLAY = 1;
	private const int FACILITIES_TAB_DISPLAY = 2;
	private const int COMPETITIONS_TAB_DISPLAY = 3;
	private const int TRANSFERS_TAB_DISPLAY = 4;
	private const int SEARCH_TAB_DISPLAY = 5;
	private const int COMMUNITY_TAB_DISPLAY = 6;
	private const int SHOP_TAB_DISPLAY = 7;
	private const int SETTINGS_TAB_DISPLAY = 8;
	private const int OPP_CLUB_TAB_DISPLAY = 9;
	public static Dictionary<MenuSideBar.SecondSideBars, GameObject> secondSideBars; // 0x8
	[HideInInspector] // RVA: 0xE47E40 Offset: 0xE47E40 VA: 0xE47E40
	public MenuSideBar.SecondSideBars currentSideBar; // 0xF0
	[HeaderAttribute] // RVA: 0xE47E50 Offset: 0xE47E50 VA: 0xE47E50
	public Button closeBtn; // 0xF8
	public GameObject homeBtn; // 0x100
	public GameObject tacticsBtn; // 0x108
	public GameObject domesticcupBtn; // 0x110
	public GameObject contcupBtn; // 0x118
	public GameObject transfersBtn; // 0x120
	public GameObject shopBtn; // 0x128
	public Button settingsBtn; // 0x130
	public GameObject settingsBlob; // 0x138
	public GameObject searchBtn; // 0x140
	[HeaderAttribute] // RVA: 0xE47E88 Offset: 0xE47E88 VA: 0xE47E88
	public GameObject squadBtn; // 0x148
	public GameObject scheduleBtn; // 0x150
	public GameObject financeBtn; // 0x158
	public GameObject managerBtn; // 0x160
	[HeaderAttribute] // RVA: 0xE47EC0 Offset: 0xE47EC0 VA: 0xE47EC0
	public GameObject trainingBtn; // 0x168
	public GameObject scoutingBtn; // 0x170
	public GameObject youthBtn; // 0x178
	public GameObject stadiumBtn; // 0x180
	public GameObject clubzoneBtn; // 0x188
	[HeaderAttribute] // RVA: 0xE47EF8 Offset: 0xE47EF8 VA: 0xE47EF8
	public Sprite homeImg; // 0x190
	public Sprite tacticsImg; // 0x198
	public Sprite competitionsImg; // 0x1A0
	public Sprite transfersImg; // 0x1A8
	public Sprite shopImg; // 0x1B0
	public Sprite managerImg; // 0x1B8
	public Sprite searchImg; // 0x1C0
	[HeaderAttribute] // RVA: 0xE47F30 Offset: 0xE47F30 VA: 0xE47F30
	public Sprite squadImg; // 0x1C8
	public Sprite scheduleImg; // 0x1D0
	public Sprite financeImg; // 0x1D8
	[HeaderAttribute] // RVA: 0xE47F68 Offset: 0xE47F68 VA: 0xE47F68
	public Sprite trainingImg; // 0x1E0
	public Sprite scoutingImg; // 0x1E8
	public Sprite youthImg; // 0x1F0
	public Sprite stadiumImg; // 0x1F8
	public Sprite clubzoneImg; // 0x200
	[HeaderAttribute] // RVA: 0xE47FA0 Offset: 0xE47FA0 VA: 0xE47FA0
	public Sprite leagueImg; // 0x208
	public Sprite domesticcupImg; // 0x210
	public Sprite contcupImg; // 0x218
	private Image topbarimg; // 0x220
	private Image topbarArrow; // 0x228
	[HeaderAttribute] // RVA: 0xE47FD8 Offset: 0xE47FD8 VA: 0xE47FD8
	public GameObject leagueBtn; // 0x230
	public GameObject LastButtonClicked; // 0x238
	private bool reenabledRaycasters; // 0x240

	// Properties
	public bool Showing { get; set; }
	public bool NavBarHasBeenSetUp { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE6104C Offset: 0xE6104C VA: 0xE6104C
	// RVA: 0x1366A38 Offset: 0x1366A38 VA: 0x1366A38
	public bool get_Showing() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6105C Offset: 0xE6105C VA: 0xE6105C
	// RVA: 0x1366A40 Offset: 0x1366A40 VA: 0x1366A40
	private void set_Showing(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE6106C Offset: 0xE6106C VA: 0xE6106C
	// RVA: 0x1366A4C Offset: 0x1366A4C VA: 0x1366A4C
	public bool get_NavBarHasBeenSetUp() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6107C Offset: 0xE6107C VA: 0xE6107C
	// RVA: 0x1366A54 Offset: 0x1366A54 VA: 0x1366A54
	private void set_NavBarHasBeenSetUp(bool value) { }

	// RVA: 0x1366A60 Offset: 0x1366A60 VA: 0x1366A60
	private void Awake() { }

	// RVA: 0x1366FD8 Offset: 0x1366FD8 VA: 0x1366FD8
	private void Update() { }

	// RVA: 0x1367DE8 Offset: 0x1367DE8 VA: 0x1367DE8
	public void SideBarArrowSwap() { }

	// RVA: 0x1367AF8 Offset: 0x1367AF8 VA: 0x1367AF8
	public void ToggleSideBar(bool instant = False) { }

	// RVA: 0x1367F44 Offset: 0x1367F44 VA: 0x1367F44
	public void SetupNavBar() { }

	// RVA: 0x13688C4 Offset: 0x13688C4 VA: 0x13688C4
	public void DrawCompTabs(int countryID, int leagueID) { }

	// RVA: 0x13688C8 Offset: 0x13688C8 VA: 0x13688C8
	public void HideSideBarTabsForOutsideClub() { }

	// RVA: 0x1368BA0 Offset: 0x1368BA0 VA: 0x1368BA0
	public void PostMatchDesktopSideBar() { }

	// RVA: 0x1368BA4 Offset: 0x1368BA4 VA: 0x1368BA4
	public void ToggleSideBarContinueClick(int screenID) { }

	// RVA: 0x1366E9C Offset: 0x1366E9C VA: 0x1366E9C
	public void HighlightSelectedButton(GameObject button) { }

	// RVA: 0x1368EE8 Offset: 0x1368EE8 VA: 0x1368EE8
	public void UnSelectButton(GameObject lastButtonClicked) { }

	// RVA: 0x136905C Offset: 0x136905C VA: 0x136905C
	public void GoToFacility(FacilitySection.Type type) { }

	// RVA: 0x1368694 Offset: 0x1368694 VA: 0x1368694
	public void UpdateSupportBlobImages(bool hideBlobs = False) { }

	// RVA: 0x13675D4 Offset: 0x13675D4 VA: 0x13675D4
	public void ToggleAllRaycasters(bool toggleOn) { }

	// RVA: 0x136922C Offset: 0x136922C VA: 0x136922C
	public void .ctor() { }

	// RVA: 0x136930C Offset: 0x136930C VA: 0x136930C
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6108C Offset: 0xE6108C VA: 0xE6108C
	// RVA: 0x1369380 Offset: 0x1369380 VA: 0x1369380
	private void <SetupNavBar>b__93_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6109C Offset: 0xE6109C VA: 0xE6109C
	// RVA: 0x1369424 Offset: 0x1369424 VA: 0x1369424
	private void <SetupNavBar>b__93_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE610AC Offset: 0xE610AC VA: 0xE610AC
	// RVA: 0x13694FC Offset: 0x13694FC VA: 0x13694FC
	private void <SetupNavBar>b__93_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE610BC Offset: 0xE610BC VA: 0xE610BC
	// RVA: 0x1369648 Offset: 0x1369648 VA: 0x1369648
	private void <SetupNavBar>b__93_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE610CC Offset: 0xE610CC VA: 0xE610CC
	// RVA: 0x1369794 Offset: 0x1369794 VA: 0x1369794
	private void <SetupNavBar>b__93_4() { }

	[CompilerGeneratedAttribute] // RVA: 0xE610DC Offset: 0xE610DC VA: 0xE610DC
	// RVA: 0x13698E0 Offset: 0x13698E0 VA: 0x13698E0
	private void <SetupNavBar>b__93_5() { }

	[CompilerGeneratedAttribute] // RVA: 0xE610EC Offset: 0xE610EC VA: 0xE610EC
	// RVA: 0x1369984 Offset: 0x1369984 VA: 0x1369984
	private void <SetupNavBar>b__93_6() { }

	[CompilerGeneratedAttribute] // RVA: 0xE610FC Offset: 0xE610FC VA: 0xE610FC
	// RVA: 0x1369A3C Offset: 0x1369A3C VA: 0x1369A3C
	private void <SetupNavBar>b__93_7() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6110C Offset: 0xE6110C VA: 0xE6110C
	// RVA: 0x1369ABC Offset: 0x1369ABC VA: 0x1369ABC
	private void <SetupNavBar>b__93_8() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6111C Offset: 0xE6111C VA: 0xE6111C
	// RVA: 0x1369C40 Offset: 0x1369C40 VA: 0x1369C40
	private void <SetupNavBar>b__93_9() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6112C Offset: 0xE6112C VA: 0xE6112C
	// RVA: 0x1369CE4 Offset: 0x1369CE4 VA: 0x1369CE4
	private void <SetupNavBar>b__93_10() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6113C Offset: 0xE6113C VA: 0xE6113C
	// RVA: 0x1369D88 Offset: 0x1369D88 VA: 0x1369D88
	private void <SetupNavBar>b__93_11() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6114C Offset: 0xE6114C VA: 0xE6114C
	// RVA: 0x1369E2C Offset: 0x1369E2C VA: 0x1369E2C
	private void <SetupNavBar>b__93_12() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6115C Offset: 0xE6115C VA: 0xE6115C
	// RVA: 0x1369F04 Offset: 0x1369F04 VA: 0x1369F04
	private void <SetupNavBar>b__93_13() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6116C Offset: 0xE6116C VA: 0xE6116C
	// RVA: 0x1369FFC Offset: 0x1369FFC VA: 0x1369FFC
	private void <SetupNavBar>b__93_14() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6117C Offset: 0xE6117C VA: 0xE6117C
	// RVA: 0x136A0F4 Offset: 0x136A0F4 VA: 0x136A0F4
	private void <SetupNavBar>b__93_15() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6118C Offset: 0xE6118C VA: 0xE6118C
	// RVA: 0x136A1EC Offset: 0x136A1EC VA: 0x136A1EC
	private void <SetupNavBar>b__93_16() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6119C Offset: 0xE6119C VA: 0xE6119C
	// RVA: 0x136A2E4 Offset: 0x136A2E4 VA: 0x136A2E4
	private void <SetupNavBar>b__93_17() { }
}

// Namespace: 
