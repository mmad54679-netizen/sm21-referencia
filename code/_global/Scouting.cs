// namespace: (global)
// kind: class
// source: dump.cs lines 469797-469927

public class Scouting // TypeDefIndex: 9115
{
	// Methods

	// RVA: 0x105C558 Offset: 0x105C558 VA: 0x105C558
	public static void Init() { }

	// RVA: 0x105C5B8 Offset: 0x105C5B8 VA: 0x105C5B8
	public static void RefreshScouts() { }

	// RVA: 0x105C6AC Offset: 0x105C6AC VA: 0x105C6AC
	public static void ResetScouts(bool changeAllScouts = True) { }

	// RVA: 0x105CAA4 Offset: 0x105CAA4 VA: 0x105CAA4
	public static ScoutSearch GetScoutSearchById(string id) { }

	// RVA: 0x105CBF8 Offset: 0x105CBF8 VA: 0x105CBF8
	public static int GetAvailableScoutId() { }

	// RVA: 0x105CD44 Offset: 0x105CD44 VA: 0x105CD44
	public static int GetAvailableScoutAmounts() { }

	// RVA: 0x105CE50 Offset: 0x105CE50 VA: 0x105CE50
	public static List<int> GetAvailableSearchNations() { }

	// RVA: 0x105D068 Offset: 0x105D068 VA: 0x105D068
	public static bool CreateScoutCountryReport(int scoutId, ScoutingOptions options) { }

	// RVA: 0x105D1A4 Offset: 0x105D1A4 VA: 0x105D1A4
	public static bool CreateScoutLeagueReport(int scoutId, ScoutingOptions options) { }

	// RVA: 0x105D2E0 Offset: 0x105D2E0 VA: 0x105D2E0
	public static bool CreateScoutClubReport(int scoutId, ScoutingOptions options) { }

	// RVA: 0x105D41C Offset: 0x105D41C VA: 0x105D41C
	public static bool CreateScoutPlayerReport(int playerId) { }

	// RVA: 0x105D648 Offset: 0x105D648 VA: 0x105D648
	public static void RecallScout(int scoutId) { }

	// RVA: 0x105D7E0 Offset: 0x105D7E0 VA: 0x105D7E0
	public static int GetInstantReportCost() { }

	// RVA: 0x105D7E8 Offset: 0x105D7E8 VA: 0x105D7E8
	public static void BuyFinishReport(string reportId, int showPlayerModal = 0) { }

	// RVA: 0x105DEBC Offset: 0x105DEBC VA: 0x105DEBC
	public static void HandleBuyFinishReportError(string reportId) { }

	// RVA: 0x105DF3C Offset: 0x105DF3C VA: 0x105DF3C
	public static void BuyFinishReportCallback(UnityWebRequest response) { }

	// RVA: 0x105DD2C Offset: 0x105DD2C VA: 0x105DD2C
	private static void ShowNotEnoughCredits() { }

	// RVA: 0x105E280 Offset: 0x105E280 VA: 0x105E280
	public static ScoutSearchPlayer FindPlayerReportWithinScoutReports(int playerId) { }

	// RVA: 0x105E408 Offset: 0x105E408 VA: 0x105E408
	public static int IsPlayerBeingScouted(int playerId) { }

	// RVA: 0x105E620 Offset: 0x105E620 VA: 0x105E620
	public static int GetScoutAssignmentDuration(int idx) { }

	// RVA: 0x105E70C Offset: 0x105E70C VA: 0x105E70C
	public static int GetNumUnviewedScoutReports() { }

	// RVA: 0x105E734 Offset: 0x105E734 VA: 0x105E734
	public static int GetNumUnviewedCountryScoutReports() { }

	// RVA: 0x105E8C0 Offset: 0x105E8C0 VA: 0x105E8C0
	public static int GetNumUnviewedPlayerScoutReports() { }

	// RVA: 0x105EA4C Offset: 0x105EA4C VA: 0x105EA4C
	public static int GetNumScoutingBlobs() { }

	// RVA: 0x105EC5C Offset: 0x105EC5C VA: 0x105EC5C
	public static void SetAllScoutReportsViewed() { }

	// RVA: 0x105EDD0 Offset: 0x105EDD0 VA: 0x105EDD0
	public static void SetScoutReportViewed(int idx, bool updateBlobs = True) { }

	// RVA: 0x105EF00 Offset: 0x105EF00 VA: 0x105EF00
	public static int EncodeRatingAndPotentialDescriptions(int ratingDesc, int potentialDesc) { }

	// RVA: 0x105EF0C Offset: 0x105EF0C VA: 0x105EF0C
	public static int[] DecodeRatingAndPotentialDescriptions(int encodedRatingPotentialDesc) { }

	// RVA: 0x105EF94 Offset: 0x105EF94 VA: 0x105EF94
	public static ScoutSearchPlayer CreateOwnPlayerPotential(int playerID) { }

	// RVA: 0x105F148 Offset: 0x105F148 VA: 0x105F148
	public static ScoutSearchPlayer GetOwnPlayerPotential(int playerID) { }

	// RVA: 0x105F43C Offset: 0x105F43C VA: 0x105F43C
	public static int GetScoutPotentialRange() { }

	// RVA: 0x105F4B4 Offset: 0x105F4B4 VA: 0x105F4B4
	public static int GetScoutRatingRange() { }

	// RVA: 0x105F52C Offset: 0x105F52C VA: 0x105F52C
	public static int GetScoutReportReturnTime(int level) { }

	// RVA: 0x105F5AC Offset: 0x105F5AC VA: 0x105F5AC
	public static int GetNoOfScouts(int level) { }

	// RVA: 0x105CFE8 Offset: 0x105CFE8 VA: 0x105CFE8
	public static int GetNationsSelectable(int level) { }

	// RVA: 0x104EC34 Offset: 0x104EC34 VA: 0x104EC34
	public static int GetPositionsSelectable(int level) { }

	// RVA: 0x105F62C Offset: 0x105F62C VA: 0x105F62C
	public static int GetResultsAmount(int level) { }

	// RVA: 0x105F6AC Offset: 0x105F6AC VA: 0x105F6AC
	public static bool Process() { }

	// RVA: 0x105DA74 Offset: 0x105DA74 VA: 0x105DA74
	public static bool ProcessUncompleteScoutReports(string scoutReportId) { }

	// RVA: 0x105F6D8 Offset: 0x105F6D8 VA: 0x105F6D8
	public static void ProcessExpiredScoutReports() { }

	// RVA: 0x105FAF0 Offset: 0x105FAF0 VA: 0x105FAF0
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE399C8 Offset: 0xE399C8 VA: 0xE399C8
[Serializable]
