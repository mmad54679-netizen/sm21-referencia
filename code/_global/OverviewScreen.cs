// namespace: (global)
// kind: class
// source: dump.cs lines 531586-531766

public class OverviewScreen : MonoBehaviour // TypeDefIndex: 10444
{
	// Fields
	private Transform topPanel; // 0x18
	private Transform bottomPanel; // 0x20
	public Text spotlightBuyNow; // 0x28
	public GameObject offerWall; // 0x30
	public GameObject SpecialOffer; // 0x38
	public Button spButton; // 0x40
	public Text spCredits; // 0x48
	public Text spCash; // 0x50
	public Text spManagerXP; // 0x58
	public Text spBoost; // 0x60
	public Text spTimmer; // 0x68
	public Sprite goldStarImg; // 0x70
	public Sprite halfGoldStarImg; // 0x78
	public Sprite noStarImg; // 0x80
	private FixtureKitHelper fixtureKitHelper; // 0x88
	private ShopScreen shopScreen; // 0x90
	private float timeSinceLastTimerUpdate; // 0x98
	private int PackID; // 0x9C
	public bool shopPackWasOpen; // 0xA0
	public GameObject FreePackVideo; // 0xA8
	public GameObject FreePackOpen; // 0xB0
	public GameObject FreePackClock; // 0xB8
	public GameObject FreePackOffline; // 0xC0
	private Button facebookBtn; // 0xC8
	private Button youtubeBtn; // 0xD0
	private Button instagramBtn; // 0xD8
	private Button twitterBtn; // 0xE0
	private short clubID; // 0xE8
	public bool spotlightWasRefreshed; // 0xEA
	public int cachedSpotlightSeed; // 0xEC
	private Text spotlightTimerText; // 0xF0
	private Text freePackTimerText; // 0xF8
	private OverviewScreen.FacilitiesView currentFacilityView; // 0x100

	// Methods

	// RVA: 0x12A0C30 Offset: 0x12A0C30 VA: 0x12A0C30
	public void Awake() { }

	// RVA: 0x12A0E00 Offset: 0x12A0E00 VA: 0x12A0E00
	private void Start() { }

	// RVA: 0x12A0E04 Offset: 0x12A0E04 VA: 0x12A0E04
	private void SetUpSpecialOffer() { }

	// RVA: 0x12A1464 Offset: 0x12A1464 VA: 0x12A1464
	private void Update() { }

	// RVA: 0x12A17E0 Offset: 0x12A17E0 VA: 0x12A17E0
	private void OnEnable() { }

	// RVA: 0x12A0D58 Offset: 0x12A0D58 VA: 0x12A0D58
	public void UpdateNewsFeedBlob() { }

	// RVA: 0x12A18BC Offset: 0x12A18BC VA: 0x12A18BC
	public void InitOverviewScreen() { }

	// RVA: 0x12A220C Offset: 0x12A220C VA: 0x12A220C
	public void TranslateOverviewScreen() { }

	// RVA: 0x12A24B4 Offset: 0x12A24B4 VA: 0x12A24B4
	private void DrawRewardSection() { }

	// RVA: 0x12A37C4 Offset: 0x12A37C4 VA: 0x12A37C4
	private void SetClubID(short clubID) { }

	// RVA: 0x12A385C Offset: 0x12A385C VA: 0x12A385C
	public void DrawOverviewScreen(short clubID = 0) { }

	// RVA: 0x12A5A44 Offset: 0x12A5A44 VA: 0x12A5A44
	private void ShowAutomaticModalIfRequired() { }

	// RVA: 0x12A568C Offset: 0x12A568C VA: 0x12A568C
	private void DrawSpotlight() { }

	// RVA: 0x12A38CC Offset: 0x12A38CC VA: 0x12A38CC
	public void UpdateTasklist() { }

	// RVA: 0x12A3A18 Offset: 0x12A3A18 VA: 0x12A3A18
	public void DrawTopElements() { }

	// RVA: 0x12A5A68 Offset: 0x12A5A68 VA: 0x12A5A68
	private void DrawNextFixtureOrEndSeasonPanel() { }

	// RVA: 0x12A65D0 Offset: 0x12A65D0 VA: 0x12A65D0
	private void DrawNextFixture(NextFixtureInfo nextFixture, Transform nextFixturePanel) { }

	// RVA: 0x12A6D8C Offset: 0x12A6D8C VA: 0x12A6D8C
	private void DrawEndSeasonPanel(Transform endSeasonPanel) { }

