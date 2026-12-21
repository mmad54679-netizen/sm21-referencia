// namespace: (global)
// kind: class
// source: dump.cs lines 479768-481995

public class Game : MonoBehaviour // TypeDefIndex: 9373
{
	// Fields
	private const int MaxHoursToProgress = 72;
	public static readonly DateTime GameStartDate; // 0x0
	public static Game instance; // 0x8
	[HideInInspector] // RVA: 0xE405A0 Offset: 0xE405A0 VA: 0xE405A0
	public DateTime WageExceedingIncomeDetectionDate; // 0x18
	public Game.GameAccess gameAccess; // 0x20
	public short blockGameAccessPromoAd; // 0x24
	public int androidAuthRetries; // 0x28
	public bool DEBUG_TOOLS_PROCESSING; // 0x2C
	public bool DEBUG_TOOLS_PROCESSING_MATCH_ENGINE; // 0x2D
	public DateTime DEBUG_TOOLS_PROCESSING_DATE; // 0x30
	public string processEndOfSeasonErrorLogMessage; // 0x38
	public bool showErrorReportBugModal; // 0x40
	public bool hasShownErrorReportBugModal; // 0x41
	public string lastErrorMessage; // 0x48
	public static Game.DebugForceResults debugForceResults; // 0x10
	public static bool debugFast2DPitchEngine; // 0x14
	public static bool debugAutoPickTeam; // 0x15
	public bool debugUnlimitedTraining; // 0x50
	public List<string> betaKnownIssues; // 0x58
	public List<string> betaFixedIssues; // 0x60
	public static bool ChallengeMode; // 0x16
	public static bool ReturningFromChallengeCutScene; // 0x17
	[CompilerGeneratedAttribute] // RVA: 0xE405B0 Offset: 0xE405B0 VA: 0xE405B0
	private List<int> <ChosenCountries>k__BackingField; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE405C0 Offset: 0xE405C0 VA: 0xE405C0
	private static Random <Rand>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE405D0 Offset: 0xE405D0 VA: 0xE405D0
	private RNG <Random>k__BackingField; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE405E0 Offset: 0xE405E0 VA: 0xE405E0
	private int <Seed>k__BackingField; // 0x78
	[CompilerGeneratedAttribute] // RVA: 0xE405F0 Offset: 0xE405F0 VA: 0xE405F0
	private int <g_currUser>k__BackingField; // 0x7C
	[CompilerGeneratedAttribute] // RVA: 0xE40600 Offset: 0xE40600 VA: 0xE40600
	private byte <drillInjuryDay>k__BackingField; // 0x80
	[CompilerGeneratedAttribute] // RVA: 0xE40610 Offset: 0xE40610 VA: 0xE40610
	private SeFixtureInfo <g_fixInfo>k__BackingField; // 0x88
	[CompilerGeneratedAttribute] // RVA: 0xE40620 Offset: 0xE40620 VA: 0xE40620
	private Fixture <g_matchday_nextfix>k__BackingField; // 0x90
	[CompilerGeneratedAttribute] // RVA: 0xE40630 Offset: 0xE40630 VA: 0xE40630
	private List<LiveScoresOutput> <g_LiveScores>k__BackingField; // 0x98
	[CompilerGeneratedAttribute] // RVA: 0xE40640 Offset: 0xE40640 VA: 0xE40640
	private List<LiveScoresOutput> <g_allGames>k__BackingField; // 0xA0
	[CompilerGeneratedAttribute] // RVA: 0xE40650 Offset: 0xE40650 VA: 0xE40650
	private List<LiveTableOutput> <g_LiveTable>k__BackingField; // 0xA8
	[CompilerGeneratedAttribute] // RVA: 0xE40660 Offset: 0xE40660 VA: 0xE40660
	private Dictionary<int, CoachReport> <g_coachReports>k__BackingField; // 0xB0
	[CompilerGeneratedAttribute] // RVA: 0xE40670 Offset: 0xE40670 VA: 0xE40670
	private int <g_matchday_saveseed>k__BackingField; // 0xB8
	[CompilerGeneratedAttribute] // RVA: 0xE40680 Offset: 0xE40680 VA: 0xE40680
	private List<ScheduledMessage> <g_scheduledMessages>k__BackingField; // 0xC0
	[CompilerGeneratedAttribute] // RVA: 0xE40690 Offset: 0xE40690 VA: 0xE40690
	private DateTime <g_nextScheduledMessageDate>k__BackingField; // 0xC8
	[CompilerGeneratedAttribute] // RVA: 0xE406A0 Offset: 0xE406A0 VA: 0xE406A0
	private TacticInfo <g_tacticinfo>k__BackingField; // 0xD0
	[CompilerGeneratedAttribute] // RVA: 0xE406B0 Offset: 0xE406B0 VA: 0xE406B0
	private TacticAction <g_tacticaction>k__BackingField; // 0xD8
	[CompilerGeneratedAttribute] // RVA: 0xE406C0 Offset: 0xE406C0 VA: 0xE406C0
	private int[] <g_tm_aim>k__BackingField; // 0xE0
	[CompilerGeneratedAttribute] // RVA: 0xE406D0 Offset: 0xE406D0 VA: 0xE406D0
	private UI <ui>k__BackingField; // 0xE8
	[CompilerGeneratedAttribute] // RVA: 0xE406E0 Offset: 0xE406E0 VA: 0xE406E0
	private bool <g_bringUpToDate>k__BackingField; // 0xF0
	[CompilerGeneratedAttribute] // RVA: 0xE406F0 Offset: 0xE406F0 VA: 0xE406F0
	private int <g_matchday_flowpos>k__BackingField; // 0xF4
	[CompilerGeneratedAttribute] // RVA: 0xE40700 Offset: 0xE40700 VA: 0xE40700
	private bool <ClubMessagesEnabled>k__BackingField; // 0xF8
	[CompilerGeneratedAttribute] // RVA: 0xE40710 Offset: 0xE40710 VA: 0xE40710
	private bool <g_loadingSaveGame>k__BackingField; // 0xF9
	[CompilerGeneratedAttribute] // RVA: 0xE40720 Offset: 0xE40720 VA: 0xE40720
	private Dictionary<int, AssociationSeasonLogList> <g_association_seasonlog>k__BackingField; // 0x100
	[CompilerGeneratedAttribute] // RVA: 0xE40730 Offset: 0xE40730 VA: 0xE40730
	private Dictionary<int, ContinentalComp> <g_continentalCompetitions>k__BackingField; // 0x108
	[CompilerGeneratedAttribute] // RVA: 0xE40740 Offset: 0xE40740 VA: 0xE40740
	private List<ContinentalSeasonLogDictionary> <g_continental_seasonlog>k__BackingField; // 0x110
	[CompilerGeneratedAttribute] // RVA: 0xE40750 Offset: 0xE40750 VA: 0xE40750
	private Team[] <g_tm>k__BackingField; // 0x118
	[CompilerGeneratedAttribute] // RVA: 0xE40760 Offset: 0xE40760 VA: 0xE40760
	private Season <g_season>k__BackingField; // 0x120
	[CompilerGeneratedAttribute] // RVA: 0xE40770 Offset: 0xE40770 VA: 0xE40770
	private Dictionary<int, Association> <g_association>k__BackingField; // 0x128
	[CompilerGeneratedAttribute] // RVA: 0xE40780 Offset: 0xE40780 VA: 0xE40780
	private InjuredPlayers <g_injuredPlayers>k__BackingField; // 0x130
	[CompilerGeneratedAttribute] // RVA: 0xE40790 Offset: 0xE40790 VA: 0xE40790
	private List<int> <g_recentbans>k__BackingField; // 0x138
	[CompilerGeneratedAttribute] // RVA: 0xE407A0 Offset: 0xE407A0 VA: 0xE407A0
	private Dictionary<int, CountryData> <g_CountryData>k__BackingField; // 0x140
	[CompilerGeneratedAttribute] // RVA: 0xE407B0 Offset: 0xE407B0 VA: 0xE407B0
	private Dictionary<int, PlayerData> <g_PlayerData>k__BackingField; // 0x148
	[CompilerGeneratedAttribute] // RVA: 0xE407C0 Offset: 0xE407C0 VA: 0xE407C0
	private int <g_PlayerData_NextPlayerID>k__BackingField; // 0x150
	[CompilerGeneratedAttribute] // RVA: 0xE407D0 Offset: 0xE407D0 VA: 0xE407D0
	private Dictionary<int, int> <g_playerDataIDLookup>k__BackingField; // 0x158
	[CompilerGeneratedAttribute] // RVA: 0xE407E0 Offset: 0xE407E0 VA: 0xE407E0
	private Dictionary<short, Club> <g_ClubData>k__BackingField; // 0x160
	[CompilerGeneratedAttribute] // RVA: 0xE407F0 Offset: 0xE407F0 VA: 0xE407F0
	private int <g_ClubDataLastClubIndex>k__BackingField; // 0x168
	[CompilerGeneratedAttribute] // RVA: 0xE40800 Offset: 0xE40800 VA: 0xE40800
	private Dictionary<short, short> <g_ClubDataIDLookup>k__BackingField; // 0x170
	[CompilerGeneratedAttribute] // RVA: 0xE40810 Offset: 0xE40810 VA: 0xE40810
	private Dictionary<int, LeagueData> <g_LeagueData>k__BackingField; // 0x178
	[CompilerGeneratedAttribute] // RVA: 0xE40820 Offset: 0xE40820 VA: 0xE40820
	private Dictionary<int, LeagueData> <g_UnplayableLeagueData>k__BackingField; // 0x180
	[CompilerGeneratedAttribute] // RVA: 0xE40830 Offset: 0xE40830 VA: 0xE40830
	private Dictionary<int, LeagueFinances> <g_LeagueFinances>k__BackingField; // 0x188
	[CompilerGeneratedAttribute] // RVA: 0xE40840 Offset: 0xE40840 VA: 0xE40840
	private Dictionary<int, DateTime> <g_LeagueFinanceSchedule>k__BackingField; // 0x190
	[CompilerGeneratedAttribute] // RVA: 0xE40850 Offset: 0xE40850 VA: 0xE40850
	private Dictionary<int, PlayerCareerStats> <g_playerCareerStats>k__BackingField; // 0x198
	[CompilerGeneratedAttribute] // RVA: 0xE40860 Offset: 0xE40860 VA: 0xE40860
	private Dictionary<int, CupData> <g_CupData>k__BackingField; // 0x1A0
	[CompilerGeneratedAttribute] // RVA: 0xE40870 Offset: 0xE40870 VA: 0xE40870
	private StadiumPiece[] <g_StadiumPieces>k__BackingField; // 0x1A8
	[CompilerGeneratedAttribute] // RVA: 0xE40880 Offset: 0xE40880 VA: 0xE40880
	private DateTime <g_StadiumPieceConstructionFinish>k__BackingField; // 0x1B0
	[CompilerGeneratedAttribute] // RVA: 0xE40890 Offset: 0xE40890 VA: 0xE40890
	private bool <g_StadiumUpgradeInProgress>k__BackingField; // 0x1B8
	[CompilerGeneratedAttribute] // RVA: 0xE408A0 Offset: 0xE408A0 VA: 0xE408A0
	private int <g_AddedStadiumSeats>k__BackingField; // 0x1BC
	[CompilerGeneratedAttribute] // RVA: 0xE408B0 Offset: 0xE408B0 VA: 0xE408B0
	private int <g_BuildingSeats>k__BackingField; // 0x1C0
	[CompilerGeneratedAttribute] // RVA: 0xE408C0 Offset: 0xE408C0 VA: 0xE408C0
	private int <g_PrevStandLevel>k__BackingField; // 0x1C4
	[CompilerGeneratedAttribute] // RVA: 0xE408D0 Offset: 0xE408D0 VA: 0xE408D0
	private Dictionary<int, StadiumData> <g_StadiumData>k__BackingField; // 0x1C8
	[CompilerGeneratedAttribute] // RVA: 0xE408E0 Offset: 0xE408E0 VA: 0xE408E0
	private Dictionary<int, int> <g_StadiumDataIDLookup>k__BackingField; // 0x1D0
	[CompilerGeneratedAttribute] // RVA: 0xE408F0 Offset: 0xE408F0 VA: 0xE408F0
	private Dictionary<int, ManagerData> <g_ManagerData>k__BackingField; // 0x1D8
	[CompilerGeneratedAttribute] // RVA: 0xE40900 Offset: 0xE40900 VA: 0xE40900
	private Dictionary<int, int> <g_ManagerDataIDLookup>k__BackingField; // 0x1E0
	[CompilerGeneratedAttribute] // RVA: 0xE40910 Offset: 0xE40910 VA: 0xE40910
	private Dictionary<short, PlayerSquad> <g_ClubPlayer>k__BackingField; // 0x1E8
	[CompilerGeneratedAttribute] // RVA: 0xE40920 Offset: 0xE40920 VA: 0xE40920
	private Dictionary<short, ListInt> <g_clubdata_playerswantingbigclubtransfer>k__BackingField; // 0x1F0
	[CompilerGeneratedAttribute] // RVA: 0xE40930 Offset: 0xE40930 VA: 0xE40930
	private Dictionary<int, DateTime> <g_clubdata_lastloandate>k__BackingField; // 0x1F8
	[CompilerGeneratedAttribute] // RVA: 0xE40940 Offset: 0xE40940 VA: 0xE40940
	private Dictionary<int, ManagedRatingList> <g_PlayerData_ManagedRating>k__BackingField; // 0x200
	[CompilerGeneratedAttribute] // RVA: 0xE40950 Offset: 0xE40950 VA: 0xE40950
	private Dictionary<int, ManagedAttributesList> <g_PlayerData_ManagedAttributes>k__BackingField; // 0x208
	[CompilerGeneratedAttribute] // RVA: 0xE40960 Offset: 0xE40960 VA: 0xE40960
	private FacilityManager <FacilityManager>k__BackingField; // 0x210
	[CompilerGeneratedAttribute] // RVA: 0xE40970 Offset: 0xE40970 VA: 0xE40970
	private Dictionary<int, Scout> <g_Scouts>k__BackingField; // 0x218
	[CompilerGeneratedAttribute] // RVA: 0xE40980 Offset: 0xE40980 VA: 0xE40980
	private List<ScoutSearch> <g_ScoutingSearch>k__BackingField; // 0x220
	[CompilerGeneratedAttribute] // RVA: 0xE40990 Offset: 0xE40990 VA: 0xE40990
	private ScoutSearch <g_lastScoutSearch>k__BackingField; // 0x228
	[CompilerGeneratedAttribute] // RVA: 0xE409A0 Offset: 0xE409A0 VA: 0xE409A0
	private List<int> <g_lastScoutCountries>k__BackingField; // 0x230
	[CompilerGeneratedAttribute] // RVA: 0xE409B0 Offset: 0xE409B0 VA: 0xE409B0
	private Dictionary<int, ScoutedAttributesPlayer> <g_PlayersScouted>k__BackingField; // 0x238
	[CompilerGeneratedAttribute] // RVA: 0xE409C0 Offset: 0xE409C0 VA: 0xE409C0
	private TrainingDrillManager <g_trainingDrillManager>k__BackingField; // 0x240
	[CompilerGeneratedAttribute] // RVA: 0xE409D0 Offset: 0xE409D0 VA: 0xE409D0
	private TrainingManager <g_trainingManager>k__BackingField; // 0x248
	[CompilerGeneratedAttribute] // RVA: 0xE409E0 Offset: 0xE409E0 VA: 0xE409E0
	private YouthManager <g_youthManager>k__BackingField; // 0x250
	[CompilerGeneratedAttribute] // RVA: 0xE409F0 Offset: 0xE409F0 VA: 0xE409F0
	private TasklistManager <g_taskListManager>k__BackingField; // 0x258
	[CompilerGeneratedAttribute] // RVA: 0xE40A00 Offset: 0xE40A00 VA: 0xE40A00
	private Dictionary<int, Staff> <g_staffdata>k__BackingField; // 0x260
	[CompilerGeneratedAttribute] // RVA: 0xE40A10 Offset: 0xE40A10 VA: 0xE40A10
	private int <g_staffdata_nextstaffid>k__BackingField; // 0x268
	[CompilerGeneratedAttribute] // RVA: 0xE40A20 Offset: 0xE40A20 VA: 0xE40A20
	private List<int> <staffCreationQueue>k__BackingField; // 0x270
	[CompilerGeneratedAttribute] // RVA: 0xE40A30 Offset: 0xE40A30 VA: 0xE40A30
	private List<TransferBid> <g_stafftransferbids>k__BackingField; // 0x278
	[CompilerGeneratedAttribute] // RVA: 0xE40A40 Offset: 0xE40A40 VA: 0xE40A40
	private Dictionary<int, ArrayInt> <g_staffdata_attributes>k__BackingField; // 0x280
	[CompilerGeneratedAttribute] // RVA: 0xE40A50 Offset: 0xE40A50 VA: 0xE40A50
	private Dictionary<int, double> <g_playersExpectedGames>k__BackingField; // 0x288
	[CompilerGeneratedAttribute] // RVA: 0xE40A60 Offset: 0xE40A60 VA: 0xE40A60
	private bool <g_vipPackage>k__BackingField; // 0x290
	[CompilerGeneratedAttribute] // RVA: 0xE40A70 Offset: 0xE40A70 VA: 0xE40A70
	private string <g_vipCountryCode>k__BackingField; // 0x298
	[CompilerGeneratedAttribute] // RVA: 0xE40A80 Offset: 0xE40A80 VA: 0xE40A80
	private int <g_vip_respawnid>k__BackingField; // 0x2A0
	[CompilerGeneratedAttribute] // RVA: 0xE40A90 Offset: 0xE40A90 VA: 0xE40A90
	private string <g_vip_respawn_firstname>k__BackingField; // 0x2A8
	[CompilerGeneratedAttribute] // RVA: 0xE40AA0 Offset: 0xE40AA0 VA: 0xE40AA0
	private string <g_vip_respawn_lastname>k__BackingField; // 0x2B0
	[CompilerGeneratedAttribute] // RVA: 0xE40AB0 Offset: 0xE40AB0 VA: 0xE40AB0
	private string <googleServerAuthCode>k__BackingField; // 0x2B8
	[CompilerGeneratedAttribute] // RVA: 0xE40AC0 Offset: 0xE40AC0 VA: 0xE40AC0
	private string <iosCode>k__BackingField; // 0x2C0
	[CompilerGeneratedAttribute] // RVA: 0xE40AD0 Offset: 0xE40AD0 VA: 0xE40AD0
	private string <steamCode>k__BackingField; // 0x2C8
	[CompilerGeneratedAttribute] // RVA: 0xE40AE0 Offset: 0xE40AE0 VA: 0xE40AE0
	private string <facebookCode>k__BackingField; // 0x2D0
	[CompilerGeneratedAttribute] // RVA: 0xE40AF0 Offset: 0xE40AF0 VA: 0xE40AF0
	private int <platformType>k__BackingField; // 0x2D8
	[CompilerGeneratedAttribute] // RVA: 0xE40B00 Offset: 0xE40B00 VA: 0xE40B00
	private string <platformID>k__BackingField; // 0x2E0
	[CompilerGeneratedAttribute] // RVA: 0xE40B10 Offset: 0xE40B10 VA: 0xE40B10
	private string <steamId>k__BackingField; // 0x2E8
	[CompilerGeneratedAttribute] // RVA: 0xE40B20 Offset: 0xE40B20 VA: 0xE40B20
	private string <facebookId>k__BackingField; // 0x2F0
	[CompilerGeneratedAttribute] // RVA: 0xE40B30 Offset: 0xE40B30 VA: 0xE40B30
	private PushNotifications <pushNotifications>k__BackingField; // 0x2F8
	[CompilerGeneratedAttribute] // RVA: 0xE40B40 Offset: 0xE40B40 VA: 0xE40B40
	private string <facebookName>k__BackingField; // 0x300
	[CompilerGeneratedAttribute] // RVA: 0xE40B50 Offset: 0xE40B50 VA: 0xE40B50
	private float <fbCurrencyOffset>k__BackingField; // 0x308
	[CompilerGeneratedAttribute] // RVA: 0xE40B60 Offset: 0xE40B60 VA: 0xE40B60
	private float <fbUsdExchange>k__BackingField; // 0x30C
	[CompilerGeneratedAttribute] // RVA: 0xE40B70 Offset: 0xE40B70 VA: 0xE40B70
	private float <fbUsdExchangeInverse>k__BackingField; // 0x310
	[CompilerGeneratedAttribute] // RVA: 0xE40B80 Offset: 0xE40B80 VA: 0xE40B80
	private string <fbUserCurrency>k__BackingField; // 0x318
	[CompilerGeneratedAttribute] // RVA: 0xE40B90 Offset: 0xE40B90 VA: 0xE40B90
	private int <matchAdvertType>k__BackingField; // 0x320
	[CompilerGeneratedAttribute] // RVA: 0xE40BA0 Offset: 0xE40BA0 VA: 0xE40BA0
	private int <matchAdvertLength>k__BackingField; // 0x324
	[CompilerGeneratedAttribute] // RVA: 0xE40BB0 Offset: 0xE40BB0 VA: 0xE40BB0
	private int <matchAdsToRequest>k__BackingField; // 0x328
	[CompilerGeneratedAttribute] // RVA: 0xE40BC0 Offset: 0xE40BC0 VA: 0xE40BC0
	private string[] <selfHostedAdvertURLs>k__BackingField; // 0x330
	[CompilerGeneratedAttribute] // RVA: 0xE40BD0 Offset: 0xE40BD0 VA: 0xE40BD0
	private int <percentageOfMatchesToShowOurAds>k__BackingField; // 0x338
	[HideInInspector] // RVA: 0xE40BE0 Offset: 0xE40BE0 VA: 0xE40BE0
	public bool hasCustomFixture; // 0x33C
	[CompilerGeneratedAttribute] // RVA: 0xE40BF0 Offset: 0xE40BF0 VA: 0xE40BF0
	private string <CustomerCountryCode>k__BackingField; // 0x340
	[CompilerGeneratedAttribute] // RVA: 0xE40C00 Offset: 0xE40C00 VA: 0xE40C00
	private string <CustomerLang>k__BackingField; // 0x348
	[CompilerGeneratedAttribute] // RVA: 0xE40C10 Offset: 0xE40C10 VA: 0xE40C10
	private PlayerRespawnProfile <g_player_respawnprofile>k__BackingField; // 0x350
	[CompilerGeneratedAttribute] // RVA: 0xE40C20 Offset: 0xE40C20 VA: 0xE40C20
	private List<EngineQuick_TmStats> <g_eq_tmstats>k__BackingField; // 0x358
	[CompilerGeneratedAttribute] // RVA: 0xE40C30 Offset: 0xE40C30 VA: 0xE40C30
	private DateTime <g_fixtureTime>k__BackingField; // 0x360
	[CompilerGeneratedAttribute] // RVA: 0xE40C40 Offset: 0xE40C40 VA: 0xE40C40
	private int <g_boardConfidencePercentage>k__BackingField; // 0x368
	[CompilerGeneratedAttribute] // RVA: 0xE40C50 Offset: 0xE40C50 VA: 0xE40C50
	private ManagedClub[] <managedClub>k__BackingField; // 0x370
	[CompilerGeneratedAttribute] // RVA: 0xE40C60 Offset: 0xE40C60 VA: 0xE40C60
	private ManagedClubProfile <ManagedClubProfile>k__BackingField; // 0x378
	public int ManagedCountry; // 0x380
	[CompilerGeneratedAttribute] // RVA: 0xE40C70 Offset: 0xE40C70 VA: 0xE40C70
	private short <g_startClubID>k__BackingField; // 0x384
	[CompilerGeneratedAttribute] // RVA: 0xE40C80 Offset: 0xE40C80 VA: 0xE40C80
	private int <g_startLeagueID>k__BackingField; // 0x388
	[CompilerGeneratedAttribute] // RVA: 0xE40C90 Offset: 0xE40C90 VA: 0xE40C90
	private int <g_clubRating>k__BackingField; // 0x38C
	[CompilerGeneratedAttribute] // RVA: 0xE40CA0 Offset: 0xE40CA0 VA: 0xE40CA0
	private static bool <drawUnmanagedStadium>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE40CB0 Offset: 0xE40CB0 VA: 0xE40CB0
	private bool <matchReportVisible>k__BackingField; // 0x390
	[CompilerGeneratedAttribute] // RVA: 0xE40CC0 Offset: 0xE40CC0 VA: 0xE40CC0
	private bool <showLevelUpModalOnContinue>k__BackingField; // 0x391
	[CompilerGeneratedAttribute] // RVA: 0xE40CD0 Offset: 0xE40CD0 VA: 0xE40CD0
	private bool <showRateAppModalOnContinue>k__BackingField; // 0x392
	[CompilerGeneratedAttribute] // RVA: 0xE40CE0 Offset: 0xE40CE0 VA: 0xE40CE0
	private bool <showRewardModal>k__BackingField; // 0x393
	[CompilerGeneratedAttribute] // RVA: 0xE40CF0 Offset: 0xE40CF0 VA: 0xE40CF0
	private bool <alwaysAppStore>k__BackingField; // 0x394
	[CompilerGeneratedAttribute] // RVA: 0xE40D00 Offset: 0xE40D00 VA: 0xE40D00
	private bool <maintenenceMode>k__BackingField; // 0x395
	[CompilerGeneratedAttribute] // RVA: 0xE40D10 Offset: 0xE40D10 VA: 0xE40D10
	private bool <hasShownUpcomingMaintenence>k__BackingField; // 0x396
	[CompilerGeneratedAttribute] // RVA: 0xE40D20 Offset: 0xE40D20 VA: 0xE40D20
	private bool <usePremLogos>k__BackingField; // 0x397
	[CompilerGeneratedAttribute] // RVA: 0xE40D30 Offset: 0xE40D30 VA: 0xE40D30
	private bool <EndOfSeasonScreen>k__BackingField; // 0x398
	[CompilerGeneratedAttribute] // RVA: 0xE40D40 Offset: 0xE40D40 VA: 0xE40D40
	private JobApplicationManager <jobApplicationManager>k__BackingField; // 0x3A0
	[CompilerGeneratedAttribute] // RVA: 0xE40D50 Offset: 0xE40D50 VA: 0xE40D50
	private DateTime <BalanceSheetTime>k__BackingField; // 0x3A8
	[CompilerGeneratedAttribute] // RVA: 0xE40D60 Offset: 0xE40D60 VA: 0xE40D60
	private int <NumUnreadSupportMsgs>k__BackingField; // 0x3B0
	[CompilerGeneratedAttribute] // RVA: 0xE40D70 Offset: 0xE40D70 VA: 0xE40D70
	private int <infoDate>k__BackingField; // 0x3B4
	[CompilerGeneratedAttribute] // RVA: 0xE40D80 Offset: 0xE40D80 VA: 0xE40D80
	private Game.PackState <freePackState>k__BackingField; // 0x3B8
	[CompilerGeneratedAttribute] // RVA: 0xE40D90 Offset: 0xE40D90 VA: 0xE40D90
	private AchievementsTracker <achievementsTracker>k__BackingField; // 0x3C0
	[CompilerGeneratedAttribute] // RVA: 0xE40DA0 Offset: 0xE40DA0 VA: 0xE40DA0
	private PlayerConcernsScheduler <playerConcernsScheduler>k__BackingField; // 0x3C8
	public UsersChallenge UsersChallenge; // 0x3D0
	[CompilerGeneratedAttribute] // RVA: 0xE40DB0 Offset: 0xE40DB0 VA: 0xE40DB0
	private MatchdayBoost <matchdayBoost>k__BackingField; // 0x3D8
	[CompilerGeneratedAttribute] // RVA: 0xE40DC0 Offset: 0xE40DC0 VA: 0xE40DC0
	private int <ManagerPoints>k__BackingField; // 0x3E0
	[CompilerGeneratedAttribute] // RVA: 0xE40DD0 Offset: 0xE40DD0 VA: 0xE40DD0
	private static bool <saveError>k__BackingField; // 0x21
	[CompilerGeneratedAttribute] // RVA: 0xE40DE0 Offset: 0xE40DE0 VA: 0xE40DE0
	private static bool <isOutOfMemoryError>k__BackingField; // 0x22
	[CompilerGeneratedAttribute] // RVA: 0xE40DF0 Offset: 0xE40DF0 VA: 0xE40DF0
	private static string <latestVersion>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE40E00 Offset: 0xE40E00 VA: 0xE40E00
	private static bool <enableInHouseInterstitial>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE40E10 Offset: 0xE40E10 VA: 0xE40E10
	private static bool <SaveNextContinue>k__BackingField; // 0x31
	[CompilerGeneratedAttribute] // RVA: 0xE40E20 Offset: 0xE40E20 VA: 0xE40E20
	private static bool <ShowOffineText>k__BackingField; // 0x32
	[CompilerGeneratedAttribute] // RVA: 0xE40E30 Offset: 0xE40E30 VA: 0xE40E30
	private static bool <checkForAutoDownload>k__BackingField; // 0x33
	[CompilerGeneratedAttribute] // RVA: 0xE40E40 Offset: 0xE40E40 VA: 0xE40E40
	private static bool <isBackupAfterSwitchAccount>k__BackingField; // 0x34
	[CompilerGeneratedAttribute] // RVA: 0xE40E50 Offset: 0xE40E50 VA: 0xE40E50
	private static string <loginResultString>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE40E60 Offset: 0xE40E60 VA: 0xE40E60
	private bool <hasSetSession>k__BackingField; // 0x3E4
	public int NumGamesPlayedThisSession; // 0x3E8
	[CompilerGeneratedAttribute] // RVA: 0xE40E70 Offset: 0xE40E70 VA: 0xE40E70
	private int <NumGamesPlayedThisSave>k__BackingField; // 0x3EC
	[CompilerGeneratedAttribute] // RVA: 0xE40E80 Offset: 0xE40E80 VA: 0xE40E80
	private int <NumSeasonsPlayedThisSave>k__BackingField; // 0x3F0
	[CompilerGeneratedAttribute] // RVA: 0xE40E90 Offset: 0xE40E90 VA: 0xE40E90
	private int <NumTimesPromotedThisSave>k__BackingField; // 0x3F4
	[CompilerGeneratedAttribute] // RVA: 0xE40EA0 Offset: 0xE40EA0 VA: 0xE40EA0
	private int <NumTimesRelegatedThisSave>k__BackingField; // 0x3F8
	[CompilerGeneratedAttribute] // RVA: 0xE40EB0 Offset: 0xE40EB0 VA: 0xE40EB0
	private int <NumLeaguesWonThisSave>k__BackingField; // 0x3FC
	[CompilerGeneratedAttribute] // RVA: 0xE40EC0 Offset: 0xE40EC0 VA: 0xE40EC0
	private int <NumCupsWonThisSave>k__BackingField; // 0x400
	[CompilerGeneratedAttribute] // RVA: 0xE40ED0 Offset: 0xE40ED0 VA: 0xE40ED0
	private string <QuickSDKUsername>k__BackingField; // 0x408
	[CompilerGeneratedAttribute] // RVA: 0xE40EE0 Offset: 0xE40EE0 VA: 0xE40EE0
	private string <QuickSDKUid>k__BackingField; // 0x410
	[CompilerGeneratedAttribute] // RVA: 0xE40EF0 Offset: 0xE40EF0 VA: 0xE40EF0
	private string <QuickSDKToken>k__BackingField; // 0x418
	[CompilerGeneratedAttribute] // RVA: 0xE40F00 Offset: 0xE40F00 VA: 0xE40F00
	private int <ManagerLevel>k__BackingField; // 0x420
	[CompilerGeneratedAttribute] // RVA: 0xE40F10 Offset: 0xE40F10 VA: 0xE40F10
	private int <clubPoints>k__BackingField; // 0x424
	[CompilerGeneratedAttribute] // RVA: 0xE40F20 Offset: 0xE40F20 VA: 0xE40F20
	private static SFOnlineUser <sfUser>k__BackingField; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE40F30 Offset: 0xE40F30 VA: 0xE40F30
	private bool <restartAppOneSDK>k__BackingField; // 0x428
	[CompilerGeneratedAttribute] // RVA: 0xE40F40 Offset: 0xE40F40 VA: 0xE40F40
	private ShopPricesData <shopPricesData>k__BackingField; // 0x430
	[CompilerGeneratedAttribute] // RVA: 0xE40F50 Offset: 0xE40F50 VA: 0xE40F50
	private FacebookRewardData <freePackData>k__BackingField; // 0x438
	[CompilerGeneratedAttribute] // RVA: 0xE40F60 Offset: 0xE40F60 VA: 0xE40F60
	private FacebookInviteData <inviteData>k__BackingField; // 0x440
	[CompilerGeneratedAttribute] // RVA: 0xE40F70 Offset: 0xE40F70 VA: 0xE40F70
	private string <wanCMSLoginSign>k__BackingField; // 0x448
	[CompilerGeneratedAttribute] // RVA: 0xE40F80 Offset: 0xE40F80 VA: 0xE40F80
	private string <wanCMSLogintime>k__BackingField; // 0x450
	[CompilerGeneratedAttribute] // RVA: 0xE40F90 Offset: 0xE40F90 VA: 0xE40F90
	private string <tencentUsername>k__BackingField; // 0x458
	[CompilerGeneratedAttribute] // RVA: 0xE40FA0 Offset: 0xE40FA0 VA: 0xE40FA0
	private string <tencentToken>k__BackingField; // 0x460
	[CompilerGeneratedAttribute] // RVA: 0xE40FB0 Offset: 0xE40FB0 VA: 0xE40FB0
	private string <tencentUserid>k__BackingField; // 0x468
	public List<int> screenStack; // 0x470
	public List<object> screenStackOpts; // 0x478
	public List<RandEvReaction> g_futureRespQueue; // 0x480
	public SaveFileUpload upload; // 0x488
	public Transfers transferInstance; // 0x490
	public static bool forceClubImageUpdate; // 0x48
	public static string CurrencySymbol; // 0x50
	public static double CurrencyConversionRate; // 0x58
	public bool isUltraThinDevice; // 0x498
	public bool ReturningFromMatchday; // 0x499
	public bool SkipMatch; // 0x49A
	public SQLiteDataService sqLiteDataService; // 0x4A0
	public SQLiteService sqLiteService; // 0x4A8
	[HideInInspector] // RVA: 0xE40FC0 Offset: 0xE40FC0 VA: 0xE40FC0
	public static float AdTimer; // 0x60
	[HideInInspector] // RVA: 0xE40FD0 Offset: 0xE40FD0 VA: 0xE40FD0
	public static bool ShowAd; // 0x64
	[HideInInspector] // RVA: 0xE40FE0 Offset: 0xE40FE0 VA: 0xE40FE0
	public static int AdInterval; // 0x68
	public DateTime CurrentDate; // 0x4B0
	public DateTime StartDate; // 0x4B8
	private Color redTextColour; // 0x4C0
	private Color orangeTextColour; // 0x4D0
	private Color oliveTextColour; // 0x4E0
	private Color greenTextColour; // 0x4F0
	private Color redTextColourFitness; // 0x500
	private Color darkOrangeColourFitness; // 0x510
	private Color orangeTextColourFitness; // 0x520
	private Color darkerYellowTextColourFitness; // 0x530
	private Color brigherYellowTextColourFitness; // 0x540
	private Color slightGreenTextColourFitness; // 0x550
	private Color brighterGreenTextColourFitness; // 0x560
	private Color greenTextColourFitness; // 0x570

