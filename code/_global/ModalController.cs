// namespace: (global)
// kind: class
// source: dump.cs lines 510424-511153

public class ModalController : MonoBehaviour // TypeDefIndex: 9925
{
	// Fields
	private static ModalController modalController; // 0x0
	public GameObject modalPanel; // 0x18
	private GameObject activeModalPanel; // 0x20
	private List<GameObject> activeModals; // 0x28
	private bool loadingModal; // 0x30
	private int numModals; // 0x34
	public bool modalPanelActive; // 0x38
	public bool settingsPanelActive; // 0x39
	public PlayerProfileScreen playerProfileScreen; // 0x40
	public ClubProfileScreen clubProfileScreen; // 0x48
	public double bgRenderQueue; // 0x50
	public InboxScreen inboxScreen; // 0x58
	public bool waitingForAjaxRequest; // 0x60
	private Coroutine ajaxWaitOverride; // 0x68
	private DateTime lastAutoLaunchOverviewScreen; // 0x70
	private GameObject objectToDrag; // 0x78
	public bool ShouldExitAfterCloudSave; // 0x80
	private bool disableModalPanelClosing; // 0x81
	public FacebookRewardData facebookRewardData; // 0x88
	public GameObject playerPosModal; // 0x90
	private Dictionary<int, DateTime> prevJobOffers; // 0x98
	public int currentMaxInfoPanels; // 0xA0
	public int currentNewsArticle; // 0xA4
	private Dictionary<string, GameObject> modalGameObjects; // 0xA8
	private string infoRowText; // 0xB0
	private string infoRowTextUpdate; // 0xB8
	private string infoRowVideo; // 0xC0
	private string loadMoreButton; // 0xC8
	public const int MESSAGE_TAB_DISPLAY = 1;
	public const int NEWSFEED_TAB_DISPLAY = 2;
	private GameObject messageTab; // 0xD0
	private GameObject newsTab; // 0xD8
	private GameObject msgBlob; // 0xE0
	private GameObject newsFeedBlob; // 0xE8
	public int msgReadCount; // 0xF0
	private int _newsFeedCount; // 0xF4
	private DateTime epochStart; // 0xF8
	public int serverTimeDifference; // 0x100
	private GameObject enjoymentModal; // 0x108
	private int openFreePackID; // 0x110

	// Methods

	// RVA: 0x114D9F8 Offset: 0x114D9F8 VA: 0x114D9F8
	public static ModalController Instance() { }

	// RVA: 0x114DBB8 Offset: 0x114DBB8 VA: 0x114DBB8
	private void ShowModalPanel() { }

	// RVA: 0x114DE6C Offset: 0x114DE6C VA: 0x114DE6C
	private void ModalBackgroundOnclickHandler() { }

	// RVA: 0x114E0F4 Offset: 0x114E0F4 VA: 0x114E0F4
	public GameObject DisplayModal(GameObject modalPrefab, string title) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5B5D4 Offset: 0xE5B5D4 VA: 0xE5B5D4
	// RVA: 0x114E594 Offset: 0x114E594 VA: 0x114E594
	private IEnumerator OpenModalAnimation(GameObject modalOpening) { }

	// RVA: 0x114E610 Offset: 0x114E610 VA: 0x114E610
	public void ShowLimitedTimeOffer() { }

	// RVA: 0x114E688 Offset: 0x114E688 VA: 0x114E688
	public void ShowDailyLoginModal() { }

	// RVA: 0x114E710 Offset: 0x114E710 VA: 0x114E710
	public void ShowSM22PromoModal() { }

	// RVA: 0x114E798 Offset: 0x114E798 VA: 0x114E798
	public void ShowChallengeModal() { }

	// RVA: 0x114E820 Offset: 0x114E820 VA: 0x114E820
	public void ShowRequiredModalForOverviewScreenAutomatically() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5B638 Offset: 0xE5B638 VA: 0xE5B638
	// RVA: 0x114E920 Offset: 0x114E920 VA: 0x114E920
	private IEnumerator ShowRequiredOverviewScreenModalAutomatically() { }

	// RVA: 0x114E990 Offset: 0x114E990 VA: 0x114E990
	public bool IsModalDisplayed() { }

	// RVA: 0x114E9A0 Offset: 0x114E9A0 VA: 0x114E9A0
	public void CloseAllModals() { }

	// RVA: 0x114DFC8 Offset: 0x114DFC8 VA: 0x114DFC8
	public void CloseModal() { }

	// RVA: 0x114EADC Offset: 0x114EADC VA: 0x114EADC
	public void ShowVIPModal() { }

	// RVA: 0x114F468 Offset: 0x114F468 VA: 0x114F468
	public void ShowBetaIssuesModal() { }

	// RVA: 0x114F4B8 Offset: 0x114F4B8 VA: 0x114F4B8
	public void ShowSquadNumberModalForNextMatch() { }

