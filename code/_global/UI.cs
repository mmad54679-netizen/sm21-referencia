// namespace: (global)
// kind: class
// source: dump.cs lines 542930-543505

public class UI : MonoBehaviour // TypeDefIndex: 10718
{
	// Fields
	private static bool isFirstDraw; // 0x0
	public int g_currentscreen; // 0x18
	public InboxScreen inboxScreen; // 0x20
	public WorldNewsScreen worldNewsScreen; // 0x28
	public Squad squadScreen; // 0x30
	public BoardScreen boardScreen; // 0x38
	public ClubPickerScreen clubPickerScreen; // 0x40
	public ClubWorldScreen clubWorldScreen; // 0x48
	private ScreenGroupHorizontal homeScreenGroup; // 0x50
	private ScreenGroupHorizontal squadScreenGroup; // 0x58
	private ScreenGroupHorizontal managerScreenGroup; // 0x60
	private ScreenGroupHorizontal financeScreenGroup; // 0x68
	private ScreenGroupHorizontal tacticsScreenGroup; // 0x70
	private ScreenGroupHorizontal youthScreenGroup; // 0x78
	private ScreenGroupHorizontal scoutScreenGroup; // 0x80
	private ScreenGroupHorizontal trainingScreenGroup; // 0x88
	private ScreenGroupHorizontal transfersScreenGroup; // 0x90
	private ScreenGroupHorizontal clubzoneScreenGroup; // 0x98
	private ScreenGroupHorizontal leagueScreenGroup; // 0xA0
	private ScreenGroupHorizontal domesticcupsScreenGroup; // 0xA8
	private ScreenGroupHorizontal continentalcupsScreenGroup; // 0xB0
	private ScreenGroupHorizontal shopScreenGroup; // 0xB8
	private ScreenGroupHorizontal scheduleScreenGroup; // 0xC0
	private ScreenGroupHorizontal searchesScreenGroup; // 0xC8
	private KeyValuePair<bool, Constants.eScreenGroup> screenGroupLookup; // 0xD0
	private bool showingNewGroup; // 0xD8
	public OverviewScreen overviewScreen; // 0xE0
	public OverviewScreen unmanagedOverviewScreen; // 0xE8
	public ScheduleScreen scheduleScreen; // 0xF0
	public TacticsScreen tacticsScreen; // 0xF8
	public ClubProfileScreen clubProfileScreen; // 0x100
	public PlayerCompareScreen playerCompareScreen; // 0x108
	public ManagerScreen managerScreen; // 0x110
	public ClubSearchScreen searchScreen; // 0x118
	public ClubSearchScreen playerTransfersSearchScreen; // 0x120
	public SearchClubScreen searchClubScreen; // 0x128
	public Squad unmanagedSquadScreen; // 0x130
	public StadiumScreen unmanagedStadiumScreen; // 0x138
	public ScheduleScreen unmanagedScheduleScreen; // 0x140
	public ClubTransfersScreen unmanagedTransfersScreen; // 0x148
	public FinanceScreen financeScreen; // 0x150
	public MatchdayResultsFixturesScreen matchdayResultsFixturesScreen; // 0x158
	public TrainingScreen trainingScreen; // 0x160
	public ClubListScreen clubListScreen; // 0x168
	public MatchPreviewScreen matchPreviewScreen; // 0x170
	public MatchReportScreen matchReportScreen; // 0x178
	public ScheduleDebugScreen scheduleDebugScreen; // 0x180
	public CupDrawScreen cupDrawScreen; // 0x188
	public ClubTransfersScreen clubTransfersScreen; // 0x190
	public ClubSearchScreen transferPlayerSearchScreen; // 0x198
	public WorldTransfersScreen worldTransfersScreen; // 0x1A0
	public StadiumScreen stadiumScreen; // 0x1A8
	public ShopScreen shopScreen; // 0x1B0
	public FacilitiesOverviewScreen facilitiesOverviewScreen; // 0x1B8
	public Facilities3D facilities3D; // 0x1C0
	public TransferScreen transferScreen; // 0x1C8
	public ChallengeSelectScreen ChallengeSelectScreen; // 0x1D0
	public ChallengeScreen ChallengeScreen; // 0x1D8
	public Coroutine clubContinueImage; // 0x1E0
	public bool inGame; // 0x1E8
	[HideInInspector] // RVA: 0xE48120 Offset: 0xE48120 VA: 0xE48120
	public GameObject overlayCanvas; // 0x1F0
	private Vector3 overlayCanvasPosition; // 0x1F8
	[HideInInspector] // RVA: 0xE48130 Offset: 0xE48130 VA: 0xE48130
	public GameObject gameCanvas; // 0x208
	public Canvas gameCanvasRef; // 0x210
	private Vector3 gameCanvasPosition; // 0x218
	private Vector3 gameCanvasScale; // 0x224
	private Vector3 gameCanvasEuler; // 0x230
	[HideInInspector] // RVA: 0xE48140 Offset: 0xE48140 VA: 0xE48140
	public GameObject backgroundCanvas; // 0x240
	private Vector3 backgroundCanvasPosition; // 0x248
	private bool facilityMode; // 0x254
	public bool facilityCameraNeedsResetting; // 0x255
	public GameObject background; // 0x258
	public GameObject screenHolder; // 0x260
	public GameObject topBar; // 0x268
	private GameObject modalController; // 0x270
	private static UI instance; // 0x8
	private Toast toast; // 0x278
	private Toast saveToast; // 0x280
	private Toast musicToast; // 0x288
	private Toast challengeToast; // 0x290
	private GameObject ClubBtn; // 0x298
	private GameObject CompetitionsBtn; // 0x2A0
	private GameObject SearchBtn; // 0x2A8
	private GameObject TransfersBtn; // 0x2B0
	private GameObject ShopBtn; // 0x2B8
	public static Dictionary<int, GameObject> screens; // 0x10
	private bool menuShown; // 0x2C0
	public bool mainMenuMoving; // 0x2C1
	private bool screenMoving; // 0x2C2
	private GameObject movingScreen; // 0x2C8
	public bool backBtnPressed; // 0x2D0
	private Dictionary<int, Vector3> screenStartPos; // 0x2D8
	public Dictionary<int, Sprite> countryFlagImages; // 0x2E0
	private short oppClubID; // 0x2E8
	public Sprite arrow1; // 0x2F0
	public Sprite arrow2; // 0x2F8
	public Sprite arrow3; // 0x300
	public Sprite arrow4; // 0x308
	public Sprite arrow5; // 0x310
	public Sprite arrow6; // 0x318
	public Sprite arrow7; // 0x320
	public Sprite arrow8; // 0x328
	public Sprite arrow9; // 0x330
	public Sprite arrow10; // 0x338
	public Sprite arrowNeutral; // 0x340
	public Sprite StarOn; // 0x348
	public Sprite StarOff; // 0x350
	public Sprite StarHalf; // 0x358
	public Sprite FitnessBoost; // 0x360
	public Sprite MoraleBoost; // 0x368
	public Sprite HealBoost; // 0x370
	public Sprite SuspensionBoost; // 0x378
	public GameObject pointsToken; // 0x380
	private bool topBarManagerPointsIncreasing; // 0x388
	private int addedManagerPoints; // 0x38C
	private bool loadingUI; // 0x390
	private GameObject settingsBlob; // 0x398
	private GameObject helpBlob; // 0x3A0
	public bool firstTacticsScreen; // 0x3A8
	public bool firstHomeScreen; // 0x3A9
	public bool firstClubScreen; // 0x3AA
	public bool firstFacilitiesScreen; // 0x3AB
	public bool firstShopScreen; // 0x3AC
	private GameObject clubTabs; // 0x3B0
	private GameObject oppClubTabs; // 0x3B8
	private GameObject facilitiesTab; // 0x3C0
	private GameObject competitionTabs; // 0x3C8
	private GameObject transfersTabs; // 0x3D0
	private GameObject searchTabs; // 0x3D8
	private GameObject communityTabs; // 0x3E0
	private GameObject shopTabs; // 0x3E8
	private GameObject settingsTabs; // 0x3F0
	private GameObject squadTab; // 0x3F8
	private GameObject tacticsTab; // 0x400
	private GameObject scheduleTab; // 0x408
	private GameObject clubTransferTab; // 0x410
	private GameObject financeTab; // 0x418
	private GameObject managerTab; // 0x420
	public GameObject facilities3DPrefab; // 0x428
	private int _newsFeedCount; // 0x430
	private List<int> DesktopScreensToExcludeFromResize; // 0x438
	private float worldToPixelRatio; // 0x440
	public bool isUltraThinScreen; // 0x444
	public bool isIPhoneX; // 0x445
	private const float IPHONE_X_WIDTH = 2160;
	public float screenMargin; // 0x448
	private float desktopScreenWidth; // 0x44C
	private float desktopScreenHeight; // 0x450
	private bool desktopResizeStarted; // 0x454
	public bool isSecondBarHoverShowing; // 0x455
	public bool isBackBtnPressed; // 0x456
	public bool instantMatchMode; // 0x457
	private Vector2 screenReferenceResolution; // 0x458
	[CompilerGeneratedAttribute] // RVA: 0xE48150 Offset: 0xE48150 VA: 0xE48150
	private static Action OnContinueClick; // 0x18
	private int debugToolsKeyRequired; // 0x460
	private int debugToolsKeyCount; // 0x464
	public bool canSwipeScreen; // 0x468
	public bool TopBarVisable; // 0x469
	public int lastUsedScreenID; // 0x46C
	public object lastUsedScreenOpts; // 0x470