	// Properties
	public List<int> ChosenCountries { get; set; }
	public static Random Rand { get; set; }
	public RNG Random { get; set; }
	public int Seed { get; set; }
	public int g_currUser { get; set; }
	public byte drillInjuryDay { get; set; }
	public SeFixtureInfo g_fixInfo { get; set; }
	public Fixture g_matchday_nextfix { get; set; }
	public List<LiveScoresOutput> g_LiveScores { get; set; }
	public List<LiveScoresOutput> g_allGames { get; set; }
	public List<LiveTableOutput> g_LiveTable { get; set; }
	public Dictionary<int, CoachReport> g_coachReports { get; set; }
	public int g_matchday_saveseed { get; set; }
	public List<ScheduledMessage> g_scheduledMessages { get; set; }
	public DateTime g_nextScheduledMessageDate { get; set; }
	public TacticInfo g_tacticinfo { get; set; }
	public TacticAction g_tacticaction { get; set; }
	public int[] g_tm_aim { get; set; }
	public UI ui { get; set; }
	public bool g_bringUpToDate { get; set; }
	public int g_matchday_flowpos { get; set; }
	public bool ClubMessagesEnabled { get; set; }
	public bool g_loadingSaveGame { get; set; }
	public Dictionary<int, AssociationSeasonLogList> g_association_seasonlog { get; set; }
	public Dictionary<int, ContinentalComp> g_continentalCompetitions { get; set; }
	public List<ContinentalSeasonLogDictionary> g_continental_seasonlog { get; set; }
	public Team[] g_tm { get; set; }
	public Season g_season { get; set; }
	public Dictionary<int, Association> g_association { get; set; }
	public InjuredPlayers g_injuredPlayers { get; set; }
	public List<int> g_recentbans { get; set; }
	public Dictionary<int, CountryData> g_CountryData { get; set; }
	public Dictionary<int, PlayerData> g_PlayerData { get; set; }
	public int g_PlayerData_NextPlayerID { get; set; }
	public Dictionary<int, int> g_playerDataIDLookup { get; set; }
	public Dictionary<short, Club> g_ClubData { get; set; }
	public int g_ClubDataLastClubIndex { get; set; }
	public Dictionary<short, short> g_ClubDataIDLookup { get; set; }
	public Dictionary<int, LeagueData> g_LeagueData { get; set; }
	public Dictionary<int, LeagueData> g_UnplayableLeagueData { get; set; }
	public Dictionary<int, LeagueFinances> g_LeagueFinances { get; set; }
	public Dictionary<int, DateTime> g_LeagueFinanceSchedule { get; set; }
	public Dictionary<int, PlayerCareerStats> g_playerCareerStats { get; set; }
	public Dictionary<int, CupData> g_CupData { get; set; }
	public StadiumPiece[] g_StadiumPieces { get; set; }
	public DateTime g_StadiumPieceConstructionFinish { get; set; }
	public bool g_StadiumUpgradeInProgress { get; set; }
	public int g_AddedStadiumSeats { get; set; }
	public int g_BuildingSeats { get; set; }
	public int g_PrevStandLevel { get; set; }
	public Dictionary<int, StadiumData> g_StadiumData { get; set; }
	public Dictionary<int, int> g_StadiumDataIDLookup { get; set; }
	public Dictionary<int, ManagerData> g_ManagerData { get; set; }
	public Dictionary<int, int> g_ManagerDataIDLookup { get; set; }
	public Dictionary<short, PlayerSquad> g_ClubPlayer { get; set; }
	public Dictionary<short, ListInt> g_clubdata_playerswantingbigclubtransfer { get; set; }
	public Dictionary<int, DateTime> g_clubdata_lastloandate { get; set; }
	public Dictionary<int, ManagedRatingList> g_PlayerData_ManagedRating { get; set; }
	public Dictionary<int, ManagedAttributesList> g_PlayerData_ManagedAttributes { get; set; }
	public FacilityManager FacilityManager { get; set; }
	public Dictionary<int, Scout> g_Scouts { get; set; }
	public List<ScoutSearch> g_ScoutingSearch { get; set; }
	public ScoutSearch g_lastScoutSearch { get; set; }
	public List<int> g_lastScoutCountries { get; set; }
	public Dictionary<int, ScoutedAttributesPlayer> g_PlayersScouted { get; set; }
	public TrainingDrillManager g_trainingDrillManager { get; set; }
	public TrainingManager g_trainingManager { get; set; }
	public YouthManager g_youthManager { get; set; }
	public TasklistManager g_taskListManager { get; set; }
	public Dictionary<int, Staff> g_staffdata { get; set; }
	public int g_staffdata_nextstaffid { get; set; }
	public List<int> staffCreationQueue { get; set; }
	public List<TransferBid> g_stafftransferbids { get; set; }
	public Dictionary<int, ArrayInt> g_staffdata_attributes { get; set; }
	public Dictionary<int, double> g_playersExpectedGames { get; set; }
	public bool g_vipPackage { get; set; }
	public string g_vipCountryCode { get; set; }
	public int g_vip_respawnid { get; set; }
	public string g_vip_respawn_firstname { get; set; }
	public string g_vip_respawn_lastname { get; set; }
	private string googleServerAuthCode { get; set; }
	public string iosCode { get; set; }
	private string steamCode { get; set; }
	private string facebookCode { get; set; }
	private int platformType { get; set; }
	private string platformID { get; set; }
	private string steamId { get; set; }
	private string facebookId { get; set; }
	public PushNotifications pushNotifications { get; set; }
	public string facebookName { get; set; }
	public float fbCurrencyOffset { get; set; }
	public float fbUsdExchange { get; set; }
	public float fbUsdExchangeInverse { get; set; }
	public string fbUserCurrency { get; set; }
	public int matchAdvertType { get; set; }
	public int matchAdvertLength { get; set; }
	public int matchAdsToRequest { get; set; }
	public string[] selfHostedAdvertURLs { get; set; }
	public int percentageOfMatchesToShowOurAds { get; set; }
	public string CustomerCountryCode { get; set; }
	public string CustomerLang { get; set; }
	public PlayerRespawnProfile g_player_respawnprofile { get; set; }
	public List<EngineQuick_TmStats> g_eq_tmstats { get; set; }
	public DateTime g_fixtureTime { get; set; }
	public int g_boardConfidencePercentage { get; set; }
	public ManagedClub[] managedClub { get; set; }
	public ManagedClubProfile ManagedClubProfile { get; set; }
	public short g_startClubID { get; set; }
	public int g_startLeagueID { get; set; }
	public int g_clubRating { get; set; }
	public static bool drawUnmanagedStadium { get; set; }
	public bool matchReportVisible { get; set; }
	public bool showLevelUpModalOnContinue { get; set; }
	public bool showRateAppModalOnContinue { get; set; }
	public bool showRewardModal { get; set; }
	public bool alwaysAppStore { get; set; }
	public bool maintenenceMode { get; set; }
	public bool hasShownUpcomingMaintenence { get; set; }
	public bool usePremLogos { get; set; }
	public bool EndOfSeasonScreen { get; set; }
	public JobApplicationManager jobApplicationManager { get; set; }
	public DateTime BalanceSheetTime { get; set; }
	public int NumUnreadSupportMsgs { get; set; }
	public int infoDate { get; set; }
	public Game.PackState freePackState { get; set; }
	public AchievementsTracker achievementsTracker { get; set; }
	public PlayerConcernsScheduler playerConcernsScheduler { get; set; }
	public MatchdayBoost matchdayBoost { get; set; }
	public int ManagerPoints { get; set; }
	public static bool saveError { get; set; }
	public static bool isOutOfMemoryError { get; set; }
	public static string latestVersion { get; set; }
	public static bool enableInHouseInterstitial { get; set; }
	public static bool SaveNextContinue { get; set; }
	public static bool ShowOffineText { get; set; }
	public static bool checkForAutoDownload { get; set; }
	public static bool isBackupAfterSwitchAccount { get; set; }
	public static string loginResultString { get; set; }
	public bool hasSetSession { get; set; }
	public int NumGamesPlayedThisSave { get; set; }
	public int NumSeasonsPlayedThisSave { get; set; }
	public int NumTimesPromotedThisSave { get; set; }
	public int NumTimesRelegatedThisSave { get; set; }
	public int NumLeaguesWonThisSave { get; set; }
	public int NumCupsWonThisSave { get; set; }
	public string QuickSDKUsername { get; set; }
	public string QuickSDKUid { get; set; }
	public string QuickSDKToken { get; set; }
	public int ManagerLevel { get; set; }
	private int clubPoints { get; set; }
	public static SFOnlineUser sfUser { get; set; }
	public bool restartAppOneSDK { get; set; }
	public ManagedClub CurrentManagedClub { get; }
	public short CurrentManagedClubId { get; }
	public int ClubPoints { get; }
	public ShopPricesData shopPricesData { get; set; }
	public FacebookRewardData freePackData { get; set; }
	public FacebookInviteData inviteData { get; set; }
	private string wanCMSLoginSign { get; set; }
	private string wanCMSLogintime { get; set; }
	private string tencentUsername { get; set; }
	private string tencentToken { get; set; }
	private string tencentUserid { get; set; }
	public static string GameName { get; }
	public bool IsGermanUser { get; }