	// RVA: 0x114F6A8 Offset: 0x114F6A8 VA: 0x114F6A8
	public void ShowSquadNumberModal(int playerFromInbox = 0, List<int> lineup) { }

	// RVA: 0x114F7AC Offset: 0x114F7AC VA: 0x114F7AC
	public void ShowPlayerRestModal(int playerId) { }

	// RVA: 0x114F964 Offset: 0x114F964 VA: 0x114F964
	private void SetPlayerRestModalInjured(int playerId, GameObject modal) { }

	// RVA: 0x1150040 Offset: 0x1150040 VA: 0x1150040
	private void SetPlayerRestModal(int playerId, GameObject modal) { }

	// RVA: 0x11506F0 Offset: 0x11506F0 VA: 0x11506F0
	public void ShowMusicTracksModal() { }

	// RVA: 0x1150D68 Offset: 0x1150D68 VA: 0x1150D68
	public void ShowLanguageModal() { }

	// RVA: 0x1152344 Offset: 0x1152344 VA: 0x1152344
	public void ChangeLanguage(string langCode) { }

	// RVA: 0x11525AC Offset: 0x11525AC VA: 0x11525AC
	public void TranslateLoading() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5B69C Offset: 0xE5B69C VA: 0xE5B69C
	// RVA: 0x115268C Offset: 0x115268C VA: 0x115268C
	private static IEnumerator ExecuteChangeLanguage() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5B700 Offset: 0xE5B700 VA: 0xE5B700
	// RVA: 0x11526EC Offset: 0x11526EC VA: 0x11526EC
	public static IEnumerator ReloadScene() { }

	// RVA: 0x115274C Offset: 0x115274C VA: 0x115274C
	public void ShowPurchaseConfrimModal(string title, string message, Action confirmOnclick, int cost, string btnText = "") { }

	// RVA: 0x1152B38 Offset: 0x1152B38 VA: 0x1152B38
	public void ShowConfirmModal(string title, string message, Action confirmOnclick, string btnText = "", bool hideCloseModalButtons = False) { }

	// RVA: 0x1152FD8 Offset: 0x1152FD8 VA: 0x1152FD8
	public void ShowAutomatedErrorModal(Action<string> confirmOnclick, Action cancelOnClick) { }

	// RVA: 0x1153430 Offset: 0x1153430 VA: 0x1153430
	public void ShowInGamePurchaseConfirmModal(string purchaseItemTitle, Action confirmOnClick, int objectPurchaseValue, string amountBeingGiven, int ObjectPurchaseType, Sprite imgToUse, int playerID = -1) { }

	// RVA: 0x1153C08 Offset: 0x1153C08 VA: 0x1153C08
	public void ShowConfirmModal(string title, string message, Action confirmOnclick, string confirmBtnText, Action CancelOnclick, string cancelBtnText) { }

	// RVA: 0x1153F84 Offset: 0x1153F84 VA: 0x1153F84
	public static void ShowConfirmModalToConfirmShopPurchase(string purchaseName, GameObject transform, int purchaseType) { }

	// RVA: 0x1154198 Offset: 0x1154198 VA: 0x1154198
	public static void ShowConfirmModalToConfirmShopPurchaseCash(double amountBeingGiven, Sprite imgToUse, int objectPurchaseValue, GameObject obj) { }

	// RVA: 0x11542E4 Offset: 0x11542E4 VA: 0x11542E4
	public static void ShowConfirmModalToConfirmShopPurchase(int clubPoints, int creditsToTake, GameObject obj) { }

	// RVA: 0x115443C Offset: 0x115443C VA: 0x115443C
	public static void ShowConfirmModalToConfirmPurchase(int objectValue, string purchaseItemTitle, string amountBeingGiven, int purchaseType, string productname, Sprite spriteImg, int playerID = -1) { }

	// RVA: 0x11545FC Offset: 0x11545FC VA: 0x11545FC
	public void ShowTextModal(string title, string message) { }

	// RVA: 0x1154714 Offset: 0x1154714 VA: 0x1154714
	public void ShowSaveLoadModal(bool isLoadGame, bool isNewGame = False) { }

	// RVA: 0x115484C Offset: 0x115484C VA: 0x115484C
	public void ShowSaveSlotSelectForRepairedSaves() { }

	// RVA: 0x1154968 Offset: 0x1154968 VA: 0x1154968
	public bool IsSaveLoadModalActive() { }

	// RVA: 0x1154A94 Offset: 0x1154A94 VA: 0x1154A94
	public bool IsPlayerProfileModalActive() { }

	// RVA: 0x1154BFC Offset: 0x1154BFC VA: 0x1154BFC
	public void ShowEnjoymentModal(bool pressedInSettings = False) { }

	// RVA: 0x1155130 Offset: 0x1155130 VA: 0x1155130
	public void ShowImproveModal() { }