	// RVA: 0x12A749C Offset: 0x12A749C VA: 0x12A749C
	private void PopulateEndSeasonAward(Transform awardBox, AwardType awardType, string seasonId) { }

	// RVA: 0x12A5BAC Offset: 0x12A5BAC VA: 0x12A5BAC
	public void DrawUpcomingFixturesCalendar() { }

	// RVA: 0x12A3A3C Offset: 0x12A3A3C VA: 0x12A3A3C
	public void DrawFacilities() { }

	// RVA: 0x12A77E8 Offset: 0x12A77E8 VA: 0x12A77E8
	public void DrawFreeCash(GameObject overviewScreen) { }

	// RVA: 0x12A796C Offset: 0x12A796C VA: 0x12A796C
	private void InitialiseFacilitiesOnclicks() { }

	// RVA: 0x12A7B60 Offset: 0x12A7B60 VA: 0x12A7B60
	private void switchFacilitiesScreen(bool cycleRight) { }

	// RVA: 0x12A8644 Offset: 0x12A8644 VA: 0x12A8644
	public void RewardAdPackBtnHandler(RewardVideoType rewardVideoType) { }

	// RVA: 0x12A16AC Offset: 0x12A16AC VA: 0x12A16AC
	public void UpdateFreePackCountDown() { }

	// RVA: 0x12A87B4 Offset: 0x12A87B4 VA: 0x12A87B4
	public void ChangeFreePackState(Game.PackState packState) { }

	// RVA: 0x12A8B80 Offset: 0x12A8B80 VA: 0x12A8B80
	private void UpdateFreePackClock() { }

	// RVA: 0x12A14C8 Offset: 0x12A14C8 VA: 0x12A14C8
	public void UpdateSpotlightCountdown() { }

	// RVA: 0x12A8454 Offset: 0x12A8454 VA: 0x12A8454
	public void DrawTrainingView() { }

	// RVA: 0x12A7D0C Offset: 0x12A7D0C VA: 0x12A7D0C
	public void DrawStadiumView() { }

	// RVA: 0x12A7EFC Offset: 0x12A7EFC VA: 0x12A7EFC
	public void DrawYouthView() { }

	// RVA: 0x12A81A8 Offset: 0x12A81A8 VA: 0x12A81A8
	public void DrawScoutView() { }

	// RVA: 0x12A5A1C Offset: 0x12A5A1C VA: 0x12A5A1C
	public void UpdateFacilityInfo() { }

	// RVA: 0x12A9404 Offset: 0x12A9404 VA: 0x12A9404
	public void UpdateFacilityLevels() { }

	// RVA: 0x12A90E4 Offset: 0x12A90E4 VA: 0x12A90E4
	public void UpdateFacilitiesBlobs() { }

	// RVA: 0x12A8CF8 Offset: 0x12A8CF8 VA: 0x12A8CF8
	private void PopulateIndividualFacility(GameObject container, int facilityID, int screenID) { }

	// RVA: 0x12A4984 Offset: 0x12A4984 VA: 0x12A4984
	private void DrawLeagueTable() { }

	// RVA: 0x12A9984 Offset: 0x12A9984 VA: 0x12A9984
	private GameObject drawLeagueRow(GameObject HelperRow, ChosenLeague league, short ClubID, int index, int pos) { }

	// RVA: 0x12A9DB8 Offset: 0x12A9DB8 VA: 0x12A9DB8
	private void DrawPlayerStats() { }

	// RVA: 0x12AA328 Offset: 0x12AA328 VA: 0x12AA328
	private void drawPlayerStatsRows(GameObject row, List<int> data) { }

	// RVA: 0x12AA568 Offset: 0x12AA568 VA: 0x12AA568
	private void DrawCompetitions() { }

	// RVA: 0x12AA7BC Offset: 0x12AA7BC VA: 0x12AA7BC
	private void DrawBoardConfidence() { }

	// RVA: 0x12AA9EC Offset: 0x12AA9EC VA: 0x12AA9EC
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F574 Offset: 0xE5F574 VA: 0xE5F574
	// RVA: 0x12AAA04 Offset: 0x12AAA04 VA: 0x12AAA04
	private void <InitialiseFacilitiesOnclicks>b__56_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F584 Offset: 0xE5F584 VA: 0xE5F584
	// RVA: 0x12AAA0C Offset: 0x12AAA0C VA: 0x12AAA0C
	private void <InitialiseFacilitiesOnclicks>b__56_1() { }
}

// Namespace: 