	// Methods

	[IteratorStateMachineAttribute] // RVA: 0xE50D04 Offset: 0xE50D04 VA: 0xE50D04
	// RVA: 0x13D36BC Offset: 0x13D36BC VA: 0x13D36BC
	public IEnumerator Continue() { }

	[IteratorStateMachineAttribute] // RVA: 0xE50D68 Offset: 0xE50D68 VA: 0xE50D68
	// RVA: 0x13D3758 Offset: 0x13D3758 VA: 0x13D3758
	public IEnumerator DelayLoadingScreen() { }

	// RVA: 0x13D37E4 Offset: 0x13D37E4 VA: 0x13D37E4
	public void HideLoadingScreenInfo() { }

	[IteratorStateMachineAttribute] // RVA: 0xE50DCC Offset: 0xE50DCC VA: 0xE50DCC
	// RVA: 0x13D39C4 Offset: 0x13D39C4 VA: 0x13D39C4
	public IEnumerator DrawToolTip() { }

	// RVA: 0x13D3A60 Offset: 0x13D3A60 VA: 0x13D3A60
	private string toolTipText(int toolTips) { }

	// RVA: 0x13D3D9C Offset: 0x13D3D9C VA: 0x13D3D9C
	private bool Continue_DebugTransfers(int hourOfDay) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50E30 Offset: 0xE50E30 VA: 0xE50E30
	// RVA: 0x13D4248 Offset: 0x13D4248 VA: 0x13D4248
	public List<int> get_ChosenCountries() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50E40 Offset: 0xE50E40 VA: 0xE50E40
	// RVA: 0x13D4250 Offset: 0x13D4250 VA: 0x13D4250
	public void set_ChosenCountries(List<int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50E50 Offset: 0xE50E50 VA: 0xE50E50
	// RVA: 0x13D4258 Offset: 0x13D4258 VA: 0x13D4258
	public static Random get_Rand() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50E60 Offset: 0xE50E60 VA: 0xE50E60
	// RVA: 0x13D42C0 Offset: 0x13D42C0 VA: 0x13D42C0
	public static void set_Rand(Random value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50E70 Offset: 0xE50E70 VA: 0xE50E70
	// RVA: 0x13D432C Offset: 0x13D432C VA: 0x13D432C
	public RNG get_Random() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50E80 Offset: 0xE50E80 VA: 0xE50E80
	// RVA: 0x13D4334 Offset: 0x13D4334 VA: 0x13D4334
	public void set_Random(RNG value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50E90 Offset: 0xE50E90 VA: 0xE50E90
	// RVA: 0x13D433C Offset: 0x13D433C VA: 0x13D433C
	public int get_Seed() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50EA0 Offset: 0xE50EA0 VA: 0xE50EA0
	// RVA: 0x13D4344 Offset: 0x13D4344 VA: 0x13D4344
	public void set_Seed(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50EB0 Offset: 0xE50EB0 VA: 0xE50EB0
	// RVA: 0x13D434C Offset: 0x13D434C VA: 0x13D434C
	public int get_g_currUser() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50EC0 Offset: 0xE50EC0 VA: 0xE50EC0
	// RVA: 0x13D4354 Offset: 0x13D4354 VA: 0x13D4354
	public void set_g_currUser(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50ED0 Offset: 0xE50ED0 VA: 0xE50ED0
	// RVA: 0x13D435C Offset: 0x13D435C VA: 0x13D435C
	public byte get_drillInjuryDay() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50EE0 Offset: 0xE50EE0 VA: 0xE50EE0
	// RVA: 0x13D4364 Offset: 0x13D4364 VA: 0x13D4364
	public void set_drillInjuryDay(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50EF0 Offset: 0xE50EF0 VA: 0xE50EF0
	// RVA: 0x13D436C Offset: 0x13D436C VA: 0x13D436C
	public SeFixtureInfo get_g_fixInfo() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50F00 Offset: 0xE50F00 VA: 0xE50F00
	// RVA: 0x13D4374 Offset: 0x13D4374 VA: 0x13D4374
	public void set_g_fixInfo(SeFixtureInfo value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50F10 Offset: 0xE50F10 VA: 0xE50F10
	// RVA: 0x13D437C Offset: 0x13D437C VA: 0x13D437C
	public Fixture get_g_matchday_nextfix() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50F20 Offset: 0xE50F20 VA: 0xE50F20
	// RVA: 0x13D4384 Offset: 0x13D4384 VA: 0x13D4384
	public void set_g_matchday_nextfix(Fixture value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50F30 Offset: 0xE50F30 VA: 0xE50F30
	// RVA: 0x13D438C Offset: 0x13D438C VA: 0x13D438C
	public List<LiveScoresOutput> get_g_LiveScores() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50F40 Offset: 0xE50F40 VA: 0xE50F40
	// RVA: 0x13D4394 Offset: 0x13D4394 VA: 0x13D4394
	public void set_g_LiveScores(List<LiveScoresOutput> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50F50 Offset: 0xE50F50 VA: 0xE50F50
	// RVA: 0x13D439C Offset: 0x13D439C VA: 0x13D439C
	public List<LiveScoresOutput> get_g_allGames() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50F60 Offset: 0xE50F60 VA: 0xE50F60
	// RVA: 0x13D43A4 Offset: 0x13D43A4 VA: 0x13D43A4
	public void set_g_allGames(List<LiveScoresOutput> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50F70 Offset: 0xE50F70 VA: 0xE50F70
	// RVA: 0x13D43AC Offset: 0x13D43AC VA: 0x13D43AC
	public List<LiveTableOutput> get_g_LiveTable() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50F80 Offset: 0xE50F80 VA: 0xE50F80
	// RVA: 0x13D43B4 Offset: 0x13D43B4 VA: 0x13D43B4
	public void set_g_LiveTable(List<LiveTableOutput> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50F90 Offset: 0xE50F90 VA: 0xE50F90
	// RVA: 0x13D43BC Offset: 0x13D43BC VA: 0x13D43BC
	public Dictionary<int, CoachReport> get_g_coachReports() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50FA0 Offset: 0xE50FA0 VA: 0xE50FA0
	// RVA: 0x13D43C4 Offset: 0x13D43C4 VA: 0x13D43C4
	public void set_g_coachReports(Dictionary<int, CoachReport> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50FB0 Offset: 0xE50FB0 VA: 0xE50FB0
	// RVA: 0x13D43CC Offset: 0x13D43CC VA: 0x13D43CC
	public int get_g_matchday_saveseed() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50FC0 Offset: 0xE50FC0 VA: 0xE50FC0
	// RVA: 0x13D43D4 Offset: 0x13D43D4 VA: 0x13D43D4
	public void set_g_matchday_saveseed(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50FD0 Offset: 0xE50FD0 VA: 0xE50FD0
	// RVA: 0x13D43DC Offset: 0x13D43DC VA: 0x13D43DC
	public List<ScheduledMessage> get_g_scheduledMessages() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50FE0 Offset: 0xE50FE0 VA: 0xE50FE0
	// RVA: 0x13D43E4 Offset: 0x13D43E4 VA: 0x13D43E4
	public void set_g_scheduledMessages(List<ScheduledMessage> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50FF0 Offset: 0xE50FF0 VA: 0xE50FF0
	// RVA: 0x13D43EC Offset: 0x13D43EC VA: 0x13D43EC
	public DateTime get_g_nextScheduledMessageDate() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51000 Offset: 0xE51000 VA: 0xE51000
	// RVA: 0x13D43F4 Offset: 0x13D43F4 VA: 0x13D43F4
	public void set_g_nextScheduledMessageDate(DateTime value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51010 Offset: 0xE51010 VA: 0xE51010
	// RVA: 0x13D43FC Offset: 0x13D43FC VA: 0x13D43FC
	public TacticInfo get_g_tacticinfo() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51020 Offset: 0xE51020 VA: 0xE51020
	// RVA: 0x13D4404 Offset: 0x13D4404 VA: 0x13D4404
	public void set_g_tacticinfo(TacticInfo value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51030 Offset: 0xE51030 VA: 0xE51030
	// RVA: 0x13D440C Offset: 0x13D440C VA: 0x13D440C
	public TacticAction get_g_tacticaction() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51040 Offset: 0xE51040 VA: 0xE51040
	// RVA: 0x13D4414 Offset: 0x13D4414 VA: 0x13D4414
	public void set_g_tacticaction(TacticAction value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51050 Offset: 0xE51050 VA: 0xE51050
	// RVA: 0x13D441C Offset: 0x13D441C VA: 0x13D441C
	public int[] get_g_tm_aim() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51060 Offset: 0xE51060 VA: 0xE51060
	// RVA: 0x13D4424 Offset: 0x13D4424 VA: 0x13D4424
	public void set_g_tm_aim(int[] value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51070 Offset: 0xE51070 VA: 0xE51070
	// RVA: 0x13D442C Offset: 0x13D442C VA: 0x13D442C
	public UI get_ui() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51080 Offset: 0xE51080 VA: 0xE51080
	// RVA: 0x13D4434 Offset: 0x13D4434 VA: 0x13D4434
	public void set_ui(UI value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51090 Offset: 0xE51090 VA: 0xE51090
	// RVA: 0x13D443C Offset: 0x13D443C VA: 0x13D443C
	public bool get_g_bringUpToDate() { }

	[CompilerGeneratedAttribute] // RVA: 0xE510A0 Offset: 0xE510A0 VA: 0xE510A0
	// RVA: 0x13D4444 Offset: 0x13D4444 VA: 0x13D4444
	public void set_g_bringUpToDate(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE510B0 Offset: 0xE510B0 VA: 0xE510B0
	// RVA: 0x13D4450 Offset: 0x13D4450 VA: 0x13D4450
	public int get_g_matchday_flowpos() { }

	[CompilerGeneratedAttribute] // RVA: 0xE510C0 Offset: 0xE510C0 VA: 0xE510C0
	// RVA: 0x13D4458 Offset: 0x13D4458 VA: 0x13D4458
	public void set_g_matchday_flowpos(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE510D0 Offset: 0xE510D0 VA: 0xE510D0
	// RVA: 0x13D4460 Offset: 0x13D4460 VA: 0x13D4460
	public bool get_ClubMessagesEnabled() { }

	[CompilerGeneratedAttribute] // RVA: 0xE510E0 Offset: 0xE510E0 VA: 0xE510E0
	// RVA: 0x13D4468 Offset: 0x13D4468 VA: 0x13D4468
	public void set_ClubMessagesEnabled(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE510F0 Offset: 0xE510F0 VA: 0xE510F0
	// RVA: 0x13D4474 Offset: 0x13D4474 VA: 0x13D4474
	public bool get_g_loadingSaveGame() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51100 Offset: 0xE51100 VA: 0xE51100
	// RVA: 0x13D447C Offset: 0x13D447C VA: 0x13D447C
	public void set_g_loadingSaveGame(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51110 Offset: 0xE51110 VA: 0xE51110
	// RVA: 0x13D4488 Offset: 0x13D4488 VA: 0x13D4488
	public Dictionary<int, AssociationSeasonLogList> get_g_association_seasonlog() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51120 Offset: 0xE51120 VA: 0xE51120
	// RVA: 0x13D4490 Offset: 0x13D4490 VA: 0x13D4490
	public void set_g_association_seasonlog(Dictionary<int, AssociationSeasonLogList> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51130 Offset: 0xE51130 VA: 0xE51130
	// RVA: 0x13D4498 Offset: 0x13D4498 VA: 0x13D4498
	public Dictionary<int, ContinentalComp> get_g_continentalCompetitions() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51140 Offset: 0xE51140 VA: 0xE51140
	// RVA: 0x13D44A0 Offset: 0x13D44A0 VA: 0x13D44A0
	public void set_g_continentalCompetitions(Dictionary<int, ContinentalComp> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51150 Offset: 0xE51150 VA: 0xE51150
	// RVA: 0x13D44A8 Offset: 0x13D44A8 VA: 0x13D44A8
	public List<ContinentalSeasonLogDictionary> get_g_continental_seasonlog() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51160 Offset: 0xE51160 VA: 0xE51160
	// RVA: 0x13D44B0 Offset: 0x13D44B0 VA: 0x13D44B0
	public void set_g_continental_seasonlog(List<ContinentalSeasonLogDictionary> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51170 Offset: 0xE51170 VA: 0xE51170
	// RVA: 0x13D44B8 Offset: 0x13D44B8 VA: 0x13D44B8
	public Team[] get_g_tm() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51180 Offset: 0xE51180 VA: 0xE51180
	// RVA: 0x13D44C0 Offset: 0x13D44C0 VA: 0x13D44C0
	public void set_g_tm(Team[] value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51190 Offset: 0xE51190 VA: 0xE51190
	// RVA: 0x13D44C8 Offset: 0x13D44C8 VA: 0x13D44C8
	public Season get_g_season() { }

	[CompilerGeneratedAttribute] // RVA: 0xE511A0 Offset: 0xE511A0 VA: 0xE511A0
	// RVA: 0x13D44D0 Offset: 0x13D44D0 VA: 0x13D44D0
	public void set_g_season(Season value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE511B0 Offset: 0xE511B0 VA: 0xE511B0
	// RVA: 0x13D44D8 Offset: 0x13D44D8 VA: 0x13D44D8
	public Dictionary<int, Association> get_g_association() { }

	[CompilerGeneratedAttribute] // RVA: 0xE511C0 Offset: 0xE511C0 VA: 0xE511C0
	// RVA: 0x13D44E0 Offset: 0x13D44E0 VA: 0x13D44E0
	public void set_g_association(Dictionary<int, Association> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE511D0 Offset: 0xE511D0 VA: 0xE511D0
	// RVA: 0x13D44E8 Offset: 0x13D44E8 VA: 0x13D44E8
	public InjuredPlayers get_g_injuredPlayers() { }

	[CompilerGeneratedAttribute] // RVA: 0xE511E0 Offset: 0xE511E0 VA: 0xE511E0
	// RVA: 0x13D44F0 Offset: 0x13D44F0 VA: 0x13D44F0
	public void set_g_injuredPlayers(InjuredPlayers value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE511F0 Offset: 0xE511F0 VA: 0xE511F0
	// RVA: 0x13D44F8 Offset: 0x13D44F8 VA: 0x13D44F8
	public List<int> get_g_recentbans() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51200 Offset: 0xE51200 VA: 0xE51200
	// RVA: 0x13D4500 Offset: 0x13D4500 VA: 0x13D4500
	public void set_g_recentbans(List<int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51210 Offset: 0xE51210 VA: 0xE51210
	// RVA: 0x13D4508 Offset: 0x13D4508 VA: 0x13D4508
	public Dictionary<int, CountryData> get_g_CountryData() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51220 Offset: 0xE51220 VA: 0xE51220
	// RVA: 0x13D4510 Offset: 0x13D4510 VA: 0x13D4510
	public void set_g_CountryData(Dictionary<int, CountryData> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51230 Offset: 0xE51230 VA: 0xE51230
	// RVA: 0x13D4518 Offset: 0x13D4518 VA: 0x13D4518
	public Dictionary<int, PlayerData> get_g_PlayerData() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51240 Offset: 0xE51240 VA: 0xE51240
	// RVA: 0x13D4520 Offset: 0x13D4520 VA: 0x13D4520
	public void set_g_PlayerData(Dictionary<int, PlayerData> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51250 Offset: 0xE51250 VA: 0xE51250
	// RVA: 0x13D4528 Offset: 0x13D4528 VA: 0x13D4528
	public int get_g_PlayerData_NextPlayerID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51260 Offset: 0xE51260 VA: 0xE51260
	// RVA: 0x13D4530 Offset: 0x13D4530 VA: 0x13D4530
	public void set_g_PlayerData_NextPlayerID(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51270 Offset: 0xE51270 VA: 0xE51270
	// RVA: 0x13D4538 Offset: 0x13D4538 VA: 0x13D4538
	public Dictionary<int, int> get_g_playerDataIDLookup() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51280 Offset: 0xE51280 VA: 0xE51280
	// RVA: 0x13D4540 Offset: 0x13D4540 VA: 0x13D4540
	public void set_g_playerDataIDLookup(Dictionary<int, int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51290 Offset: 0xE51290 VA: 0xE51290
	// RVA: 0x13D4548 Offset: 0x13D4548 VA: 0x13D4548
	public Dictionary<short, Club> get_g_ClubData() { }

	[CompilerGeneratedAttribute] // RVA: 0xE512A0 Offset: 0xE512A0 VA: 0xE512A0
	// RVA: 0x13D4550 Offset: 0x13D4550 VA: 0x13D4550
	public void set_g_ClubData(Dictionary<short, Club> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE512B0 Offset: 0xE512B0 VA: 0xE512B0
	// RVA: 0x13D4558 Offset: 0x13D4558 VA: 0x13D4558
	public int get_g_ClubDataLastClubIndex() { }

	[CompilerGeneratedAttribute] // RVA: 0xE512C0 Offset: 0xE512C0 VA: 0xE512C0
	// RVA: 0x13D4560 Offset: 0x13D4560 VA: 0x13D4560
	public void set_g_ClubDataLastClubIndex(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE512D0 Offset: 0xE512D0 VA: 0xE512D0
	// RVA: 0x13D4568 Offset: 0x13D4568 VA: 0x13D4568
	public Dictionary<short, short> get_g_ClubDataIDLookup() { }

	[CompilerGeneratedAttribute] // RVA: 0xE512E0 Offset: 0xE512E0 VA: 0xE512E0
	// RVA: 0x13D4570 Offset: 0x13D4570 VA: 0x13D4570
	public void set_g_ClubDataIDLookup(Dictionary<short, short> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE512F0 Offset: 0xE512F0 VA: 0xE512F0
	// RVA: 0x13D4578 Offset: 0x13D4578 VA: 0x13D4578
	public Dictionary<int, LeagueData> get_g_LeagueData() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51300 Offset: 0xE51300 VA: 0xE51300
	// RVA: 0x13D4580 Offset: 0x13D4580 VA: 0x13D4580
	public void set_g_LeagueData(Dictionary<int, LeagueData> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51310 Offset: 0xE51310 VA: 0xE51310
	// RVA: 0x13D4588 Offset: 0x13D4588 VA: 0x13D4588
	public Dictionary<int, LeagueData> get_g_UnplayableLeagueData() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51320 Offset: 0xE51320 VA: 0xE51320
	// RVA: 0x13D4590 Offset: 0x13D4590 VA: 0x13D4590
	public void set_g_UnplayableLeagueData(Dictionary<int, LeagueData> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51330 Offset: 0xE51330 VA: 0xE51330
	// RVA: 0x13D4598 Offset: 0x13D4598 VA: 0x13D4598
	public Dictionary<int, LeagueFinances> get_g_LeagueFinances() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51340 Offset: 0xE51340 VA: 0xE51340
	// RVA: 0x13D45A0 Offset: 0x13D45A0 VA: 0x13D45A0
	public void set_g_LeagueFinances(Dictionary<int, LeagueFinances> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51350 Offset: 0xE51350 VA: 0xE51350
	// RVA: 0x13D45A8 Offset: 0x13D45A8 VA: 0x13D45A8
	public Dictionary<int, DateTime> get_g_LeagueFinanceSchedule() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51360 Offset: 0xE51360 VA: 0xE51360
	// RVA: 0x13D45B0 Offset: 0x13D45B0 VA: 0x13D45B0
	public void set_g_LeagueFinanceSchedule(Dictionary<int, DateTime> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51370 Offset: 0xE51370 VA: 0xE51370
	// RVA: 0x13D45B8 Offset: 0x13D45B8 VA: 0x13D45B8
	public Dictionary<int, PlayerCareerStats> get_g_playerCareerStats() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51380 Offset: 0xE51380 VA: 0xE51380
	// RVA: 0x13D45C0 Offset: 0x13D45C0 VA: 0x13D45C0
	public void set_g_playerCareerStats(Dictionary<int, PlayerCareerStats> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51390 Offset: 0xE51390 VA: 0xE51390
	// RVA: 0x13D45C8 Offset: 0x13D45C8 VA: 0x13D45C8
	public Dictionary<int, CupData> get_g_CupData() { }

	[CompilerGeneratedAttribute] // RVA: 0xE513A0 Offset: 0xE513A0 VA: 0xE513A0
	// RVA: 0x13D45D0 Offset: 0x13D45D0 VA: 0x13D45D0
	public void set_g_CupData(Dictionary<int, CupData> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE513B0 Offset: 0xE513B0 VA: 0xE513B0
	// RVA: 0x13D45D8 Offset: 0x13D45D8 VA: 0x13D45D8
	public StadiumPiece[] get_g_StadiumPieces() { }

	[CompilerGeneratedAttribute] // RVA: 0xE513C0 Offset: 0xE513C0 VA: 0xE513C0
	// RVA: 0x13D45E0 Offset: 0x13D45E0 VA: 0x13D45E0
	public void set_g_StadiumPieces(StadiumPiece[] value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE513D0 Offset: 0xE513D0 VA: 0xE513D0
	// RVA: 0x13D45E8 Offset: 0x13D45E8 VA: 0x13D45E8
	public DateTime get_g_StadiumPieceConstructionFinish() { }

	[CompilerGeneratedAttribute] // RVA: 0xE513E0 Offset: 0xE513E0 VA: 0xE513E0
	// RVA: 0x13D45F0 Offset: 0x13D45F0 VA: 0x13D45F0
	public void set_g_StadiumPieceConstructionFinish(DateTime value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE513F0 Offset: 0xE513F0 VA: 0xE513F0
	// RVA: 0x13D45F8 Offset: 0x13D45F8 VA: 0x13D45F8
	public bool get_g_StadiumUpgradeInProgress() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51400 Offset: 0xE51400 VA: 0xE51400
	// RVA: 0x13D4600 Offset: 0x13D4600 VA: 0x13D4600
	public void set_g_StadiumUpgradeInProgress(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51410 Offset: 0xE51410 VA: 0xE51410
	// RVA: 0x13D460C Offset: 0x13D460C VA: 0x13D460C
	public int get_g_AddedStadiumSeats() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51420 Offset: 0xE51420 VA: 0xE51420
	// RVA: 0x13D4614 Offset: 0x13D4614 VA: 0x13D4614
	public void set_g_AddedStadiumSeats(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51430 Offset: 0xE51430 VA: 0xE51430
	// RVA: 0x13D461C Offset: 0x13D461C VA: 0x13D461C
	public int get_g_BuildingSeats() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51440 Offset: 0xE51440 VA: 0xE51440
	// RVA: 0x13D4624 Offset: 0x13D4624 VA: 0x13D4624
	public void set_g_BuildingSeats(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51450 Offset: 0xE51450 VA: 0xE51450
	// RVA: 0x13D462C Offset: 0x13D462C VA: 0x13D462C
	public int get_g_PrevStandLevel() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51460 Offset: 0xE51460 VA: 0xE51460
	// RVA: 0x13D4634 Offset: 0x13D4634 VA: 0x13D4634
	public void set_g_PrevStandLevel(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51470 Offset: 0xE51470 VA: 0xE51470
	// RVA: 0x13D463C Offset: 0x13D463C VA: 0x13D463C
	public Dictionary<int, StadiumData> get_g_StadiumData() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51480 Offset: 0xE51480 VA: 0xE51480
	// RVA: 0x13D4644 Offset: 0x13D4644 VA: 0x13D4644
	public void set_g_StadiumData(Dictionary<int, StadiumData> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51490 Offset: 0xE51490 VA: 0xE51490
	// RVA: 0x13D464C Offset: 0x13D464C VA: 0x13D464C
	public Dictionary<int, int> get_g_StadiumDataIDLookup() { }

	[CompilerGeneratedAttribute] // RVA: 0xE514A0 Offset: 0xE514A0 VA: 0xE514A0
	// RVA: 0x13D4654 Offset: 0x13D4654 VA: 0x13D4654
	public void set_g_StadiumDataIDLookup(Dictionary<int, int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE514B0 Offset: 0xE514B0 VA: 0xE514B0
	// RVA: 0x13D465C Offset: 0x13D465C VA: 0x13D465C
	public Dictionary<int, ManagerData> get_g_ManagerData() { }

	[CompilerGeneratedAttribute] // RVA: 0xE514C0 Offset: 0xE514C0 VA: 0xE514C0
	// RVA: 0x13D4664 Offset: 0x13D4664 VA: 0x13D4664
	public void set_g_ManagerData(Dictionary<int, ManagerData> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE514D0 Offset: 0xE514D0 VA: 0xE514D0
	// RVA: 0x13D466C Offset: 0x13D466C VA: 0x13D466C
	public Dictionary<int, int> get_g_ManagerDataIDLookup() { }

	[CompilerGeneratedAttribute] // RVA: 0xE514E0 Offset: 0xE514E0 VA: 0xE514E0
	// RVA: 0x13D4674 Offset: 0x13D4674 VA: 0x13D4674
	public void set_g_ManagerDataIDLookup(Dictionary<int, int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE514F0 Offset: 0xE514F0 VA: 0xE514F0
	// RVA: 0x13D467C Offset: 0x13D467C VA: 0x13D467C
	public Dictionary<short, PlayerSquad> get_g_ClubPlayer() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51500 Offset: 0xE51500 VA: 0xE51500
	// RVA: 0x13D4684 Offset: 0x13D4684 VA: 0x13D4684
	public void set_g_ClubPlayer(Dictionary<short, PlayerSquad> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51510 Offset: 0xE51510 VA: 0xE51510
	// RVA: 0x13D468C Offset: 0x13D468C VA: 0x13D468C
	public Dictionary<short, ListInt> get_g_clubdata_playerswantingbigclubtransfer() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51520 Offset: 0xE51520 VA: 0xE51520
	// RVA: 0x13D4694 Offset: 0x13D4694 VA: 0x13D4694
	public void set_g_clubdata_playerswantingbigclubtransfer(Dictionary<short, ListInt> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51530 Offset: 0xE51530 VA: 0xE51530
	// RVA: 0x13D469C Offset: 0x13D469C VA: 0x13D469C
	public Dictionary<int, DateTime> get_g_clubdata_lastloandate() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51540 Offset: 0xE51540 VA: 0xE51540
	// RVA: 0x13D46A4 Offset: 0x13D46A4 VA: 0x13D46A4
	public void set_g_clubdata_lastloandate(Dictionary<int, DateTime> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51550 Offset: 0xE51550 VA: 0xE51550
	// RVA: 0x13D46AC Offset: 0x13D46AC VA: 0x13D46AC
	public Dictionary<int, ManagedRatingList> get_g_PlayerData_ManagedRating() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51560 Offset: 0xE51560 VA: 0xE51560
	// RVA: 0x13D46B4 Offset: 0x13D46B4 VA: 0x13D46B4
	public void set_g_PlayerData_ManagedRating(Dictionary<int, ManagedRatingList> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51570 Offset: 0xE51570 VA: 0xE51570
	// RVA: 0x13D46BC Offset: 0x13D46BC VA: 0x13D46BC
	public Dictionary<int, ManagedAttributesList> get_g_PlayerData_ManagedAttributes() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51580 Offset: 0xE51580 VA: 0xE51580
	// RVA: 0x13D46C4 Offset: 0x13D46C4 VA: 0x13D46C4
	public void set_g_PlayerData_ManagedAttributes(Dictionary<int, ManagedAttributesList> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51590 Offset: 0xE51590 VA: 0xE51590
	// RVA: 0x13D46CC Offset: 0x13D46CC VA: 0x13D46CC
	public FacilityManager get_FacilityManager() { }

	[CompilerGeneratedAttribute] // RVA: 0xE515A0 Offset: 0xE515A0 VA: 0xE515A0
	// RVA: 0x13D46D4 Offset: 0x13D46D4 VA: 0x13D46D4
	public void set_FacilityManager(FacilityManager value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE515B0 Offset: 0xE515B0 VA: 0xE515B0
	// RVA: 0x13D46DC Offset: 0x13D46DC VA: 0x13D46DC
	public Dictionary<int, Scout> get_g_Scouts() { }

	[CompilerGeneratedAttribute] // RVA: 0xE515C0 Offset: 0xE515C0 VA: 0xE515C0
	// RVA: 0x13D46E4 Offset: 0x13D46E4 VA: 0x13D46E4
	public void set_g_Scouts(Dictionary<int, Scout> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE515D0 Offset: 0xE515D0 VA: 0xE515D0
	// RVA: 0x13D46EC Offset: 0x13D46EC VA: 0x13D46EC
	public List<ScoutSearch> get_g_ScoutingSearch() { }

	[CompilerGeneratedAttribute] // RVA: 0xE515E0 Offset: 0xE515E0 VA: 0xE515E0
	// RVA: 0x13D46F4 Offset: 0x13D46F4 VA: 0x13D46F4
	public void set_g_ScoutingSearch(List<ScoutSearch> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE515F0 Offset: 0xE515F0 VA: 0xE515F0
	// RVA: 0x13D46FC Offset: 0x13D46FC VA: 0x13D46FC
	public ScoutSearch get_g_lastScoutSearch() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51600 Offset: 0xE51600 VA: 0xE51600
	// RVA: 0x13D4704 Offset: 0x13D4704 VA: 0x13D4704
	public void set_g_lastScoutSearch(ScoutSearch value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51610 Offset: 0xE51610 VA: 0xE51610
	// RVA: 0x13D470C Offset: 0x13D470C VA: 0x13D470C
	public List<int> get_g_lastScoutCountries() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51620 Offset: 0xE51620 VA: 0xE51620
	// RVA: 0x13D4714 Offset: 0x13D4714 VA: 0x13D4714
	public void set_g_lastScoutCountries(List<int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51630 Offset: 0xE51630 VA: 0xE51630
	// RVA: 0x13D471C Offset: 0x13D471C VA: 0x13D471C
	public Dictionary<int, ScoutedAttributesPlayer> get_g_PlayersScouted() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51640 Offset: 0xE51640 VA: 0xE51640
	// RVA: 0x13D4724 Offset: 0x13D4724 VA: 0x13D4724
	public void set_g_PlayersScouted(Dictionary<int, ScoutedAttributesPlayer> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51650 Offset: 0xE51650 VA: 0xE51650
	// RVA: 0x13D472C Offset: 0x13D472C VA: 0x13D472C
	public TrainingDrillManager get_g_trainingDrillManager() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51660 Offset: 0xE51660 VA: 0xE51660
	// RVA: 0x13D4734 Offset: 0x13D4734 VA: 0x13D4734
	public void set_g_trainingDrillManager(TrainingDrillManager value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51670 Offset: 0xE51670 VA: 0xE51670
	// RVA: 0x13D473C Offset: 0x13D473C VA: 0x13D473C
	public TrainingManager get_g_trainingManager() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51680 Offset: 0xE51680 VA: 0xE51680
	// RVA: 0x13D4744 Offset: 0x13D4744 VA: 0x13D4744
	public void set_g_trainingManager(TrainingManager value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51690 Offset: 0xE51690 VA: 0xE51690
	// RVA: 0x13D474C Offset: 0x13D474C VA: 0x13D474C
	public YouthManager get_g_youthManager() { }

	[CompilerGeneratedAttribute] // RVA: 0xE516A0 Offset: 0xE516A0 VA: 0xE516A0
	// RVA: 0x13D4754 Offset: 0x13D4754 VA: 0x13D4754
	public void set_g_youthManager(YouthManager value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE516B0 Offset: 0xE516B0 VA: 0xE516B0
	// RVA: 0x13D475C Offset: 0x13D475C VA: 0x13D475C
	public TasklistManager get_g_taskListManager() { }

	[CompilerGeneratedAttribute] // RVA: 0xE516C0 Offset: 0xE516C0 VA: 0xE516C0
	// RVA: 0x13D4764 Offset: 0x13D4764 VA: 0x13D4764
	public void set_g_taskListManager(TasklistManager value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE516D0 Offset: 0xE516D0 VA: 0xE516D0
	// RVA: 0x13D476C Offset: 0x13D476C VA: 0x13D476C
	public Dictionary<int, Staff> get_g_staffdata() { }

	[CompilerGeneratedAttribute] // RVA: 0xE516E0 Offset: 0xE516E0 VA: 0xE516E0
	// RVA: 0x13D4774 Offset: 0x13D4774 VA: 0x13D4774
	public void set_g_staffdata(Dictionary<int, Staff> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE516F0 Offset: 0xE516F0 VA: 0xE516F0
	// RVA: 0x13D477C Offset: 0x13D477C VA: 0x13D477C
	public int get_g_staffdata_nextstaffid() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51700 Offset: 0xE51700 VA: 0xE51700
	// RVA: 0x13D4784 Offset: 0x13D4784 VA: 0x13D4784
	public void set_g_staffdata_nextstaffid(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51710 Offset: 0xE51710 VA: 0xE51710
	// RVA: 0x13D478C Offset: 0x13D478C VA: 0x13D478C
	public List<int> get_staffCreationQueue() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51720 Offset: 0xE51720 VA: 0xE51720
	// RVA: 0x13D4794 Offset: 0x13D4794 VA: 0x13D4794
	public void set_staffCreationQueue(List<int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51730 Offset: 0xE51730 VA: 0xE51730
	// RVA: 0x13D479C Offset: 0x13D479C VA: 0x13D479C
	public List<TransferBid> get_g_stafftransferbids() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51740 Offset: 0xE51740 VA: 0xE51740
	// RVA: 0x13D47A4 Offset: 0x13D47A4 VA: 0x13D47A4
	public void set_g_stafftransferbids(List<TransferBid> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51750 Offset: 0xE51750 VA: 0xE51750
	// RVA: 0x13D47AC Offset: 0x13D47AC VA: 0x13D47AC
	public Dictionary<int, ArrayInt> get_g_staffdata_attributes() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51760 Offset: 0xE51760 VA: 0xE51760
	// RVA: 0x13D47B4 Offset: 0x13D47B4 VA: 0x13D47B4
	public void set_g_staffdata_attributes(Dictionary<int, ArrayInt> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51770 Offset: 0xE51770 VA: 0xE51770
	// RVA: 0x13D47BC Offset: 0x13D47BC VA: 0x13D47BC
	public Dictionary<int, double> get_g_playersExpectedGames() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51780 Offset: 0xE51780 VA: 0xE51780
	// RVA: 0x13D47C4 Offset: 0x13D47C4 VA: 0x13D47C4
	public void set_g_playersExpectedGames(Dictionary<int, double> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51790 Offset: 0xE51790 VA: 0xE51790
	// RVA: 0x13D47CC Offset: 0x13D47CC VA: 0x13D47CC
	public bool get_g_vipPackage() { }

	[CompilerGeneratedAttribute] // RVA: 0xE517A0 Offset: 0xE517A0 VA: 0xE517A0
	// RVA: 0x13D47D4 Offset: 0x13D47D4 VA: 0x13D47D4
	public void set_g_vipPackage(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE517B0 Offset: 0xE517B0 VA: 0xE517B0
	// RVA: 0x13D47E0 Offset: 0x13D47E0 VA: 0x13D47E0
	public string get_g_vipCountryCode() { }

	[CompilerGeneratedAttribute] // RVA: 0xE517C0 Offset: 0xE517C0 VA: 0xE517C0
	// RVA: 0x13D47E8 Offset: 0x13D47E8 VA: 0x13D47E8
	public void set_g_vipCountryCode(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE517D0 Offset: 0xE517D0 VA: 0xE517D0
	// RVA: 0x13D47F0 Offset: 0x13D47F0 VA: 0x13D47F0
	public int get_g_vip_respawnid() { }

	[CompilerGeneratedAttribute] // RVA: 0xE517E0 Offset: 0xE517E0 VA: 0xE517E0
	// RVA: 0x13D47F8 Offset: 0x13D47F8 VA: 0x13D47F8
	public void set_g_vip_respawnid(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE517F0 Offset: 0xE517F0 VA: 0xE517F0
	// RVA: 0x13D4800 Offset: 0x13D4800 VA: 0x13D4800
	public string get_g_vip_respawn_firstname() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51800 Offset: 0xE51800 VA: 0xE51800
	// RVA: 0x13D4808 Offset: 0x13D4808 VA: 0x13D4808
	public void set_g_vip_respawn_firstname(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51810 Offset: 0xE51810 VA: 0xE51810
	// RVA: 0x13D4810 Offset: 0x13D4810 VA: 0x13D4810
	public string get_g_vip_respawn_lastname() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51820 Offset: 0xE51820 VA: 0xE51820
	// RVA: 0x13D4818 Offset: 0x13D4818 VA: 0x13D4818
	public void set_g_vip_respawn_lastname(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51830 Offset: 0xE51830 VA: 0xE51830
	// RVA: 0x13D4820 Offset: 0x13D4820 VA: 0x13D4820
	private string get_googleServerAuthCode() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51840 Offset: 0xE51840 VA: 0xE51840
	// RVA: 0x13D4828 Offset: 0x13D4828 VA: 0x13D4828
	private void set_googleServerAuthCode(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51850 Offset: 0xE51850 VA: 0xE51850
	// RVA: 0x13D4830 Offset: 0x13D4830 VA: 0x13D4830
	public string get_iosCode() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51860 Offset: 0xE51860 VA: 0xE51860
	// RVA: 0x13D4838 Offset: 0x13D4838 VA: 0x13D4838
	public void set_iosCode(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51870 Offset: 0xE51870 VA: 0xE51870
	// RVA: 0x13D4840 Offset: 0x13D4840 VA: 0x13D4840
	private string get_steamCode() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51880 Offset: 0xE51880 VA: 0xE51880
	// RVA: 0x13D4848 Offset: 0x13D4848 VA: 0x13D4848
	private void set_steamCode(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51890 Offset: 0xE51890 VA: 0xE51890
	// RVA: 0x13D4850 Offset: 0x13D4850 VA: 0x13D4850
	private string get_facebookCode() { }

	[CompilerGeneratedAttribute] // RVA: 0xE518A0 Offset: 0xE518A0 VA: 0xE518A0
	// RVA: 0x13D4858 Offset: 0x13D4858 VA: 0x13D4858
	private void set_facebookCode(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE518B0 Offset: 0xE518B0 VA: 0xE518B0
	// RVA: 0x13D4860 Offset: 0x13D4860 VA: 0x13D4860
	private int get_platformType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE518C0 Offset: 0xE518C0 VA: 0xE518C0
	// RVA: 0x13D4868 Offset: 0x13D4868 VA: 0x13D4868
	private void set_platformType(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE518D0 Offset: 0xE518D0 VA: 0xE518D0
	// RVA: 0x13D4870 Offset: 0x13D4870 VA: 0x13D4870
	private string get_platformID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE518E0 Offset: 0xE518E0 VA: 0xE518E0
	// RVA: 0x13D4878 Offset: 0x13D4878 VA: 0x13D4878
	private void set_platformID(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE518F0 Offset: 0xE518F0 VA: 0xE518F0
	// RVA: 0x13D4880 Offset: 0x13D4880 VA: 0x13D4880
	private string get_steamId() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51900 Offset: 0xE51900 VA: 0xE51900
	// RVA: 0x13D4888 Offset: 0x13D4888 VA: 0x13D4888
	private void set_steamId(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51910 Offset: 0xE51910 VA: 0xE51910
	// RVA: 0x13D4890 Offset: 0x13D4890 VA: 0x13D4890
	private string get_facebookId() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51920 Offset: 0xE51920 VA: 0xE51920
	// RVA: 0x13D4898 Offset: 0x13D4898 VA: 0x13D4898
	private void set_facebookId(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51930 Offset: 0xE51930 VA: 0xE51930
	// RVA: 0x13D48A0 Offset: 0x13D48A0 VA: 0x13D48A0
	public PushNotifications get_pushNotifications() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51940 Offset: 0xE51940 VA: 0xE51940
	// RVA: 0x13D48A8 Offset: 0x13D48A8 VA: 0x13D48A8
	public void set_pushNotifications(PushNotifications value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51950 Offset: 0xE51950 VA: 0xE51950
	// RVA: 0x13D48B0 Offset: 0x13D48B0 VA: 0x13D48B0
	public string get_facebookName() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51960 Offset: 0xE51960 VA: 0xE51960
	// RVA: 0x13D48B8 Offset: 0x13D48B8 VA: 0x13D48B8
	public void set_facebookName(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51970 Offset: 0xE51970 VA: 0xE51970
	// RVA: 0x13D48C0 Offset: 0x13D48C0 VA: 0x13D48C0
	public float get_fbCurrencyOffset() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51980 Offset: 0xE51980 VA: 0xE51980
	// RVA: 0x13D48C8 Offset: 0x13D48C8 VA: 0x13D48C8
	public void set_fbCurrencyOffset(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51990 Offset: 0xE51990 VA: 0xE51990
	// RVA: 0x13D48D0 Offset: 0x13D48D0 VA: 0x13D48D0
	public float get_fbUsdExchange() { }

	[CompilerGeneratedAttribute] // RVA: 0xE519A0 Offset: 0xE519A0 VA: 0xE519A0
	// RVA: 0x13D48D8 Offset: 0x13D48D8 VA: 0x13D48D8
	public void set_fbUsdExchange(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE519B0 Offset: 0xE519B0 VA: 0xE519B0
	// RVA: 0x13D48E0 Offset: 0x13D48E0 VA: 0x13D48E0
	public float get_fbUsdExchangeInverse() { }

	[CompilerGeneratedAttribute] // RVA: 0xE519C0 Offset: 0xE519C0 VA: 0xE519C0
	// RVA: 0x13D48E8 Offset: 0x13D48E8 VA: 0x13D48E8
	public void set_fbUsdExchangeInverse(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE519D0 Offset: 0xE519D0 VA: 0xE519D0
	// RVA: 0x13D48F0 Offset: 0x13D48F0 VA: 0x13D48F0
	public string get_fbUserCurrency() { }

	[CompilerGeneratedAttribute] // RVA: 0xE519E0 Offset: 0xE519E0 VA: 0xE519E0
	// RVA: 0x13D48F8 Offset: 0x13D48F8 VA: 0x13D48F8
	public void set_fbUserCurrency(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE519F0 Offset: 0xE519F0 VA: 0xE519F0
	// RVA: 0x13D4900 Offset: 0x13D4900 VA: 0x13D4900
	public int get_matchAdvertType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51A00 Offset: 0xE51A00 VA: 0xE51A00
	// RVA: 0x13D4908 Offset: 0x13D4908 VA: 0x13D4908
	public void set_matchAdvertType(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51A10 Offset: 0xE51A10 VA: 0xE51A10
	// RVA: 0x13D4910 Offset: 0x13D4910 VA: 0x13D4910
	public int get_matchAdvertLength() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51A20 Offset: 0xE51A20 VA: 0xE51A20
	// RVA: 0x13D4918 Offset: 0x13D4918 VA: 0x13D4918
	public void set_matchAdvertLength(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51A30 Offset: 0xE51A30 VA: 0xE51A30
	// RVA: 0x13D4920 Offset: 0x13D4920 VA: 0x13D4920
	public int get_matchAdsToRequest() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51A40 Offset: 0xE51A40 VA: 0xE51A40
	// RVA: 0x13D4928 Offset: 0x13D4928 VA: 0x13D4928
	public void set_matchAdsToRequest(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51A50 Offset: 0xE51A50 VA: 0xE51A50
	// RVA: 0x13D4930 Offset: 0x13D4930 VA: 0x13D4930
	public string[] get_selfHostedAdvertURLs() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51A60 Offset: 0xE51A60 VA: 0xE51A60
	// RVA: 0x13D4938 Offset: 0x13D4938 VA: 0x13D4938
	public void set_selfHostedAdvertURLs(string[] value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51A70 Offset: 0xE51A70 VA: 0xE51A70
	// RVA: 0x13D4940 Offset: 0x13D4940 VA: 0x13D4940
	public int get_percentageOfMatchesToShowOurAds() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51A80 Offset: 0xE51A80 VA: 0xE51A80
	// RVA: 0x13D4948 Offset: 0x13D4948 VA: 0x13D4948
	public void set_percentageOfMatchesToShowOurAds(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51A90 Offset: 0xE51A90 VA: 0xE51A90
	// RVA: 0x13D4950 Offset: 0x13D4950 VA: 0x13D4950
	public string get_CustomerCountryCode() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51AA0 Offset: 0xE51AA0 VA: 0xE51AA0
	// RVA: 0x13D4958 Offset: 0x13D4958 VA: 0x13D4958
	public void set_CustomerCountryCode(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51AB0 Offset: 0xE51AB0 VA: 0xE51AB0
	// RVA: 0x13D4960 Offset: 0x13D4960 VA: 0x13D4960
	public string get_CustomerLang() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51AC0 Offset: 0xE51AC0 VA: 0xE51AC0
	// RVA: 0x13D4968 Offset: 0x13D4968 VA: 0x13D4968
	public void set_CustomerLang(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51AD0 Offset: 0xE51AD0 VA: 0xE51AD0
	// RVA: 0x13D4970 Offset: 0x13D4970 VA: 0x13D4970
	public PlayerRespawnProfile get_g_player_respawnprofile() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51AE0 Offset: 0xE51AE0 VA: 0xE51AE0
	// RVA: 0x13D4978 Offset: 0x13D4978 VA: 0x13D4978
	public void set_g_player_respawnprofile(PlayerRespawnProfile value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51AF0 Offset: 0xE51AF0 VA: 0xE51AF0
	// RVA: 0x13D4980 Offset: 0x13D4980 VA: 0x13D4980
	public List<EngineQuick_TmStats> get_g_eq_tmstats() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51B00 Offset: 0xE51B00 VA: 0xE51B00
	// RVA: 0x13D4988 Offset: 0x13D4988 VA: 0x13D4988
	public void set_g_eq_tmstats(List<EngineQuick_TmStats> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51B10 Offset: 0xE51B10 VA: 0xE51B10
	// RVA: 0x13D4990 Offset: 0x13D4990 VA: 0x13D4990
	public DateTime get_g_fixtureTime() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51B20 Offset: 0xE51B20 VA: 0xE51B20
	// RVA: 0x13D4998 Offset: 0x13D4998 VA: 0x13D4998
	public void set_g_fixtureTime(DateTime value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51B30 Offset: 0xE51B30 VA: 0xE51B30
	// RVA: 0x13D49A0 Offset: 0x13D49A0 VA: 0x13D49A0
	public int get_g_boardConfidencePercentage() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51B40 Offset: 0xE51B40 VA: 0xE51B40
	// RVA: 0x13D49A8 Offset: 0x13D49A8 VA: 0x13D49A8
	public void set_g_boardConfidencePercentage(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51B50 Offset: 0xE51B50 VA: 0xE51B50
	// RVA: 0x13D49B0 Offset: 0x13D49B0 VA: 0x13D49B0
	public ManagedClub[] get_managedClub() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51B60 Offset: 0xE51B60 VA: 0xE51B60
	// RVA: 0x13D49B8 Offset: 0x13D49B8 VA: 0x13D49B8
	public void set_managedClub(ManagedClub[] value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51B70 Offset: 0xE51B70 VA: 0xE51B70
	// RVA: 0x13D49C0 Offset: 0x13D49C0 VA: 0x13D49C0
	public ManagedClubProfile get_ManagedClubProfile() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51B80 Offset: 0xE51B80 VA: 0xE51B80
	// RVA: 0x13D49C8 Offset: 0x13D49C8 VA: 0x13D49C8
	public void set_ManagedClubProfile(ManagedClubProfile value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51B90 Offset: 0xE51B90 VA: 0xE51B90
	// RVA: 0x13D49D0 Offset: 0x13D49D0 VA: 0x13D49D0
	public short get_g_startClubID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51BA0 Offset: 0xE51BA0 VA: 0xE51BA0
	// RVA: 0x13D49D8 Offset: 0x13D49D8 VA: 0x13D49D8
	public void set_g_startClubID(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51BB0 Offset: 0xE51BB0 VA: 0xE51BB0
	// RVA: 0x13D49E0 Offset: 0x13D49E0 VA: 0x13D49E0
	public int get_g_startLeagueID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51BC0 Offset: 0xE51BC0 VA: 0xE51BC0
	// RVA: 0x13D49E8 Offset: 0x13D49E8 VA: 0x13D49E8
	public void set_g_startLeagueID(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51BD0 Offset: 0xE51BD0 VA: 0xE51BD0
	// RVA: 0x13D49F0 Offset: 0x13D49F0 VA: 0x13D49F0
	public int get_g_clubRating() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51BE0 Offset: 0xE51BE0 VA: 0xE51BE0
	// RVA: 0x13D49F8 Offset: 0x13D49F8 VA: 0x13D49F8
	public void set_g_clubRating(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51BF0 Offset: 0xE51BF0 VA: 0xE51BF0
	// RVA: 0x13D4A00 Offset: 0x13D4A00 VA: 0x13D4A00
	public static bool get_drawUnmanagedStadium() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51C00 Offset: 0xE51C00 VA: 0xE51C00
	// RVA: 0x13D4A68 Offset: 0x13D4A68 VA: 0x13D4A68
	public static void set_drawUnmanagedStadium(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51C10 Offset: 0xE51C10 VA: 0xE51C10
	// RVA: 0x13D4AD8 Offset: 0x13D4AD8 VA: 0x13D4AD8
	public bool get_matchReportVisible() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51C20 Offset: 0xE51C20 VA: 0xE51C20
	// RVA: 0x13D4AE0 Offset: 0x13D4AE0 VA: 0x13D4AE0
	public void set_matchReportVisible(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51C30 Offset: 0xE51C30 VA: 0xE51C30
	// RVA: 0x13D4AEC Offset: 0x13D4AEC VA: 0x13D4AEC
	public bool get_showLevelUpModalOnContinue() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51C40 Offset: 0xE51C40 VA: 0xE51C40
	// RVA: 0x13D4AF4 Offset: 0x13D4AF4 VA: 0x13D4AF4
	public void set_showLevelUpModalOnContinue(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51C50 Offset: 0xE51C50 VA: 0xE51C50
	// RVA: 0x13D4B00 Offset: 0x13D4B00 VA: 0x13D4B00
	public bool get_showRateAppModalOnContinue() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51C60 Offset: 0xE51C60 VA: 0xE51C60
	// RVA: 0x13D4B08 Offset: 0x13D4B08 VA: 0x13D4B08
	public void set_showRateAppModalOnContinue(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51C70 Offset: 0xE51C70 VA: 0xE51C70
	// RVA: 0x13D4B14 Offset: 0x13D4B14 VA: 0x13D4B14
	public bool get_showRewardModal() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51C80 Offset: 0xE51C80 VA: 0xE51C80
	// RVA: 0x13D4B1C Offset: 0x13D4B1C VA: 0x13D4B1C
	public void set_showRewardModal(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51C90 Offset: 0xE51C90 VA: 0xE51C90
	// RVA: 0x13D4B28 Offset: 0x13D4B28 VA: 0x13D4B28
	public bool get_alwaysAppStore() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51CA0 Offset: 0xE51CA0 VA: 0xE51CA0
	// RVA: 0x13D4B30 Offset: 0x13D4B30 VA: 0x13D4B30
	public void set_alwaysAppStore(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51CB0 Offset: 0xE51CB0 VA: 0xE51CB0
	// RVA: 0x13D4B3C Offset: 0x13D4B3C VA: 0x13D4B3C
	public bool get_maintenenceMode() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51CC0 Offset: 0xE51CC0 VA: 0xE51CC0
	// RVA: 0x13D4B44 Offset: 0x13D4B44 VA: 0x13D4B44
	public void set_maintenenceMode(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51CD0 Offset: 0xE51CD0 VA: 0xE51CD0
	// RVA: 0x13D4B50 Offset: 0x13D4B50 VA: 0x13D4B50
	public bool get_hasShownUpcomingMaintenence() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51CE0 Offset: 0xE51CE0 VA: 0xE51CE0
	// RVA: 0x13D4B58 Offset: 0x13D4B58 VA: 0x13D4B58
	public void set_hasShownUpcomingMaintenence(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51CF0 Offset: 0xE51CF0 VA: 0xE51CF0
	// RVA: 0x13D4B64 Offset: 0x13D4B64 VA: 0x13D4B64
	public bool get_usePremLogos() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51D00 Offset: 0xE51D00 VA: 0xE51D00
	// RVA: 0x13D4B6C Offset: 0x13D4B6C VA: 0x13D4B6C
	public void set_usePremLogos(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51D10 Offset: 0xE51D10 VA: 0xE51D10
	// RVA: 0x13D4B78 Offset: 0x13D4B78 VA: 0x13D4B78
	public bool get_EndOfSeasonScreen() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51D20 Offset: 0xE51D20 VA: 0xE51D20
	// RVA: 0x13D4B80 Offset: 0x13D4B80 VA: 0x13D4B80
	public void set_EndOfSeasonScreen(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51D30 Offset: 0xE51D30 VA: 0xE51D30
	// RVA: 0x13D4B8C Offset: 0x13D4B8C VA: 0x13D4B8C
	public JobApplicationManager get_jobApplicationManager() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51D40 Offset: 0xE51D40 VA: 0xE51D40
	// RVA: 0x13D4B94 Offset: 0x13D4B94 VA: 0x13D4B94
	public void set_jobApplicationManager(JobApplicationManager value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51D50 Offset: 0xE51D50 VA: 0xE51D50
	// RVA: 0x13D4B9C Offset: 0x13D4B9C VA: 0x13D4B9C
	public DateTime get_BalanceSheetTime() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51D60 Offset: 0xE51D60 VA: 0xE51D60
	// RVA: 0x13D4BA4 Offset: 0x13D4BA4 VA: 0x13D4BA4
	public void set_BalanceSheetTime(DateTime value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51D70 Offset: 0xE51D70 VA: 0xE51D70
	// RVA: 0x13D4BAC Offset: 0x13D4BAC VA: 0x13D4BAC
	public int get_NumUnreadSupportMsgs() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51D80 Offset: 0xE51D80 VA: 0xE51D80
	// RVA: 0x13D4BB4 Offset: 0x13D4BB4 VA: 0x13D4BB4
	public void set_NumUnreadSupportMsgs(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51D90 Offset: 0xE51D90 VA: 0xE51D90
	// RVA: 0x13D4BBC Offset: 0x13D4BBC VA: 0x13D4BBC
	public int get_infoDate() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51DA0 Offset: 0xE51DA0 VA: 0xE51DA0
	// RVA: 0x13D4BC4 Offset: 0x13D4BC4 VA: 0x13D4BC4
	public void set_infoDate(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51DB0 Offset: 0xE51DB0 VA: 0xE51DB0
	// RVA: 0x13D4BCC Offset: 0x13D4BCC VA: 0x13D4BCC
	public Game.PackState get_freePackState() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51DC0 Offset: 0xE51DC0 VA: 0xE51DC0
	// RVA: 0x13D4BD4 Offset: 0x13D4BD4 VA: 0x13D4BD4
	public void set_freePackState(Game.PackState value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51DD0 Offset: 0xE51DD0 VA: 0xE51DD0
	// RVA: 0x13D4BDC Offset: 0x13D4BDC VA: 0x13D4BDC
	public AchievementsTracker get_achievementsTracker() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51DE0 Offset: 0xE51DE0 VA: 0xE51DE0
	// RVA: 0x13D4BE4 Offset: 0x13D4BE4 VA: 0x13D4BE4
	public void set_achievementsTracker(AchievementsTracker value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51DF0 Offset: 0xE51DF0 VA: 0xE51DF0
	// RVA: 0x13D4BEC Offset: 0x13D4BEC VA: 0x13D4BEC
	public PlayerConcernsScheduler get_playerConcernsScheduler() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51E00 Offset: 0xE51E00 VA: 0xE51E00
	// RVA: 0x13D4BF4 Offset: 0x13D4BF4 VA: 0x13D4BF4
	public void set_playerConcernsScheduler(PlayerConcernsScheduler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51E10 Offset: 0xE51E10 VA: 0xE51E10
	// RVA: 0x13D4BFC Offset: 0x13D4BFC VA: 0x13D4BFC
	public MatchdayBoost get_matchdayBoost() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51E20 Offset: 0xE51E20 VA: 0xE51E20
	// RVA: 0x13D4C04 Offset: 0x13D4C04 VA: 0x13D4C04
	public void set_matchdayBoost(MatchdayBoost value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51E30 Offset: 0xE51E30 VA: 0xE51E30
	// RVA: 0x13D4C0C Offset: 0x13D4C0C VA: 0x13D4C0C
	public int get_ManagerPoints() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51E40 Offset: 0xE51E40 VA: 0xE51E40
	// RVA: 0x13D4C14 Offset: 0x13D4C14 VA: 0x13D4C14
	public void set_ManagerPoints(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51E50 Offset: 0xE51E50 VA: 0xE51E50
	// RVA: 0x13D4C1C Offset: 0x13D4C1C VA: 0x13D4C1C
	public static bool get_saveError() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51E60 Offset: 0xE51E60 VA: 0xE51E60
	// RVA: 0x13D4C84 Offset: 0x13D4C84 VA: 0x13D4C84
	public static void set_saveError(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51E70 Offset: 0xE51E70 VA: 0xE51E70
	// RVA: 0x13D4CF4 Offset: 0x13D4CF4 VA: 0x13D4CF4
	public static bool get_isOutOfMemoryError() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51E80 Offset: 0xE51E80 VA: 0xE51E80
	// RVA: 0x13D4D5C Offset: 0x13D4D5C VA: 0x13D4D5C
	public static void set_isOutOfMemoryError(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51E90 Offset: 0xE51E90 VA: 0xE51E90
	// RVA: 0x13D4DCC Offset: 0x13D4DCC VA: 0x13D4DCC
	public static string get_latestVersion() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51EA0 Offset: 0xE51EA0 VA: 0xE51EA0
	// RVA: 0x13D4E34 Offset: 0x13D4E34 VA: 0x13D4E34
	public static void set_latestVersion(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51EB0 Offset: 0xE51EB0 VA: 0xE51EB0
	// RVA: 0x13D4EA0 Offset: 0x13D4EA0 VA: 0x13D4EA0
	public static bool get_enableInHouseInterstitial() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51EC0 Offset: 0xE51EC0 VA: 0xE51EC0
	// RVA: 0x13D4F08 Offset: 0x13D4F08 VA: 0x13D4F08
	public static void set_enableInHouseInterstitial(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51ED0 Offset: 0xE51ED0 VA: 0xE51ED0
	// RVA: 0x13D4F78 Offset: 0x13D4F78 VA: 0x13D4F78
	public static bool get_SaveNextContinue() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51EE0 Offset: 0xE51EE0 VA: 0xE51EE0
	// RVA: 0x13D4FE0 Offset: 0x13D4FE0 VA: 0x13D4FE0
	public static void set_SaveNextContinue(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51EF0 Offset: 0xE51EF0 VA: 0xE51EF0
	// RVA: 0x13D5050 Offset: 0x13D5050 VA: 0x13D5050
	public static bool get_ShowOffineText() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51F00 Offset: 0xE51F00 VA: 0xE51F00
	// RVA: 0x13D50B8 Offset: 0x13D50B8 VA: 0x13D50B8
	public static void set_ShowOffineText(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51F10 Offset: 0xE51F10 VA: 0xE51F10
	// RVA: 0x13D5128 Offset: 0x13D5128 VA: 0x13D5128
	public static bool get_checkForAutoDownload() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51F20 Offset: 0xE51F20 VA: 0xE51F20
	// RVA: 0x13D5190 Offset: 0x13D5190 VA: 0x13D5190
	public static void set_checkForAutoDownload(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51F30 Offset: 0xE51F30 VA: 0xE51F30
	// RVA: 0x13D5200 Offset: 0x13D5200 VA: 0x13D5200
	public static bool get_isBackupAfterSwitchAccount() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51F40 Offset: 0xE51F40 VA: 0xE51F40
	// RVA: 0x13D5268 Offset: 0x13D5268 VA: 0x13D5268
	public static void set_isBackupAfterSwitchAccount(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51F50 Offset: 0xE51F50 VA: 0xE51F50
	// RVA: 0x13D52D8 Offset: 0x13D52D8 VA: 0x13D52D8
	public static string get_loginResultString() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51F60 Offset: 0xE51F60 VA: 0xE51F60
	// RVA: 0x13D5340 Offset: 0x13D5340 VA: 0x13D5340
	public static void set_loginResultString(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51F70 Offset: 0xE51F70 VA: 0xE51F70
	// RVA: 0x13D53AC Offset: 0x13D53AC VA: 0x13D53AC
	public bool get_hasSetSession() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51F80 Offset: 0xE51F80 VA: 0xE51F80
	// RVA: 0x13D53B4 Offset: 0x13D53B4 VA: 0x13D53B4
	public void set_hasSetSession(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51F90 Offset: 0xE51F90 VA: 0xE51F90
	// RVA: 0x13D53C0 Offset: 0x13D53C0 VA: 0x13D53C0
	public int get_NumGamesPlayedThisSave() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51FA0 Offset: 0xE51FA0 VA: 0xE51FA0
	// RVA: 0x13D53C8 Offset: 0x13D53C8 VA: 0x13D53C8
	public void set_NumGamesPlayedThisSave(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51FB0 Offset: 0xE51FB0 VA: 0xE51FB0
	// RVA: 0x13D53D0 Offset: 0x13D53D0 VA: 0x13D53D0
	public int get_NumSeasonsPlayedThisSave() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51FC0 Offset: 0xE51FC0 VA: 0xE51FC0
	// RVA: 0x13D53D8 Offset: 0x13D53D8 VA: 0x13D53D8
	public void set_NumSeasonsPlayedThisSave(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51FD0 Offset: 0xE51FD0 VA: 0xE51FD0
	// RVA: 0x13D53E0 Offset: 0x13D53E0 VA: 0x13D53E0
	public int get_NumTimesPromotedThisSave() { }

	[CompilerGeneratedAttribute] // RVA: 0xE51FE0 Offset: 0xE51FE0 VA: 0xE51FE0
	// RVA: 0x13D53E8 Offset: 0x13D53E8 VA: 0x13D53E8
	public void set_NumTimesPromotedThisSave(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE51FF0 Offset: 0xE51FF0 VA: 0xE51FF0
	// RVA: 0x13D53F0 Offset: 0x13D53F0 VA: 0x13D53F0
	public int get_NumTimesRelegatedThisSave() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52000 Offset: 0xE52000 VA: 0xE52000
	// RVA: 0x13D53F8 Offset: 0x13D53F8 VA: 0x13D53F8
	public void set_NumTimesRelegatedThisSave(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52010 Offset: 0xE52010 VA: 0xE52010
	// RVA: 0x13D5400 Offset: 0x13D5400 VA: 0x13D5400
	public int get_NumLeaguesWonThisSave() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52020 Offset: 0xE52020 VA: 0xE52020
	// RVA: 0x13D5408 Offset: 0x13D5408 VA: 0x13D5408
	public void set_NumLeaguesWonThisSave(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52030 Offset: 0xE52030 VA: 0xE52030
	// RVA: 0x13D5410 Offset: 0x13D5410 VA: 0x13D5410
	public int get_NumCupsWonThisSave() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52040 Offset: 0xE52040 VA: 0xE52040
	// RVA: 0x13D5418 Offset: 0x13D5418 VA: 0x13D5418
	public void set_NumCupsWonThisSave(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52050 Offset: 0xE52050 VA: 0xE52050
	// RVA: 0x13D5420 Offset: 0x13D5420 VA: 0x13D5420
	public string get_QuickSDKUsername() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52060 Offset: 0xE52060 VA: 0xE52060
	// RVA: 0x13D5428 Offset: 0x13D5428 VA: 0x13D5428
	public void set_QuickSDKUsername(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52070 Offset: 0xE52070 VA: 0xE52070
	// RVA: 0x13D5430 Offset: 0x13D5430 VA: 0x13D5430
	public string get_QuickSDKUid() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52080 Offset: 0xE52080 VA: 0xE52080
	// RVA: 0x13D5438 Offset: 0x13D5438 VA: 0x13D5438
	public void set_QuickSDKUid(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52090 Offset: 0xE52090 VA: 0xE52090
	// RVA: 0x13D5440 Offset: 0x13D5440 VA: 0x13D5440
	public string get_QuickSDKToken() { }

	[CompilerGeneratedAttribute] // RVA: 0xE520A0 Offset: 0xE520A0 VA: 0xE520A0
	// RVA: 0x13D5448 Offset: 0x13D5448 VA: 0x13D5448
	public void set_QuickSDKToken(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE520B0 Offset: 0xE520B0 VA: 0xE520B0
	// RVA: 0x13D5450 Offset: 0x13D5450 VA: 0x13D5450
	public int get_ManagerLevel() { }

	[CompilerGeneratedAttribute] // RVA: 0xE520C0 Offset: 0xE520C0 VA: 0xE520C0
	// RVA: 0x13D5458 Offset: 0x13D5458 VA: 0x13D5458
	public void set_ManagerLevel(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE520D0 Offset: 0xE520D0 VA: 0xE520D0
	// RVA: 0x13D5460 Offset: 0x13D5460 VA: 0x13D5460
	private int get_clubPoints() { }

	[CompilerGeneratedAttribute] // RVA: 0xE520E0 Offset: 0xE520E0 VA: 0xE520E0
	// RVA: 0x13D5468 Offset: 0x13D5468 VA: 0x13D5468
	private void set_clubPoints(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE520F0 Offset: 0xE520F0 VA: 0xE520F0
	// RVA: 0x13D5470 Offset: 0x13D5470 VA: 0x13D5470
	public static SFOnlineUser get_sfUser() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52100 Offset: 0xE52100 VA: 0xE52100
	// RVA: 0x13D54D8 Offset: 0x13D54D8 VA: 0x13D54D8
	public static void set_sfUser(SFOnlineUser value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52110 Offset: 0xE52110 VA: 0xE52110
	// RVA: 0x13D5544 Offset: 0x13D5544 VA: 0x13D5544
	public bool get_restartAppOneSDK() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52120 Offset: 0xE52120 VA: 0xE52120
	// RVA: 0x13D554C Offset: 0x13D554C VA: 0x13D554C
	public void set_restartAppOneSDK(bool value) { }

	// RVA: 0x13D5558 Offset: 0x13D5558 VA: 0x13D5558
	public ManagedClub get_CurrentManagedClub() { }

	// RVA: 0x13D55F8 Offset: 0x13D55F8 VA: 0x13D55F8
	public short get_CurrentManagedClubId() { }

	// RVA: 0x13D56A0 Offset: 0x13D56A0 VA: 0x13D56A0
	public int get_ClubPoints() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52130 Offset: 0xE52130 VA: 0xE52130
	// RVA: 0x13D56A8 Offset: 0x13D56A8 VA: 0x13D56A8
	public ShopPricesData get_shopPricesData() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52140 Offset: 0xE52140 VA: 0xE52140
	// RVA: 0x13D56B0 Offset: 0x13D56B0 VA: 0x13D56B0
	public void set_shopPricesData(ShopPricesData value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52150 Offset: 0xE52150 VA: 0xE52150
	// RVA: 0x13D56B8 Offset: 0x13D56B8 VA: 0x13D56B8
	public FacebookRewardData get_freePackData() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52160 Offset: 0xE52160 VA: 0xE52160
	// RVA: 0x13D56C0 Offset: 0x13D56C0 VA: 0x13D56C0
	public void set_freePackData(FacebookRewardData value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52170 Offset: 0xE52170 VA: 0xE52170
	// RVA: 0x13D56C8 Offset: 0x13D56C8 VA: 0x13D56C8
	public FacebookInviteData get_inviteData() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52180 Offset: 0xE52180 VA: 0xE52180
	// RVA: 0x13D56D0 Offset: 0x13D56D0 VA: 0x13D56D0
	public void set_inviteData(FacebookInviteData value) { }

	// RVA: 0x13D56D8 Offset: 0x13D56D8 VA: 0x13D56D8
	public void isFacebookConnectFreePackAvailable() { }

	// RVA: 0x13D56F4 Offset: 0x13D56F4 VA: 0x13D56F4
	public void SetFacebookFreePackUnlocked() { }

	// RVA: 0x13D5724 Offset: 0x13D5724 VA: 0x13D5724
	public void SetFacebookConnectFreePackClaimed() { }

	// RVA: 0x13D5764 Offset: 0x13D5764 VA: 0x13D5764
	public bool HasEverConnectedFacebook() { }

	// RVA: 0x13D5780 Offset: 0x13D5780 VA: 0x13D5780
	public void SetConnectedFacebook() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52190 Offset: 0xE52190 VA: 0xE52190
	// RVA: 0x13D5820 Offset: 0x13D5820 VA: 0x13D5820
	private string get_wanCMSLoginSign() { }

	[CompilerGeneratedAttribute] // RVA: 0xE521A0 Offset: 0xE521A0 VA: 0xE521A0
	// RVA: 0x13D5828 Offset: 0x13D5828 VA: 0x13D5828
	private void set_wanCMSLoginSign(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE521B0 Offset: 0xE521B0 VA: 0xE521B0
	// RVA: 0x13D5830 Offset: 0x13D5830 VA: 0x13D5830
	private string get_wanCMSLogintime() { }

	[CompilerGeneratedAttribute] // RVA: 0xE521C0 Offset: 0xE521C0 VA: 0xE521C0
	// RVA: 0x13D5838 Offset: 0x13D5838 VA: 0x13D5838
	private void set_wanCMSLogintime(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE521D0 Offset: 0xE521D0 VA: 0xE521D0
	// RVA: 0x13D5840 Offset: 0x13D5840 VA: 0x13D5840
	private string get_tencentUsername() { }

	[CompilerGeneratedAttribute] // RVA: 0xE521E0 Offset: 0xE521E0 VA: 0xE521E0
	// RVA: 0x13D5848 Offset: 0x13D5848 VA: 0x13D5848
	private void set_tencentUsername(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE521F0 Offset: 0xE521F0 VA: 0xE521F0
	// RVA: 0x13D5850 Offset: 0x13D5850 VA: 0x13D5850
	private string get_tencentToken() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52200 Offset: 0xE52200 VA: 0xE52200
	// RVA: 0x13D5858 Offset: 0x13D5858 VA: 0x13D5858
	private void set_tencentToken(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52210 Offset: 0xE52210 VA: 0xE52210
	// RVA: 0x13D5860 Offset: 0x13D5860 VA: 0x13D5860
	private string get_tencentUserid() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52220 Offset: 0xE52220 VA: 0xE52220
	// RVA: 0x13D5868 Offset: 0x13D5868 VA: 0x13D5868
	private void set_tencentUserid(string value) { }

	// RVA: 0x13D5870 Offset: 0x13D5870 VA: 0x13D5870
	public void AddVIP(GameObject source) { }

	// RVA: 0x13D5A3C Offset: 0x13D5A3C VA: 0x13D5A3C
	public static string get_GameName() { }

	// RVA: 0x13D5A84 Offset: 0x13D5A84 VA: 0x13D5A84
	public void Start() { }

	// RVA: 0x13D5B40 Offset: 0x13D5B40 VA: 0x13D5B40
	public void GameStart() { }

	// RVA: 0x13D5E30 Offset: 0x13D5E30 VA: 0x13D5E30
	public void InitGame() { }

	// RVA: 0x13D694C Offset: 0x13D694C VA: 0x13D694C
	public void StartGameServerLogicUpdate() { }

	[IteratorStateMachineAttribute] // RVA: 0xE52230 Offset: 0xE52230 VA: 0xE52230
	// RVA: 0x13D70DC Offset: 0x13D70DC VA: 0x13D70DC
	private IEnumerator delayedShowMaintenenceModal() { }

	[IteratorStateMachineAttribute] // RVA: 0xE52294 Offset: 0xE52294 VA: 0xE52294
	// RVA: 0x13D6F64 Offset: 0x13D6F64 VA: 0x13D6F64
	public IEnumerator UnloadUnusedAssets() { }

	// RVA: 0x13D713C Offset: 0x13D713C VA: 0x13D713C
	public AwardsContainerList Goal50Awards(string seasonid) { }

	// RVA: 0x13D71CC Offset: 0x13D71CC VA: 0x13D71CC
	public AwardsContainerList NxGnU19Awards(string seasonid) { }

	// RVA: 0x13D725C Offset: 0x13D725C VA: 0x13D725C
	public AwardsContainer GetLeagueSeasonAward(AwardType awardType, string seasonId, int leagueDataId) { }

	// RVA: 0x13D6FC4 Offset: 0x13D6FC4 VA: 0x13D6FC4
	private void CheckForTicketPriceError() { }

	[IteratorStateMachineAttribute] // RVA: 0xE522F8 Offset: 0xE522F8 VA: 0xE522F8
	// RVA: 0x13D742C Offset: 0x13D742C VA: 0x13D742C
	private IEnumerator WaitForInitialResponse() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5235C Offset: 0xE5235C VA: 0xE5235C
	// RVA: 0x13D749C Offset: 0x13D749C VA: 0x13D749C
	private IEnumerator WaitAndShowChangeNameModal(float waitTime, bool startGame) { }

	[IteratorStateMachineAttribute] // RVA: 0xE523C0 Offset: 0xE523C0 VA: 0xE523C0
	// RVA: 0x13D6EEC Offset: 0x13D6EEC VA: 0x13D6EEC
	private IEnumerator WaitAndShowTermsModal(float waitTime) { }

	[IteratorStateMachineAttribute] // RVA: 0xE52424 Offset: 0xE52424 VA: 0xE52424
	// RVA: 0x13D7510 Offset: 0x13D7510 VA: 0x13D7510
	private IEnumerator WaitAndShowChinaAndroidStartModal(float waitTime) { }

	// RVA: 0x13D7588 Offset: 0x13D7588 VA: 0x13D7588
	public void InitialiseInAppPurchasing() { }

	// RVA: 0x13D7604 Offset: 0x13D7604 VA: 0x13D7604
	public void UnityToAndroid(string functionName) { }

	// RVA: 0x13D773C Offset: 0x13D773C VA: 0x13D773C
	public void UnityToAndroid(string functionName, string jsonParameter) { }

	// RVA: 0x13D784C Offset: 0x13D784C VA: 0x13D784C
	public bool IsNewUser() { }

	// RVA: 0x13D78BC Offset: 0x13D78BC VA: 0x13D78BC
	public bool get_IsGermanUser() { }

	// RVA: 0x13D7910 Offset: 0x13D7910 VA: 0x13D7910
	public void StartBackendSyncCallback(UnityWebRequest response) { }

	// RVA: 0x13D7B68 Offset: 0x13D7B68 VA: 0x13D7B68
	public void BetaIssuesCallback(WWW response) { }

	// RVA: 0x13D7E90 Offset: 0x13D7E90 VA: 0x13D7E90
	public void doOnesdkExit() { }

	// RVA: 0x13D7E94 Offset: 0x13D7E94 VA: 0x13D7E94
	private void doOnesdkLogin() { }

	// RVA: 0x13D7E98 Offset: 0x13D7E98 VA: 0x13D7E98
	public void doOnesdkLogout() { }

	// RVA: 0x13D7E9C Offset: 0x13D7E9C VA: 0x13D7E9C
	public void setOnesdknRoleData(int customerID, string userName, int balance, string clanName) { }

	// RVA: 0x13D7F00 Offset: 0x13D7F00 VA: 0x13D7F00
	public void onesdkCharge(string code) { }

	// RVA: 0x13D7F04 Offset: 0x13D7F04 VA: 0x13D7F04
	private void onesdkPaymentCallback(string result) { }

	// RVA: 0x13D7F08 Offset: 0x13D7F08 VA: 0x13D7F08
	private void ExitResult(string result) { }

	// RVA: 0x13D7F0C Offset: 0x13D7F0C VA: 0x13D7F0C
	private void LoginResult(string result) { }

	// RVA: 0x13D82BC Offset: 0x13D82BC VA: 0x13D82BC
	public void LoginResultAction() { }

	// RVA: 0x13D82C0 Offset: 0x13D82C0 VA: 0x13D82C0
	public void ProcessQuickSDKLogin(string username, string uid, string token) { }

	// RVA: 0x13D82C4 Offset: 0x13D82C4 VA: 0x13D82C4
	public void CreateQuickSDKRole(int customerId, string username, int balance, string partyName) { }

	// RVA: 0x13D82C8 Offset: 0x13D82C8 VA: 0x13D82C8
	public void ResetOnesSDKApp() { }

	[IteratorStateMachineAttribute] // RVA: 0xE52488 Offset: 0xE52488 VA: 0xE52488
	// RVA: 0x13D85F8 Offset: 0x13D85F8 VA: 0x13D85F8
	private IEnumerator ChangeScene(string sceneName) { }

	// RVA: 0x13D8470 Offset: 0x13D8470 VA: 0x13D8470
	public void RestartApp() { }

	[IteratorStateMachineAttribute] // RVA: 0xE524EC Offset: 0xE524EC VA: 0xE524EC
	// RVA: 0x13D8694 Offset: 0x13D8694 VA: 0x13D8694
	private IEnumerator LoadBackToMainScene() { }

	// RVA: 0x13D86F4 Offset: 0x13D86F4 VA: 0x13D86F4
	public void WanCMSLogin() { }

	// RVA: 0x13D873C Offset: 0x13D873C VA: 0x13D873C
	public void WanCMSLoginFail(string failResult) { }

	// RVA: 0x13D87DC Offset: 0x13D87DC VA: 0x13D87DC
	public float GetShopPriceData(string id) { }

	// RVA: 0x13D8C64 Offset: 0x13D8C64 VA: 0x13D8C64
	public string GetShopItemName(string id, int price = 0) { }

	// RVA: 0x13D9040 Offset: 0x13D9040 VA: 0x13D9040
	public void WanCMSPaymentInitAndroid(string code) { }

	// RVA: 0x13D90A4 Offset: 0x13D90A4 VA: 0x13D90A4
	public void WanCMSPaymentInit(string name) { }

	// RVA: 0x13D9310 Offset: 0x13D9310 VA: 0x13D9310
	public void Awake() { }

	// RVA: 0x13D9530 Offset: 0x13D9530 VA: 0x13D9530
	public static Game GetInstance() { }

	// RVA: 0x13DA2C8 Offset: 0x13DA2C8 VA: 0x13DA2C8
	public bool IsStartingNewSavesBlocked() { }

	// RVA: 0x13DA2D4 Offset: 0x13DA2D4 VA: 0x13DA2D4
	public bool IsLoadingSavesBlocked() { }

	// RVA: 0x13DA2E0 Offset: 0x13DA2E0 VA: 0x13DA2E0
	public IEnumerator Init(short managedClubID) { }

	[IteratorStateMachineAttribute] // RVA: 0xE52550 Offset: 0xE52550 VA: 0xE52550
	// RVA: 0x13DA2EC Offset: 0x13DA2EC VA: 0x13DA2EC
	public IEnumerator Init(short managedClubId, int seed, bool gameLoading) { }

	// RVA: 0x13DA3B4 Offset: 0x13DA3B4 VA: 0x13DA3B4
	private void createStartGameScoutReports() { }

	// RVA: 0x13DA75C Offset: 0x13DA75C VA: 0x13DA75C
	private void InitialiseTrackingVariables() { }

	// RVA: 0x13DA774 Offset: 0x13DA774 VA: 0x13DA774
	private void TrackNewGameEvent(short managedClubId) { }

	// RVA: 0x13DACF4 Offset: 0x13DACF4 VA: 0x13DACF4
	private void InitRGYBCodes() { }

	// RVA: 0x13DAD68 Offset: 0x13DAD68 VA: 0x13DAD68
	public void TakeJobOffer(short managedClubDataId, short oldClubID) { }

	// RVA: 0x13DB4A4 Offset: 0x13DB4A4 VA: 0x13DB4A4
	public static void MoveManager(int managerID, short clubID) { }

	// RVA: 0x13DB800 Offset: 0x13DB800 VA: 0x13DB800
	public static bool Validator(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { }

	// RVA: 0x13DB808 Offset: 0x13DB808 VA: 0x13DB808
	private void ClearStaticData() { }

	// RVA: 0x13DBA00 Offset: 0x13DBA00 VA: 0x13DBA00
	public bool ProcessManagerSacking() { }

	// RVA: 0x13DBBB4 Offset: 0x13DBBB4 VA: 0x13DBBB4
	public int CalculateBoardExpectations(DateTime thedate) { }

	// RVA: 0x13DBEE0 Offset: 0x13DBEE0 VA: 0x13DBEE0
	public static ManagedClub GetCurrentUserClub(int currUser) { }

	// RVA: 0x13D7308 Offset: 0x13D7308 VA: 0x13D7308
	public static short GetCurrentUserClubID() { }

	// RVA: 0x13DC07C Offset: 0x13DC07C VA: 0x13DC07C
	public static int GetCurrentUserClubAssociation() { }

	// RVA: 0x13DC190 Offset: 0x13DC190 VA: 0x13DC190
	public List<int> GetAllContinents() { }

	// RVA: 0x13DC230 Offset: 0x13DC230 VA: 0x13DC230
	public List<int> GetCountriesFromContinent(int continentid) { }

	// RVA: 0x13DC868 Offset: 0x13DC868 VA: 0x13DC868
	public void ScheduleMessage(object[] msgTypeAndParams, DateTime date) { }

	// RVA: 0x13DCBFC Offset: 0x13DCBFC VA: 0x13DCBFC
	public List<FirstFixtureDetails> GetImportantFixtures(int clubid) { }

	// RVA: 0x13DCE78 Offset: 0x13DCE78 VA: 0x13DCE78
	public List<FirstFixtureDetails> GetFriendlyFixtures(int clubID) { }

	// RVA: 0x13DD0C8 Offset: 0x13DD0C8 VA: 0x13DD0C8
	public List<int> getLeagueIDsForAssoc(int associd) { }

	// RVA: 0x13DD230 Offset: 0x13DD230 VA: 0x13DD230
	public void sendScheduledMessages() { }

	// RVA: 0x13DD6CC Offset: 0x13DD6CC VA: 0x13DD6CC
	public void sendUserProgressMessage() { }

	// RVA: 0x13DD8C0 Offset: 0x13DD8C0 VA: 0x13DD8C0
	public void BringSeasonsUpToDate() { }

	// RVA: 0x13DDFE0 Offset: 0x13DDFE0 VA: 0x13DDFE0
	private void TrackSeasonCompleteEvent() { }

	// RVA: 0x13D3F08 Offset: 0x13D3F08 VA: 0x13D3F08
	public void ProcessMonthsRetirementsAndRespawns(int currentMonth) { }

	// RVA: 0x13DEECC Offset: 0x13DEECC VA: 0x13DEECC
	public List<NextFixtureInfo> GetNextThisWeeksFixtures(short clubid, Nullable<int> comptype) { }

	// RVA: 0x13DF33C Offset: 0x13DF33C VA: 0x13DF33C
	public List<NextFixtureInfo> GetNextFixtureMultiple(int amount, short clubid) { }

	// RVA: 0x13DF344 Offset: 0x13DF344 VA: 0x13DF344
	public List<NextFixtureInfo> GetNextFixtureMultiple(int amount, short clubid, Nullable<int> comptype) { }

	// RVA: 0x13DF67C Offset: 0x13DF67C VA: 0x13DF67C
	public NextFixtureInfo GetNextFixture(short clubid, Nullable<int> comptype) { }

	// RVA: 0x13DF960 Offset: 0x13DF960 VA: 0x13DF960
	public NextFixtureInfo GetLastFixture(short clubid, Nullable<int> comptype) { }

	// RVA: 0x13DFC40 Offset: 0x13DFC40 VA: 0x13DFC40
	public void SetStartDate(int LeagueDataID) { }

	// RVA: 0x13DE92C Offset: 0x13DE92C VA: 0x13DE92C
	public static void ReInitialiseCups(List<int> assocsToInitialise) { }

	// RVA: 0x13DE244 Offset: 0x13DE244 VA: 0x13DE244
	public static bool ReInitialiseContinentalCompetitions(DateTime currentdate, int currentMonth) { }

	// RVA: 0x13DFDC4 Offset: 0x13DFDC4 VA: 0x13DFDC4
	private static void _DebugMatchDayMoraleChange(int playerId, bool isAvailable, int moraleChange, bool isTopPlayer, bool isBigMatch, Constants.MatchOutcome outcome, int performance, int matchEventMorale) { }

	// RVA: 0x13E026C Offset: 0x13E026C VA: 0x13E026C
	public static Fixture ClubHasUnplayedMatchToday(int clubid) { }

	// RVA: 0x13E02E8 Offset: 0x13E02E8 VA: 0x13E02E8
	public static Fixture ClubHasUnplayedMatchOnDate(int clubid, DateTime thedate) { }

	// RVA: 0x13E05A8 Offset: 0x13E05A8 VA: 0x13E05A8
	public static Fixture AssociationHasUnplayedMatchToday(DateTime thedate) { }

	// RVA: 0x13E07C8 Offset: 0x13E07C8 VA: 0x13E07C8
	public static bool AssociationHasUnplayedMatch(int associd) { }

	// RVA: 0x13E0860 Offset: 0x13E0860 VA: 0x13E0860
	public static bool AssociationHasUnplayedMatch(int associd, DateTime thedate) { }

	// RVA: 0x13E08D8 Offset: 0x13E08D8 VA: 0x13E08D8
	public static bool AssociationHasUnplayedMatch(int associd, DateTime thedate, Nullable<bool> includeContinentalComps) { }

	// RVA: 0x13E0B30 Offset: 0x13E0B30 VA: 0x13E0B30
	public DateTime getLastLoanDate(int id) { }

	// RVA: 0x13E0BF4 Offset: 0x13E0BF4 VA: 0x13E0BF4
	private List<int> calculatePointsForManagerAward(int club1Rating, int club2Rating, int club1Score, int club2Score) { }

	// RVA: 0x13E0D34 Offset: 0x13E0D34 VA: 0x13E0D34
	private DateTime getTeamAwardMinDate(bool isSeason) { }

	// RVA: 0x13E0E20 Offset: 0x13E0E20 VA: 0x13E0E20
	public Color getColourForText(float Value) { }

	// RVA: 0x13E0EB0 Offset: 0x13E0EB0 VA: 0x13E0EB0
	public Color getColourForFitnessText(float Value) { }

	// RVA: 0x13E0FAC Offset: 0x13E0FAC VA: 0x13E0FAC
	public double getIncome() { }

	// RVA: 0x13E10E8 Offset: 0x13E10E8 VA: 0x13E10E8
	public double getWeekIncome() { }

	// RVA: 0x13E11D0 Offset: 0x13E11D0 VA: 0x13E11D0
	public void SetClubPoints(int points) { }

	[IteratorStateMachineAttribute] // RVA: 0xE525B4 Offset: 0xE525B4 VA: 0xE525B4
	// RVA: 0x13E11D8 Offset: 0x13E11D8 VA: 0x13E11D8
	private IEnumerator ShowXPToastAfterMatch(ManagerPointAward award) { }

	// RVA: 0x13E1248 Offset: 0x13E1248 VA: 0x13E1248
	public float GetCashAmount(long cashAmount) { }

	// RVA: 0x13E1460 Offset: 0x13E1460 VA: 0x13E1460
	public void ResumeGameAfterMatch() { }

	// RVA: 0x13E172C Offset: 0x13E172C VA: 0x13E172C
	private void TrackMatchCompleteEvent() { }

	[IteratorStateMachineAttribute] // RVA: 0xE52618 Offset: 0xE52618 VA: 0xE52618
	// RVA: 0x13E1A20 Offset: 0x13E1A20 VA: 0x13E1A20
	public IEnumerator setupScreenAftermatch() { }

	// RVA: 0x13E1A90 Offset: 0x13E1A90 VA: 0x13E1A90
	public int playerDataIDToIndex(int playerDataID) { }

	// RVA: 0x13E1C14 Offset: 0x13E1C14 VA: 0x13E1C14
	public void SquadHealthCheck() { }

	// RVA: 0x13E2234 Offset: 0x13E2234 VA: 0x13E2234
	public void SeasonLogHealthCheck() { }

	// RVA: 0x13E2418 Offset: 0x13E2418 VA: 0x13E2418
	public static void CheckManagedClubPlayers() { }

	// RVA: 0x13D6948 Offset: 0x13D6948 VA: 0x13D6948
	public static void LogConsole(string log) { }

	// RVA: 0x13E2698 Offset: 0x13E2698 VA: 0x13E2698
	public static void LogEvent(eNotifyableEvent WhichEvent) { }

	// RVA: 0x13E28F4 Offset: 0x13E28F4 VA: 0x13E28F4
	public void trackPlayerTransfer(int playerID, short clubToID, short clubFromID, int value, short managedClubId) { }

	// RVA: 0x13E2FC0 Offset: 0x13E2FC0 VA: 0x13E2FC0
	public static bool CanHaveSpecialOffer() { }

	// RVA: 0x13D9628 Offset: 0x13D9628 VA: 0x13D9628
	public void .ctor() { }

	// RVA: 0x13E30D0 Offset: 0x13E30D0 VA: 0x13E30D0
	private static void .cctor() { }
}

// Namespace: 