	// RVA: 0x11554A8 Offset: 0x11554A8 VA: 0x11554A8
	public void DontAskAgain() { }

	// RVA: 0x11554C4 Offset: 0x11554C4 VA: 0x11554C4
	public void ShowRateAppPreScreen() { }

	// RVA: 0x115582C Offset: 0x115582C VA: 0x115582C
	public void ShowFeedbackModal() { }

	// RVA: 0x1155BC8 Offset: 0x1155BC8 VA: 0x1155BC8
	private bool CheckForValidFeedBack(string text) { }

	// RVA: 0x1155C84 Offset: 0x1155C84 VA: 0x1155C84
	public void ShowRateAppModal(bool pressedInSettings = False) { }

	// RVA: 0x1155D38 Offset: 0x1155D38 VA: 0x1155D38
	public string GetLeaguePickerString() { }

	// RVA: 0x1155D80 Offset: 0x1155D80 VA: 0x1155D80
	public void ShowLeaguePickerModal() { }

	// RVA: 0x1155E5C Offset: 0x1155E5C VA: 0x1155E5C
	public string GetCorrectSettingsModalString() { }

	// RVA: 0x1155EA4 Offset: 0x1155EA4 VA: 0x1155EA4
	public void ShowSettingsModal() { }

	// RVA: 0x115A510 Offset: 0x115A510 VA: 0x115A510
	public void ShowGenericLoginModal() { }

	// RVA: 0x115A608 Offset: 0x115A608 VA: 0x115A608
	private void ConfigureGenericLoginModal(GameObject modal) { }

	// RVA: 0x115AB40 Offset: 0x115AB40 VA: 0x115AB40
	public void ConfirmCloseApp() { }

	// RVA: 0x115ACCC Offset: 0x115ACCC VA: 0x115ACCC
	public void ConfirmBackToMainMenu() { }

	// RVA: 0x115ADE8 Offset: 0x115ADE8 VA: 0x115ADE8
	public void ExitGame() { }

	// RVA: 0x115B094 Offset: 0x115B094 VA: 0x115B094
	public void OpenMessageEditor() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5B764 Offset: 0xE5B764 VA: 0xE5B764
	// RVA: 0x115B034 Offset: 0x115B034 VA: 0x115B034
	public static IEnumerator ExecuteExitCode() { }

	// RVA: 0x115B104 Offset: 0x115B104 VA: 0x115B104
	public void ShowCreditsModal() { }

	// RVA: 0x115B174 Offset: 0x115B174 VA: 0x115B174
	public void ShowCurrencySelectModal() { }

	// RVA: 0x115B674 Offset: 0x115B674 VA: 0x115B674
	private void UpdateGameAfterCurrencyChange() { }

	// RVA: 0x115B7B4 Offset: 0x115B7B4 VA: 0x115B7B4
	private void ChangeTermsAcceptedFromSettings(bool accepted) { }

	// RVA: 0x115B8F0 Offset: 0x115B8F0 VA: 0x115B8F0
	public void ToggleMusic() { }

	// RVA: 0x115BBAC Offset: 0x115BBAC VA: 0x115BBAC
	private void ToggleSFX() { }

	// RVA: 0x115BE2C Offset: 0x115BE2C VA: 0x115BE2C
	public void ShowHelpModal(string defaultErrorMessage = "") { }

	// RVA: 0x115C2D8 Offset: 0x115C2D8 VA: 0x115C2D8
	public void ShowHelpText(GameObject modal, int select) { }

	// RVA: 0x115CE68 Offset: 0x115CE68 VA: 0x115CE68
	public void ShowCreateDataPackModal() { }

	// RVA: 0x115CF90 Offset: 0x115CF90 VA: 0x115CF90
	public GameObject GetModalPrefab(string resourceLocation) { }

	// RVA: 0x115D050 Offset: 0x115D050 VA: 0x115D050
	public void showNewsFeedModal() { }

	// RVA: 0x115D340 Offset: 0x115D340 VA: 0x115D340
	private void DestroyOldModals(Transform hitBoxPanel) { }

	// RVA: 0x115D470 Offset: 0x115D470 VA: 0x115D470
	private void HidePlayerCardForNumpad(bool numPadShown, GameObject playerCard) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5B7C8 Offset: 0xE5B7C8 VA: 0xE5B7C8
	// RVA: 0x115D494 Offset: 0x115D494 VA: 0x115D494
	private IEnumerator getImage(Image setImage, Image loaderImage, string getUrl = "http://visualise.com/wp-content/uploads/2015/07/news-thumbnail-youtube-1020x620-c-default.jpg") { }