	// Properties
	public ScreenGroupHorizontal YouthScreenGroup { get; }
	public ScreenGroupHorizontal ScoutScreenGroup { get; }
	public ScreenGroupHorizontal TrainingScreenGroup { get; }
	public ScreenGroupHorizontal ClubzoneScreenGroup { get; }
	public bool FacilityMode { get; }
	public short OppClubID { get; }
	public float WorldToPixelRatio { get; }
	public Vector2 ScreenReferenceResolution { get; }

	// Methods

	// RVA: 0x124332C Offset: 0x124332C VA: 0x124332C
	public ScreenGroupHorizontal get_YouthScreenGroup() { }

	// RVA: 0x1243334 Offset: 0x1243334 VA: 0x1243334
	public ScreenGroupHorizontal get_ScoutScreenGroup() { }

	// RVA: 0x124333C Offset: 0x124333C VA: 0x124333C
	public ScreenGroupHorizontal get_TrainingScreenGroup() { }

	// RVA: 0x1243344 Offset: 0x1243344 VA: 0x1243344
	public ScreenGroupHorizontal get_ClubzoneScreenGroup() { }

	// RVA: 0x124334C Offset: 0x124334C VA: 0x124334C
	public bool get_FacilityMode() { }

	// RVA: 0x1243354 Offset: 0x1243354 VA: 0x1243354
	public short get_OppClubID() { }

