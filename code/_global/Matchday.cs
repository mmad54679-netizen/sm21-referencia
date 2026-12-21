// namespace: (global)
// kind: class
// source: dump.cs lines 484028-484102

public class Matchday // TypeDefIndex: 9421
{
	// Methods

	// RVA: 0x135C1B0 Offset: 0x135C1B0 VA: 0x135C1B0
	public static bool BuildUpProcess() { }

	// RVA: 0x135C29C Offset: 0x135C29C VA: 0x135C29C
	private static void CreatePreviewMatchMessageIfMatchToday() { }

	// RVA: 0x135C3D0 Offset: 0x135C3D0 VA: 0x135C3D0
	private static void CreatePreviewMatchMessage(Fixture nextFix) { }

	// RVA: 0x135C544 Offset: 0x135C544 VA: 0x135C544
	public static bool Process() { }

	// RVA: 0x135E690 Offset: 0x135E690 VA: 0x135E690
	private static void SetLiveScoreDataForMatchDay(Fixture fixture) { }

	// RVA: 0x135F590 Offset: 0x135F590 VA: 0x135F590
	public static void RunMissedFixtures() { }

	// RVA: 0x135FEBC Offset: 0x135FEBC VA: 0x135FEBC
	public static LiveTableOutput AddLiveTableRow(LiveTable row) { }

	// RVA: 0x135FF9C Offset: 0x135FF9C VA: 0x135FF9C
	public static LiveTable SetUpLiveTable(bool groupStages = True) { }

	// RVA: 0x1360538 Offset: 0x1360538 VA: 0x1360538
	public static LiveTable SetUpLiveTable() { }

	// RVA: 0x13607E4 Offset: 0x13607E4 VA: 0x13607E4
	public static LiveScoresOutput AddEvent(LiveScores Event) { }

	// RVA: 0x13608D0 Offset: 0x13608D0 VA: 0x13608D0
	public static LiveScores SetTodaysFixturesLiveScores(Fixture fixture, Fixture playerNextfixture) { }

	// RVA: 0x1360F80 Offset: 0x1360F80 VA: 0x1360F80
	private static void addToLiveScores(LiveScoresOutput item) { }

	// RVA: 0x136100C Offset: 0x136100C VA: 0x136100C
	private static void addToAllGames(LiveScoresOutput item) { }

	// RVA: 0x135F91C Offset: 0x135F91C VA: 0x135F91C
	private static void ScheduleNextMatchReminders() { }

	// RVA: 0x135E8D0 Offset: 0x135E8D0 VA: 0x135E8D0
	public static void ProcessAfterMatchDay() { }

	// RVA: 0x1361284 Offset: 0x1361284 VA: 0x1361284
	public static int EncodeWinningAndUnbeatenStreak(int winning, int unbeaten, int cleansheet) { }

	// RVA: 0x1361294 Offset: 0x1361294 VA: 0x1361294
	public static int[] DecodeWinningStreakAndUnbeatenStreak(int encodedUnbeatenWinStreak) { }

	// RVA: 0x1361098 Offset: 0x1361098 VA: 0x1361098
	private static void UpdateManagerProfile(short usersClubID, short oppClubID, Matchday.MatchResult result, bool canLevelUp = False) { }

	// RVA: 0x136132C Offset: 0x136132C VA: 0x136132C
	public static void AddFixtureClubMessages(Fixture fixture, DateTime fixturetime) { }

	// RVA: 0x135DCE8 Offset: 0x135DCE8 VA: 0x135DCE8
	public static Matchday.TacticsValid ValidateTactics() { }

	// RVA: 0x135FAEC Offset: 0x135FAEC VA: 0x135FAEC
	public static void CheckManagedPlayerAvailability(NextFixtureInfo nextFix) { }

	// RVA: 0x13616A0 Offset: 0x13616A0 VA: 0x13616A0
	public static string GetMatchOutcome(int homeScore, int awayScore, int homePenScore, int awayPenScore, int homeAway) { }

	// RVA: 0x13617A8 Offset: 0x13617A8 VA: 0x13617A8
	public void .ctor() { }
}

// Namespace: 