	[IteratorStateMachineAttribute] // RVA: 0xE5B82C Offset: 0xE5B82C VA: 0xE5B82C
	// RVA: 0x115D518 Offset: 0x115D518 VA: 0x115D518
	private IEnumerator SetMessageHeight(SpriteRenderer image, RectTransform rect) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5B890 Offset: 0xE5B890 VA: 0xE5B890
	// RVA: 0x115D594 Offset: 0x115D594 VA: 0x115D594
	private IEnumerator SetTextHeight(RectTransform textRect, RectTransform rowBodyText) { }

	// RVA: 0x115D610 Offset: 0x115D610 VA: 0x115D610
	public void OpenYoutubePage() { }

	// RVA: 0x115D65C Offset: 0x115D65C VA: 0x115D65C
	public void OpenPage(string VideoUrl) { }

	// RVA: 0x115D668 Offset: 0x115D668 VA: 0x115D668
	public void showMessageAndNewsPanel(int panelType) { }

	// RVA: 0x115DBEC Offset: 0x115DBEC VA: 0x115DBEC
	private void GetFixtureListData() { }

	// RVA: 0x115DC94 Offset: 0x115DC94 VA: 0x115DC94
	private void GetFixtureListDataCallback(UnityWebRequest response) { }

	// RVA: 0x115DD60 Offset: 0x115DD60 VA: 0x115DD60
	public void ShowUserManagerProfileModal() { }

	// RVA: 0x115DE3C Offset: 0x115DE3C VA: 0x115DE3C
	public void ShowTrophyInfoModal() { }

	// RVA: 0x115DEE8 Offset: 0x115DEE8 VA: 0x115DEE8
	public void ShowSettingsNameChangeModal() { }

	// RVA: 0x115DFB0 Offset: 0x115DFB0 VA: 0x115DFB0
	public void ShowUsernameChangeModal(bool startGame) { }

	// RVA: 0x115E1F8 Offset: 0x115E1F8 VA: 0x115E1F8
	public void ShowTermsModal() { }

	// RVA: 0x115EB64 Offset: 0x115EB64 VA: 0x115EB64
	private void AttemptToSendAcceptedDetails(bool TargetedAdsAccepted) { }

	// RVA: 0x115ECAC Offset: 0x115ECAC VA: 0x115ECAC
	private void SubmitTargetedAdsAccepted(bool accepted) { }

	// RVA: 0x115EDA4 Offset: 0x115EDA4 VA: 0x115EDA4
	public void ShowSubmitBetaBugModal(string defaultErrorMessage = "", bool isGameHealthCheckError = False) { }

	// RVA: 0x115EEFC Offset: 0x115EEFC VA: 0x115EEFC
	public void showSubmitBugModal() { }

	// RVA: 0x115F280 Offset: 0x115F280 VA: 0x115F280
	public void ShowHuaweiLoginModal() { }

	// RVA: 0x115F4B0 Offset: 0x115F4B0 VA: 0x115F4B0
	public void ShowBoostConfirmModal(int playerID, string type, bool shouldSkip = False, bool shouldSkipParticles = False) { }

	// RVA: 0x1161D38 Offset: 0x1161D38 VA: 0x1161D38
	public void RefreshBoostAmountModal(GameObject modal, string type, int playerID, int boostAmount) { }

	// RVA: 0x1162980 Offset: 0x1162980 VA: 0x1162980
	public void ShowInsufficientFundsModal() { }

	// RVA: 0x1162DDC Offset: 0x1162DDC VA: 0x1162DDC
	public void ShowSquadModal(short clubID, int selectedPlayer) { }

	// RVA: 0x116444C Offset: 0x116444C VA: 0x116444C
	public void ShowFinanceTestModal() { }

	// RVA: 0x1165008 Offset: 0x1165008 VA: 0x1165008
	private void DrawTeamTestFinances(GameObject modal, int leagueid, bool isFinances) { }

	// RVA: 0x1166DF0 Offset: 0x1166DF0 VA: 0x1166DF0
	private void drawLeagueRatings(GameObject modal, int leagueid) { }

	// RVA: 0x116623C Offset: 0x116623C VA: 0x116623C
	private void drawClubTestFinances(GameObject modal, GameObject container, GameObject rows, short id) { }

	// RVA: 0x116720C Offset: 0x116720C VA: 0x116720C
	private void DrawPlayerStats(GameObject modal, short clubid) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5B8F4 Offset: 0xE5B8F4 VA: 0xE5B8F4
	// RVA: 0x1167CA0 Offset: 0x1167CA0 VA: 0x1167CA0
	private IEnumerator ForceAjaxFinished() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5B958 Offset: 0xE5B958 VA: 0xE5B958
	// RVA: 0x1167D10 Offset: 0x1167D10 VA: 0x1167D10
	private IEnumerator ForceAjaxFinished31() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5B9BC Offset: 0xE5B9BC VA: 0xE5B9BC
	// RVA: 0x1167D80 Offset: 0x1167D80 VA: 0x1167D80
	public IEnumerator DelayedShowPreorderModal() { }