	// RVA: 0x124335C Offset: 0x124335C VA: 0x124335C
	public float get_WorldToPixelRatio() { }

	// RVA: 0x1243364 Offset: 0x1243364 VA: 0x1243364
	public Vector2 get_ScreenReferenceResolution() { }

	[CompilerGeneratedAttribute] // RVA: 0xE61414 Offset: 0xE61414 VA: 0xE61414
	// RVA: 0x1243370 Offset: 0x1243370 VA: 0x1243370
	public static void add_OnContinueClick(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE61424 Offset: 0xE61424 VA: 0xE61424
	// RVA: 0x1243460 Offset: 0x1243460 VA: 0x1243460
	public static void remove_OnContinueClick(Action value) { }

	// RVA: 0x1243550 Offset: 0x1243550 VA: 0x1243550
	public static void ContinueClick() { }

	// RVA: 0x12435CC Offset: 0x12435CC VA: 0x12435CC
	public void ShowNormalModeBackground() { }

	// RVA: 0x124365C Offset: 0x124365C VA: 0x124365C
	public void SetupUI() { }

	// RVA: 0x1243F6C Offset: 0x1243F6C VA: 0x1243F6C
	public void SetupUIMatch() { }

	// RVA: 0x1243FC4 Offset: 0x1243FC4 VA: 0x1243FC4
	public void InitClubOverViewScreen() { }

	// RVA: 0x1244050 Offset: 0x1244050 VA: 0x1244050
	public void ClearScreens() { }

	[IteratorStateMachineAttribute] // RVA: 0xE61434 Offset: 0xE61434 VA: 0xE61434
	// RVA: 0x1243EFC Offset: 0x1243EFC VA: 0x1243EFC
	private IEnumerator PollForSaveError() { }

	// RVA: 0x1245B58 Offset: 0x1245B58 VA: 0x1245B58
	private void Awake() { }

	// RVA: 0x1245C28 Offset: 0x1245C28 VA: 0x1245C28
	private void Update() { }

	[IteratorStateMachineAttribute] // RVA: 0xE61498 Offset: 0xE61498 VA: 0xE61498
	// RVA: 0x1246E14 Offset: 0x1246E14 VA: 0x1246E14
	private IEnumerator ResizeDesktopScreen() { }

	// RVA: 0x123B538 Offset: 0x123B538 VA: 0x123B538
	public static UI GetInstance() { }

	// RVA: 0x1247040 Offset: 0x1247040 VA: 0x1247040
	private void HideInGameUI() { }

	// RVA: 0x1247044 Offset: 0x1247044 VA: 0x1247044
	public Sprite GetBoostSprite(string boost) { }

	// RVA: 0x1247128 Offset: 0x1247128 VA: 0x1247128
	public Sprite GetAttributeSprite(float attr) { }

	// RVA: 0x12471C4 Offset: 0x12471C4 VA: 0x12471C4
	public void FillFacilityLevel(GameObject starContainer, int level) { }

	// RVA: 0x12472F8 Offset: 0x12472F8 VA: 0x12472F8
	public Sprite GetMoralSprite(int morale) { }

	// RVA: 0x124736C Offset: 0x124736C VA: 0x124736C
	public Sprite GetConfidenceSprite(int confidence) { }

	// RVA: 0x1246154 Offset: 0x1246154 VA: 0x1246154
	private void AddOverlayOnclicks() { }

	[IteratorStateMachineAttribute] // RVA: 0xE614FC Offset: 0xE614FC VA: 0xE614FC
	// RVA: 0x1247414 Offset: 0x1247414 VA: 0x1247414
	private IEnumerator FixTopBarAfterAccountSwitch() { }

	// RVA: 0x1247484 Offset: 0x1247484 VA: 0x1247484
	private void DesktopAddOverlayOnclicks() { }

	[IteratorStateMachineAttribute] // RVA: 0xE61560 Offset: 0xE61560 VA: 0xE61560
	// RVA: 0x1247A98 Offset: 0x1247A98 VA: 0x1247A98
	private IEnumerator ShowHideSidebar() { }

	[IteratorStateMachineAttribute] // RVA: 0xE615C4 Offset: 0xE615C4 VA: 0xE615C4
	// RVA: 0x1247B08 Offset: 0x1247B08 VA: 0x1247B08
	private IEnumerator SlideScreenTransition(GameObject screenEntering, int screenID) { }

	// RVA: 0x1247B8C Offset: 0x1247B8C VA: 0x1247B8C
	public bool CheckLastInStackScreenID(int screenID) { }

	// RVA: 0x1247C48 Offset: 0x1247C48 VA: 0x1247C48
	public void AddToStack(int screenID) { }

	// RVA: 0x1247C50 Offset: 0x1247C50 VA: 0x1247C50
	public void AddToStack(int screenID, object opts) { }

	// RVA: 0x1247D14 Offset: 0x1247D14 VA: 0x1247D14
	public void ClearStack() { }

	// RVA: 0x1247DC0 Offset: 0x1247DC0 VA: 0x1247DC0
	public void RemoveFromStack(int index) { }

	[IteratorStateMachineAttribute] // RVA: 0xE61628 Offset: 0xE61628 VA: 0xE61628
	// RVA: 0x1247E78 Offset: 0x1247E78 VA: 0x1247E78
	public IEnumerator ContinueButtonClick(Button continueButton, Button secondaryButton) { }

	// RVA: 0x1247EFC Offset: 0x1247EFC VA: 0x1247EFC
	private void DoneContinuing(object result) { }

	// RVA: 0x124802C Offset: 0x124802C VA: 0x124802C
	public void UpdateLoadingSpinnerText() { }

	[IteratorStateMachineAttribute] // RVA: 0xE6168C Offset: 0xE6168C VA: 0xE6168C
	// RVA: 0x124825C Offset: 0x124825C VA: 0x124825C
	private IEnumerator ChangeScene(string sceneName) { }

	// RVA: 0x1246D24 Offset: 0x1246D24 VA: 0x1246D24
	public void BackButton() { }

	// RVA: 0x12482CC Offset: 0x12482CC VA: 0x12482CC
	private void BackButtonMainScene() { }

	// RVA: 0x12485D0 Offset: 0x12485D0 VA: 0x12485D0
	public void ShowLoadGameBtn() { }

	// RVA: 0x1248690 Offset: 0x1248690 VA: 0x1248690
	public void SetCrazySportsLogoImages() { }

	// RVA: 0x1248698 Offset: 0x1248698 VA: 0x1248698
	public void CheckForCloudSaves() { }

	// RVA: 0x124869C Offset: 0x124869C VA: 0x124869C
	public void SetNewsFeedTime() { }

	// RVA: 0x124890C Offset: 0x124890C VA: 0x124890C
	private void NewsFeedTimerCallback(UnityWebRequest response) { }

	// RVA: 0x1248910 Offset: 0x1248910 VA: 0x1248910
	public void UpdateSplashScreenSettingsBlob() { }

	// RVA: 0x1248A84 Offset: 0x1248A84 VA: 0x1248A84
	public void UpdateNewsFeedBlob() { }

	// RVA: 0x1248D70 Offset: 0x1248D70 VA: 0x1248D70
	private void ShowClubPickerLoadingPanel() { }

	// RVA: 0x124B990 Offset: 0x124B990 VA: 0x124B990
	private string GetSaveFileVersionType(int recentSaveID) { }

	// RVA: 0x124BA3C Offset: 0x124BA3C VA: 0x124BA3C
	public void openSocialMedia(UI.SocialMedia selectedMedia) { }

	// RVA: 0x124BB24 Offset: 0x124BB24 VA: 0x124BB24
	public static string GetWikiLanguageCodeFromSystemLanguage(string systemLanguage) { }

	// RVA: 0x124BC8C Offset: 0x124BC8C VA: 0x124BC8C
	public void ShowLoadGameButton() { }

	// RVA: 0x124BD4C Offset: 0x124BD4C VA: 0x124BD4C
	public void StartNewGameRoutinesFromModalController() { }

	// RVA: 0x124BE60 Offset: 0x124BE60 VA: 0x124BE60
	public void StartNewChallengeRoutinesFromModalController() { }

	[IteratorStateMachineAttribute] // RVA: 0xE616F0 Offset: 0xE616F0 VA: 0xE616F0
	// RVA: 0x124BEF0 Offset: 0x124BEF0 VA: 0x124BEF0
	public IEnumerator NewChallengeCoroutine(bool checkDataPackAge = True) { }

	[IteratorStateMachineAttribute] // RVA: 0xE61754 Offset: 0xE61754 VA: 0xE61754
	// RVA: 0x124BDDC Offset: 0x124BDDC VA: 0x124BDDC
	public IEnumerator NewGameCoroutine(bool checkDataPackAge = True) { }

	[IteratorStateMachineAttribute] // RVA: 0xE617B8 Offset: 0xE617B8 VA: 0xE617B8
	// RVA: 0x124BF74 Offset: 0x124BF74 VA: 0x124BF74
	public IEnumerator LoadCompletedChallenge(int slotID) { }

	[IteratorStateMachineAttribute] // RVA: 0xE6181C Offset: 0xE6181C VA: 0xE6181C
	// RVA: 0x124BFF4 Offset: 0x124BFF4 VA: 0x124BFF4
	public IEnumerator LoadSaveGameButtonClickHandler(int slotID) { }

	// RVA: 0x124C074 Offset: 0x124C074 VA: 0x124C074
	public void ShowGenericLoading(string specificText) { }

	// RVA: 0x124C358 Offset: 0x124C358 VA: 0x124C358
	public void HideGenericLoading() { }

	// RVA: 0x124C460 Offset: 0x124C460 VA: 0x124C460
	public void ShowNoConnectionOnFirstAppLaunch() { }

	// RVA: 0x124C740 Offset: 0x124C740 VA: 0x124C740
	public static void SetLoadingScreenStatus(string text, float progress = 0) { }

	// RVA: 0x124C9E4 Offset: 0x124C9E4 VA: 0x124C9E4
	private void DoneLoading(object result) { }

	// RVA: 0x124CDD0 Offset: 0x124CDD0 VA: 0x124CDD0
	public void setInGame(bool set) { }

	// RVA: 0x124CC38 Offset: 0x124CC38 VA: 0x124CC38
	public void DrawInGameUI() { }

	// RVA: 0x124CDDC Offset: 0x124CDDC VA: 0x124CDDC
	public void FacilitiesTopBar(bool show = False) { }

	// RVA: 0x124421C Offset: 0x124421C VA: 0x124421C
	public void UpdateTopBar() { }

	// RVA: 0x124CFE4 Offset: 0x124CFE4 VA: 0x124CFE4
	public void UpdateClubPointsBlobs() { }

	// RVA: 0x124D1EC Offset: 0x124D1EC VA: 0x124D1EC
	public void UpdateFacilitiesBlobs() { }

	// RVA: 0x124D218 Offset: 0x124D218 VA: 0x124D218
	public void UpdateFacilitiesSideBarBlobs() { }

	// RVA: 0x124D21C Offset: 0x124D21C VA: 0x124D21C
	public bool IsFacilityScreen(int screenID) { }

	// RVA: 0x124D278 Offset: 0x124D278 VA: 0x124D278
	public FacilitySection.Type GetFacilityScreenType(int screenID) { }

	// RVA: 0x124D0FC Offset: 0x124D0FC VA: 0x124D0FC
	public void UpdateCountBlob(GameObject messageBlob, int count) { }

	// RVA: 0x124D2BC Offset: 0x124D2BC VA: 0x124D2BC
	public GameObject LoadScreenFromResources(ref GameObject obj, string screenName, bool sideBarIndented = False) { }

	// RVA: 0x124D334 Offset: 0x124D334 VA: 0x124D334
	public GameObject LoadScreenFromResources(ref GameObject obj, string screenName, string path, bool sideBarIndented = False) { }

	// RVA: 0x124D66C Offset: 0x124D66C VA: 0x124D66C
	private static Hash128 GetHash128(string path) { }

	// RVA: 0x1248ED8 Offset: 0x1248ED8 VA: 0x1248ED8
	public void CreateScreen(int screenID) { }

	// RVA: 0x124D740 Offset: 0x124D740 VA: 0x124D740
	private void SetOrInitFacilitiesMap(int screenID) { }

	// RVA: 0x124D928 Offset: 0x124D928 VA: 0x124D928
	public void ResetManagerScreen() { }

	// RVA: 0x124DA4C Offset: 0x124DA4C VA: 0x124DA4C
	public void ResetClubPickerScreen() { }

	// RVA: 0x1245AE0 Offset: 0x1245AE0 VA: 0x1245AE0
	public void ResetFacilities3DPrefab() { }

	[IteratorStateMachineAttribute] // RVA: 0xE61880 Offset: 0xE61880 VA: 0xE61880
	// RVA: 0x124DCB8 Offset: 0x124DCB8 VA: 0x124DCB8
	private IEnumerator ChangeScreenSizeForDesktop(GameObject loadedObject) { }

	// RVA: 0x124DD28 Offset: 0x124DD28 VA: 0x124DD28
	public void CheckForAndCreateScreenIfNeeded(int screenID) { }

	// RVA: 0x124DDD8 Offset: 0x124DDD8 VA: 0x124DDD8
	private ResourceRequest LoadScreenIntoMemory(string objectName) { }

	// RVA: 0x124DE28 Offset: 0x124DE28 VA: 0x124DE28
	public void CreateOverlayElement(Constants.OverlayElement ID) { }

	// RVA: 0x1245FF4 Offset: 0x1245FF4 VA: 0x1245FF4
	public void CheckForOverlayElement(Constants.OverlayElement ID) { }

	// RVA: 0x124B984 Offset: 0x124B984 VA: 0x124B984
	public void ChangeScreen(int screenID) { }

	// RVA: 0x1244BE8 Offset: 0x1244BE8 VA: 0x1244BE8
	public void ChangeScreen(int screenID, object opts, bool forceRedraw = False) { }

	// RVA: 0x1250494 Offset: 0x1250494 VA: 0x1250494
	public void ResetGameCanvasAndCamera() { }

	[IteratorStateMachineAttribute] // RVA: 0xE618E4 Offset: 0xE618E4 VA: 0xE618E4
	// RVA: 0x1250750 Offset: 0x1250750 VA: 0x1250750
	public IEnumerator SlideScreen(GameObject screen) { }

	// RVA: 0x12507C0 Offset: 0x12507C0 VA: 0x12507C0
	public void ReadMessage(int messageId) { }

	// RVA: 0x12507C4 Offset: 0x12507C4 VA: 0x12507C4
	public void ShowPlayerPage(int playerID) { }

	// RVA: 0x12507FC Offset: 0x12507FC VA: 0x12507FC
	public void DrawClubScreen(short clubID) { }

	// RVA: 0x12508F8 Offset: 0x12508F8 VA: 0x12508F8
	public void ClubTakeoverCallBack(UnityWebRequest response) { }

	// RVA: 0x1250D70 Offset: 0x1250D70 VA: 0x1250D70
	public void ClearAllScreens() { }

	[AsyncStateMachineAttribute] // RVA: 0xE61948 Offset: 0xE61948 VA: 0xE61948
	// RVA: 0x12515D0 Offset: 0x12515D0 VA: 0x12515D0
	private Task<bool> FetchFireBaseCheckForChanges() { }

	// RVA: 0x12516D0 Offset: 0x12516D0 VA: 0x12516D0
	private void ScreenRedrawChecker() { }

	[AsyncStateMachineAttribute] // RVA: 0xE619AC Offset: 0xE619AC VA: 0xE619AC
	// RVA: 0x1251758 Offset: 0x1251758 VA: 0x1251758
	private void ReFetchFireBaseData() { }

	// RVA: 0x124E058 Offset: 0x124E058 VA: 0x124E058
	public void ScreenSpecifics(int screenID, object opts, bool forceRedraw = False) { }

	// RVA: 0x12463D4 Offset: 0x12463D4 VA: 0x12463D4
	public void OverlaySpecifics(int screenID, int clubID = 0) { }

	// RVA: 0x12517FC Offset: 0x12517FC VA: 0x12517FC
	public bool IsOppositionClubScreen(int screenID) { }

	// RVA: 0x1251840 Offset: 0x1251840 VA: 0x1251840
	public void hideScreens() { }

	// RVA: 0x12518D0 Offset: 0x12518D0 VA: 0x12518D0
	public Toast getToast() { }

	// RVA: 0x1251934 Offset: 0x1251934 VA: 0x1251934
	public Toast getSaveToast() { }

	// RVA: 0x125193C Offset: 0x125193C VA: 0x125193C
	public Toast getMusicToast() { }

	// RVA: 0x1251944 Offset: 0x1251944 VA: 0x1251944
	public Toast getChallengeToast() { }

	// RVA: 0x125194C Offset: 0x125194C VA: 0x125194C
	public static void resetDictionaries() { }

	// RVA: 0x12519D8 Offset: 0x12519D8 VA: 0x12519D8
	public static void ScrollToTop(RectTransform rectTransform, bool y = True, float pos = -100000) { }

	// RVA: 0x1251AAC Offset: 0x1251AAC VA: 0x1251AAC
	public void DrawManagerFlying(GameObject source) { }

	// RVA: 0x1251BB4 Offset: 0x1251BB4 VA: 0x1251BB4
	public void DrawCashFlying(GameObject source) { }

	// RVA: 0x1251CBC Offset: 0x1251CBC VA: 0x1251CBC
	public void DrawSuspensionBoostFlying(GameObject source, bool isShop) { }

	// RVA: 0x1251E14 Offset: 0x1251E14 VA: 0x1251E14
	public void DrawMoraleBoostFlying(GameObject source, bool isShop) { }

	// RVA: 0x1251F6C Offset: 0x1251F6C VA: 0x1251F6C
	public void DrawInjuryBoostFlying(GameObject source, bool isShop) { }

	// RVA: 0x12520C4 Offset: 0x12520C4 VA: 0x12520C4
	public void DrawFitnessBoostFlying(GameObject source, bool isShop) { }

	// RVA: 0x125221C Offset: 0x125221C VA: 0x125221C
	public void DrawCreditsFlying(GameObject source) { }

	// RVA: 0x1252324 Offset: 0x1252324 VA: 0x1252324
	public void DrawVIPFlying(GameObject source) { }

	// RVA: 0x125242C Offset: 0x125242C VA: 0x125242C
	public void DrawTokensFlying(GameObject source) { }

	// RVA: 0x1252534 Offset: 0x1252534 VA: 0x1252534
	public void ChangeCompMenuToMatchCountry(int countryID, int leagueID) { }

	// RVA: 0x1246E84 Offset: 0x1246E84 VA: 0x1246E84
	public void .ctor() { }

	// RVA: 0x12525C0 Offset: 0x12525C0 VA: 0x12525C0
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE61A10 Offset: 0xE61A10 VA: 0xE61A10
	// RVA: 0x1252644 Offset: 0x1252644 VA: 0x1252644
	private void <AddOverlayOnclicks>b__193_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE61A20 Offset: 0xE61A20 VA: 0xE61A20
	// RVA: 0x12526B8 Offset: 0x12526B8 VA: 0x12526B8
	private void <ShowNoConnectionOnFirstAppLaunch>b__229_0() { }
}

// Namespace: 