	// RVA: 0x1167DF0 Offset: 0x1167DF0 VA: 0x1167DF0
	public void ShowPreorderBonusModal() { }

	// RVA: 0x11683C8 Offset: 0x11683C8 VA: 0x11683C8
	public void ShowRewardedVideoPackModal(RewardVideoType rewardType) { }

	// RVA: 0x1168568 Offset: 0x1168568 VA: 0x1168568
	public void OpenRewardedVideoPack(GameObject modal, RewardVideoType rewardType) { }

	// RVA: 0x116936C Offset: 0x116936C VA: 0x116936C
	public void ShowFreeBonusModal(int packID = 1) { }

	// RVA: 0x1169610 Offset: 0x1169610 VA: 0x1169610
	public void OpenFreePack(int packID) { }

	// RVA: 0x1169728 Offset: 0x1169728 VA: 0x1169728
	public void openPackCallback(UnityWebRequest response) { }

	// RVA: 0x116A8B0 Offset: 0x116A8B0 VA: 0x116A8B0
	private void TrackFreePack(string item) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5BA20 Offset: 0xE5BA20 VA: 0xE5BA20
	// RVA: 0x116A834 Offset: 0x116A834 VA: 0x116A834
	private IEnumerator OpenBall(JObject rewardContentsObj) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5BA84 Offset: 0xE5BA84 VA: 0xE5BA84
	// RVA: 0x11692E4 Offset: 0x11692E4 VA: 0x11692E4
	private IEnumerator OpenBallRewardedVideo(GameObject modal, RewardVideoType rewardType) { }

	// RVA: 0x116A974 Offset: 0x116A974 VA: 0x116A974
	public void UpdateFitnessModalCard(int playerID) { }

	// RVA: 0x116ABDC Offset: 0x116ABDC VA: 0x116ABDC
	public void UpdateMoraleModalCard(int playerID) { }

	// RVA: 0x116AE14 Offset: 0x116AE14 VA: 0x116AE14
	public void UpdateInjuryModalCard(int playerID) { }

	// RVA: 0x116B428 Offset: 0x116B428 VA: 0x116B428
	public void UpdateSuspensionModalCard(int playerID) { }

	// RVA: 0x116B724 Offset: 0x116B724 VA: 0x116B724
	public void ShowOppositionClubModal(int clubID) { }

	// RVA: 0x116B8B4 Offset: 0x116B8B4 VA: 0x116B8B4
	public void ShowPlayerProfileMatchModal(int playerID, PlayerProfileScreen.PlayerTabs selectedTab = 4) { }

	// RVA: 0x116BBB0 Offset: 0x116BBB0 VA: 0x116BBB0
	public void ShowPlayerProfileModal(int playerID, PlayerProfileScreen.PlayerTabs selectedTab = 0) { }

	// RVA: 0x116BE9C Offset: 0x116BE9C VA: 0x116BE9C
	public void ShowScheduledMaintenence(long time) { }

	// RVA: 0x116C41C Offset: 0x116C41C VA: 0x116C41C
	private void RemoveGameCanvasModals(string modalName) { }

	// RVA: 0x116C420 Offset: 0x116C420 VA: 0x116C420
	public void ShowTutorialModal(List<TutorialStep> data, string title, bool overAnotherModal = False) { }

	// RVA: 0x116C554 Offset: 0x116C554 VA: 0x116C554
	public void SelectContinent(int continentID1, int continentId2) { }

	// RVA: 0x116D060 Offset: 0x116D060 VA: 0x116D060
	public void SelectContinent(int continentID) { }

	// RVA: 0x116DB64 Offset: 0x116DB64 VA: 0x116DB64
	public void SelectCountry(int countryID, GameObject currentInstance) { }

	// RVA: 0x116E7A0 Offset: 0x116E7A0 VA: 0x116E7A0
	public void selectLeague(int leagueID) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5BAE8 Offset: 0xE5BAE8 VA: 0xE5BAE8
	// RVA: 0x116F32C Offset: 0x116F32C VA: 0x116F32C
	private IEnumerator ShowDifferentLeague(int leagueID) { }

	// RVA: 0x116F3AC Offset: 0x116F3AC VA: 0x116F3AC
	private HashSet<string> GetClubImageInfo(int leagueID) { }

	// RVA: 0x116F5D0 Offset: 0x116F5D0 VA: 0x116F5D0
	public void ShowPlayerPosModal() { }

	// RVA: 0x116FE08 Offset: 0x116FE08 VA: 0x116FE08
	public void ShowSearchCriteriaModal() { }

	// RVA: 0x116FE68 Offset: 0x116FE68 VA: 0x116FE68
	private void SetAnyButton(Transform anyBtn) { }

	// RVA: 0x116F5F0 Offset: 0x116F5F0 VA: 0x116F5F0
	public void ShowPlayerPosModal(bool hideGK) { }

	// RVA: 0x116FF78 Offset: 0x116FF78 VA: 0x116FF78
	public void ShowPlayerRolesModal() { }

	// RVA: 0x1170300 Offset: 0x1170300 VA: 0x1170300
	public void ShowPlayerNatModal() { }

	// RVA: 0x1170EB4 Offset: 0x1170EB4 VA: 0x1170EB4
	public void ShowCountryModal() { }

	// RVA: 0x115B5B8 Offset: 0x115B5B8 VA: 0x115B5B8
	public GameObject ShowCustomDropdownGridModal(string title) { }

	// RVA: 0x1171800 Offset: 0x1171800 VA: 0x1171800
	public void DisplaySearchCriteriaModal() { }

	// RVA: 0x1171804 Offset: 0x1171804 VA: 0x1171804
	public GameObject ShowCustomDropdownVerticalModal(string title) { }

	// RVA: 0x11718C0 Offset: 0x11718C0 VA: 0x11718C0
	public GameObject ShowDrillSelectionModal(string title) { }

	// RVA: 0x117197C Offset: 0x117197C VA: 0x117197C
	public GameObject ShowSelectScoutPositionModal() { }

	// RVA: 0x1171A70 Offset: 0x1171A70 VA: 0x1171A70
	public GameObject ShowCountryScoutReportModal() { }

	// RVA: 0x1171B64 Offset: 0x1171B64 VA: 0x1171B64
	public GameObject ShowTrainingReportModal() { }

	// RVA: 0x1171C58 Offset: 0x1171C58 VA: 0x1171C58
	public void ShowLeaguesModal(Dictionary<int, LeagueData> leagues) { }

	// RVA: 0x1172280 Offset: 0x1172280 VA: 0x1172280
	public void ShowClubsModal(Dictionary<int, Club> clubs) { }

	// RVA: 0x1172784 Offset: 0x1172784 VA: 0x1172784
	private void calculateStarRating(GameObject container, short ClubID) { }

	// RVA: 0x1172B80 Offset: 0x1172B80 VA: 0x1172B80
	public void drawJobOfferSquad(GameObject panel, short clubID) { }

	// RVA: 0x1172FAC Offset: 0x1172FAC VA: 0x1172FAC
	public void ShowSackedModal() { }

	// RVA: 0x117403C Offset: 0x117403C VA: 0x117403C
	public void showJobOffersModal() { }

	// RVA: 0x117356C Offset: 0x117356C VA: 0x117356C
	public void FillSackedJobOfferInfo(GameObject modal, List<short> clubs) { }

	// RVA: 0x1174408 Offset: 0x1174408 VA: 0x1174408
	public void fillJobOfferInfo(GameObject modal, List<short> clubs) { }

	// RVA: 0x1174ED8 Offset: 0x1174ED8 VA: 0x1174ED8
	public void rejectJobOffer(short ClubID) { }

	// RVA: 0x1174F00 Offset: 0x1174F00 VA: 0x1174F00
	public void ShowPlayerRatingModal(int minVal, int maxVal) { }

	// RVA: 0x11753E4 Offset: 0x11753E4 VA: 0x11753E4
	public GameObject ShowScoutSliderModal() { }

	// RVA: 0x11754DC Offset: 0x11754DC VA: 0x11754DC
	public GameObject ShowScoutValueSliderModal() { }

	// RVA: 0x11755D0 Offset: 0x11755D0 VA: 0x11755D0
	public void ShowPlayerAgeModal(int minVal, int maxVal) { }

	// RVA: 0x1175E94 Offset: 0x1175E94 VA: 0x1175E94
	public void ShowContractLengthSearchModal(int value) { }

	// RVA: 0x11763C0 Offset: 0x11763C0 VA: 0x11763C0
	public Constants.SearchEnquiry GetSearchEnquiryEnumValue(int value) { }

	// RVA: 0x11763D0 Offset: 0x11763D0 VA: 0x11763D0
	public void ShowPlayerValueModal(int minVal, int maxVal) { }

	// RVA: 0x1176CD4 Offset: 0x1176CD4 VA: 0x1176CD4
	public void ShowTransferStatusModal() { }

	// RVA: 0x1177468 Offset: 0x1177468 VA: 0x1177468
	public void ShowMatchReportModal(MatchReportScreenStackOpts matchReportOpts) { }

	// RVA: 0x11775C4 Offset: 0x11775C4 VA: 0x11775C4
	public void ShowToolTipModal(ToolTipOpts tutorialOpts) { }

	// RVA: 0x117762C Offset: 0x117762C VA: 0x117762C
	public void ShowClubPicker(int continentID, Action<short> clubSelectedClick) { }

	// RVA: 0x1177748 Offset: 0x1177748 VA: 0x1177748
	public GameObject ShowScoutCountryPicker() { }

	// RVA: 0x117783C Offset: 0x117783C VA: 0x117783C
	public void ShowClubPickerToSelectOpponent(int continentID, List<short> omittedClubs, Action<short> clubSelectedClick) { }

	// RVA: 0x117796C Offset: 0x117796C VA: 0x117796C
	public void ShowTeamOfMonth(int month, int leagueId, string SeasonID = "") { }

	// RVA: 0x1177A94 Offset: 0x1177A94 VA: 0x1177A94
	public void ShowTeamOfYear(int leagueId) { }

	// RVA: 0x1177BA0 Offset: 0x1177BA0 VA: 0x1177BA0
	public void ShowContinentalTeamOfYear(int competitionId) { }

	// RVA: 0x1177CAC Offset: 0x1177CAC VA: 0x1177CAC
	public GameObject ShowAssignScoutModal(Scout scout, int slot) { }

	// RVA: 0x1177E6C Offset: 0x1177E6C VA: 0x1177E6C
	public void ShowLevelUpModal(int managerLevel) { }

	// RVA: 0x117854C Offset: 0x117854C VA: 0x117854C
	public void ShowFacilityUpgradeModal(GameObject unlockable) { }

	// RVA: 0x1178550 Offset: 0x1178550 VA: 0x1178550
	public void RefreshFacilityUpgradeModal(int id, GameObject modal) { }

	// RVA: 0x1178554 Offset: 0x1178554 VA: 0x1178554
	public void ShowDataPackModal(bool showCloseBtn = True, bool isNewGameFlow = False) { }

	// RVA: 0x1178780 Offset: 0x1178780 VA: 0x1178780
	public void ShowDataPackOutOfDateModal() { }

	// RVA: 0x1161C20 Offset: 0x1161C20 VA: 0x1161C20
	public void ShowDisabledForBetaModal() { }

	// RVA: 0x1178938 Offset: 0x1178938 VA: 0x1178938
	public void showXPToast(string reason, int points) { }

	// RVA: 0x1179044 Offset: 0x1179044 VA: 0x1179044
	public void showCrossPromotionModal() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5BB4C Offset: 0xE5BB4C VA: 0xE5BB4C
	// RVA: 0x117928C Offset: 0x117928C VA: 0x117928C
	public IEnumerator closeModalAfterTime(GameObject modal, float delay) { }

	// RVA: 0x117930C Offset: 0x117930C VA: 0x117930C
	public void ShowAwardNominationsModal(AwardType type, List<int> nominations, int winnerID) { }

	// RVA: 0x11798E0 Offset: 0x11798E0 VA: 0x11798E0
	public void ShowTop50Modal(AwardType type) { }

	// RVA: 0x117A730 Offset: 0x117A730 VA: 0x117A730
	private void RevealAwardWinner(GameObject modal) { }

	// RVA: 0x117A874 Offset: 0x117A874 VA: 0x117A874
	public void ShowNextMatchPreviewModal(short oppID, Fixture fix) { }

	// RVA: 0x117A954 Offset: 0x117A954 VA: 0x117A954
	public void ShowPreMatchPlayerBoostModal(MatchdayBoost matchdayBoost) { }

	// RVA: 0x117AA74 Offset: 0x117AA74 VA: 0x117AA74
	public void claimCustomerGift(int customerID) { }

	// RVA: 0x117ACC0 Offset: 0x117ACC0 VA: 0x117ACC0
	public static void sendCustomerGift(int customerID) { }

	// RVA: 0x117AEA4 Offset: 0x117AEA4 VA: 0x117AEA4
	public static void sendCustomerGiftCallback(UnityWebRequest response) { }

	// RVA: 0x117B03C Offset: 0x117B03C VA: 0x117B03C
	public void ShowPlayerStatModal(StatsViews statType, string statName, Dictionary<int, StatContainer> playerStats) { }

	// RVA: 0x117B104 Offset: 0x117B104 VA: 0x117B104
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BBB0 Offset: 0xE5BBB0 VA: 0xE5BBB0
	// RVA: 0x117B260 Offset: 0x117B260 VA: 0x117B260
	private void <ShowModalPanel>b__39_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BBC0 Offset: 0xE5BBC0 VA: 0xE5BBC0
	// RVA: 0x117B264 Offset: 0x117B264 VA: 0x117B264
	private void <DisplayModal>b__41_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BBD0 Offset: 0xE5BBD0 VA: 0xE5BBD0
	// RVA: 0x117B268 Offset: 0x117B268 VA: 0x117B268
	private void <ShowEnjoymentModal>b__80_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BBE0 Offset: 0xE5BBE0 VA: 0xE5BBE0
	// RVA: 0x117B2D0 Offset: 0x117B2D0 VA: 0x117B2D0
	private void <ShowEnjoymentModal>b__80_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BBF0 Offset: 0xE5BBF0 VA: 0xE5BBF0
	// RVA: 0x117B2F4 Offset: 0x117B2F4 VA: 0x117B2F4
	private void <ShowEnjoymentModal>b__80_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BC00 Offset: 0xE5BC00 VA: 0xE5BC00
	// RVA: 0x117B2F8 Offset: 0x117B2F8 VA: 0x117B2F8
	private void <ShowImproveModal>b__81_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BC10 Offset: 0xE5BC10 VA: 0xE5BC10
	// RVA: 0x117B31C Offset: 0x117B31C VA: 0x117B31C
	private void <ShowImproveModal>b__81_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BC20 Offset: 0xE5BC20 VA: 0xE5BC20
	// RVA: 0x117B320 Offset: 0x117B320 VA: 0x117B320
	private void <ShowRateAppPreScreen>b__83_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BC30 Offset: 0xE5BC30 VA: 0xE5BC30
	// RVA: 0x117B324 Offset: 0x117B324 VA: 0x117B324
	private void <ConfigureGenericLoginModal>b__92_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BC40 Offset: 0xE5BC40 VA: 0xE5BC40
	// RVA: 0x117B328 Offset: 0x117B328 VA: 0x117B328
	private void <ConfigureGenericLoginModal>b__92_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BC50 Offset: 0xE5BC50 VA: 0xE5BC50
	// RVA: 0x117B3B4 Offset: 0x117B3B4 VA: 0x117B3B4
	private void <ConfigureGenericLoginModal>b__92_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BC60 Offset: 0xE5BC60 VA: 0xE5BC60
	// RVA: 0x117B440 Offset: 0x117B440 VA: 0x117B440
	private void <ConfirmBackToMainMenu>b__94_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BC70 Offset: 0xE5BC70 VA: 0xE5BC70
	// RVA: 0x117B444 Offset: 0x117B444 VA: 0x117B444
	private void <ShowTermsModal>b__123_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BC80 Offset: 0xE5BC80 VA: 0xE5BC80
	// RVA: 0x117B44C Offset: 0x117B44C VA: 0x117B44C
	private void <ShowTermsModal>b__123_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BC90 Offset: 0xE5BC90 VA: 0xE5BC90
	// RVA: 0x117B454 Offset: 0x117B454 VA: 0x117B454
	private void <ShowPlayerNatModal>b__172_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BCA0 Offset: 0xE5BCA0 VA: 0xE5BCA0
	// RVA: 0x117B4D8 Offset: 0x117B4D8 VA: 0x117B4D8
	private void <ShowCountryModal>b__173_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BCB0 Offset: 0xE5BCB0 VA: 0xE5BCB0
	// RVA: 0x117B57C Offset: 0x117B57C VA: 0x117B57C
	private void <ShowClubsModal>b__182_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BCC0 Offset: 0xE5BCC0 VA: 0xE5BCC0
	// RVA: 0x117B640 Offset: 0x117B640 VA: 0x117B640
	private void <ShowSackedModal>b__185_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BCD0 Offset: 0xE5BCD0 VA: 0xE5BCD0
	// RVA: 0x117B644 Offset: 0x117B644 VA: 0x117B644
	private void <ShowTransferStatusModal>b__197_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BCE0 Offset: 0xE5BCE0 VA: 0xE5BCE0
	// RVA: 0x117B6C8 Offset: 0x117B6C8 VA: 0x117B6C8
	private void <ShowTransferStatusModal>b__197_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BCF0 Offset: 0xE5BCF0 VA: 0xE5BCF0
	// RVA: 0x117B74C Offset: 0x117B74C VA: 0x117B74C
	private void <ShowTransferStatusModal>b__197_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BD00 Offset: 0xE5BD00 VA: 0xE5BD00
	// RVA: 0x117B7D0 Offset: 0x117B7D0 VA: 0x117B7D0
	private void <ShowTransferStatusModal>b__197_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BD10 Offset: 0xE5BD10 VA: 0xE5BD10
	// RVA: 0x117B854 Offset: 0x117B854 VA: 0x117B854
	private void <ShowTransferStatusModal>b__197_4() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BD20 Offset: 0xE5BD20 VA: 0xE5BD20
	// RVA: 0x117B8D8 Offset: 0x117B8D8 VA: 0x117B8D8
	private void <ShowLevelUpModal>b__207_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BD30 Offset: 0xE5BD30 VA: 0xE5BD30
	// RVA: 0x117B8DC Offset: 0x117B8DC VA: 0x117B8DC
	private void <ShowLevelUpModal>b__207_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BD40 Offset: 0xE5BD40 VA: 0xE5BD40
	// RVA: 0x117B8E0 Offset: 0x117B8E0 VA: 0x117B8E0
	private void <ShowDataPackOutOfDateModal>b__211_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BD50 Offset: 0xE5BD50 VA: 0xE5BD50
	// RVA: 0x117B918 Offset: 0x117B918 VA: 0x117B918
	private void <showXPToast>b__213_0() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A668 Offset: 0xE3A668 VA: 0xE3A668
