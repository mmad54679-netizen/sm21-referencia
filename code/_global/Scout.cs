// namespace: (global)
// kind: class
// source: dump.cs lines 469120-469287

public class Scout // TypeDefIndex: 9093
{
	// Fields
	public int id; // 0x10
	protected int ratingForesightMonths; // 0x14
	protected int ratingMarginOfError; // 0x18
	protected int potentialMarginOfError; // 0x1C
	protected int startingMaxRating; // 0x20
	protected int startingMinRating; // 0x24
	protected int squadMaxRating; // 0x28
	protected int squadMinRating; // 0x2C
	protected int youthMaxRating; // 0x30
	protected int maxContractLength; // 0x34
	public static readonly Dictionary<ScoutAssignmentTypes, ScoutAssignmentTypeDefaults> scoutAssignmentTypeDefaults; // 0x0

	// Methods

	// RVA: 0x16FA498 Offset: 0x16FA498 VA: 0x16FA498
	public void .ctor(int id = -1) { }

	// RVA: 0x16FA4CC Offset: 0x16FA4CC VA: 0x16FA4CC
	public string GetName() { }

	// RVA: 0x16FA604 Offset: 0x16FA604 VA: 0x16FA604
	public int GetCurrentAssignmentIndex() { }

	// RVA: 0x16FA754 Offset: 0x16FA754 VA: 0x16FA754
	public ScoutSearch GetCurrentSearch() { }

	// RVA: 0x16FA8A4 Offset: 0x16FA8A4 VA: 0x16FA8A4
	public int GetNumberOfActiveCoachAssignments() { }

	// RVA: 0x16FAA5C Offset: 0x16FAA5C VA: 0x16FAA5C
	public int CreateCountryScoutReport(ScoutAssignmentTypes type, ScoutingOptions options) { }

	// RVA: 0x16FABF8 Offset: 0x16FABF8 VA: 0x16FABF8
	public int CreatePlayerScoutReport(int playerId) { }

	// RVA: 0x16FAE34 Offset: 0x16FAE34 VA: 0x16FAE34
	public bool RecallScout(bool addClubMessage = True) { }

	// RVA: 0x16FAFE4 Offset: 0x16FAFE4 VA: 0x16FAFE4
	public void ProcessAssignment(bool paid = False) { }

	// RVA: 0x16FBFE8 Offset: 0x16FBFE8 VA: 0x16FBFE8
	public ScoutSearchPlayer ProcessCoachAssignment(int playerID) { }

	// RVA: 0x16FBE84 Offset: 0x16FBE84 VA: 0x16FBE84
	public void ProcessPlayerAssignment(int idx, bool paid = False) { }

	// RVA: 0x16FC05C Offset: 0x16FC05C VA: 0x16FC05C
	public ScoutSearchPlayer ProcessCoachReportAssignment(int playerID) { }

	// RVA: 0x16FC610 Offset: 0x16FC610 VA: 0x16FC610
	public static void DeleteCoachReports() { }

	// RVA: 0x16FC96C Offset: 0x16FC96C VA: 0x16FC96C
	private bool PlayerIsMatchForReport(int playerId, ScoutSearch scoutReport) { }

	// RVA: 0x16FCF84 Offset: 0x16FCF84 VA: 0x16FCF84
	private int GetMaxContractLength(Constants.SearchEnquiry searchReq) { }

	// RVA: 0x16FCFA4 Offset: 0x16FCFA4 VA: 0x16FCFA4
	public bool IsPlayerInRatingRange(int clubAverage, int playerRating) { }

	// RVA: 0x16FB2CC Offset: 0x16FB2CC VA: 0x16FB2CC
	public void ProcessCountryAssignment(int idx) { }

	// RVA: 0x16FC3B8 Offset: 0x16FC3B8 VA: 0x16FC3B8
	public void RevealScoutReportPlayerAttributes(int idx, bool paid = False) { }

	// RVA: 0x16FB148 Offset: 0x16FB148 VA: 0x16FB148
	public void CalculateScoutSkills(bool paid = False) { }

	// RVA: 0x16FC02C Offset: 0x16FC02C VA: 0x16FC02C
	public void CalculateCoachSkills(bool paid = False) { }

	// RVA: 0x16FB178 Offset: 0x16FB178 VA: 0x16FB178
	public void CalculateClubRatingBoundaries() { }

	// RVA: 0x16FC064 Offset: 0x16FC064 VA: 0x16FC064
	public ScoutSearchPlayer AnalysePlayer(int playerId, int[] preferredAttributes) { }

	// RVA: 0x16FD180 Offset: 0x16FD180 VA: 0x16FD180
	public void SetPotentialRange(ScoutSearchPlayer player, int potential) { }

	// RVA: 0x16FD288 Offset: 0x16FD288 VA: 0x16FD288
	private void SetRatingRange(ScoutSearchPlayer player, int rating) { }

	// RVA: 0x16FCFDC Offset: 0x16FCFDC VA: 0x16FCFDC
	public int GetRatingEstimate(int playerRating) { }

	// RVA: 0x16FD08C Offset: 0x16FD08C VA: 0x16FD08C
	public int GetPotentialEstimate(int playerRating, int playerPotential, int playerPosition, int playerAge) { }

	// RVA: 0x16FD904 Offset: 0x16FD904 VA: 0x16FD904
	public int GetPlayerRecommendation(int ratingEstimate, int potentialEstimate, int playerAge) { }

	// RVA: 0x16FD390 Offset: 0x16FD390 VA: 0x16FD390
	public int[] GetDetailedPlayerRecommendation(int ratingEstimate, int potentialEstimate, int playerAge) { }

	// RVA: 0x16FD98C Offset: 0x16FD98C VA: 0x16FD98C
	public static int GetPlayerRatingRelativeStrength(int ratingEstimate, int catMinRating, int catMaxRating) { }

	// RVA: 0x16FD52C Offset: 0x16FD52C VA: 0x16FD52C
	public bool PlayerHasRequiredAttributes(int playerId, int[] preferredAttributes, PlayerAttributes attributes) { }

	// RVA: 0x16FD860 Offset: 0x16FD860 VA: 0x16FD860
	public int GetMaxPotentialEstimate(int rating, int position, int age) { }

	// RVA: 0x16FDB00 Offset: 0x16FDB00 VA: 0x16FDB00
	public static void Init() { }

	// RVA: 0x16FDB5C Offset: 0x16FDB5C VA: 0x16FDB5C
	public static void CreateAnyMissingScouts() { }

	// RVA: 0x16FDC38 Offset: 0x16FDC38 VA: 0x16FDC38
	public static int CreateScout() { }

	// RVA: 0x16FDED4 Offset: 0x16FDED4 VA: 0x16FDED4
	public static int FindScoutReportById(string reportId) { }

	// RVA: 0x16FAF1C Offset: 0x16FAF1C VA: 0x16FAF1C
	public static void DeleteScoutReport(string reportId) { }

	// RVA: 0x16FDFB4 Offset: 0x16FDFB4 VA: 0x16FDFB4
	public static float GetTotalAssignmentDuration(int scoutId, int[] items, ScoutAssignmentTypes type) { }

	// RVA: 0x16FE130 Offset: 0x16FE130 VA: 0x16FE130
	public static int GetNumberOfScouts() { }

	// RVA: 0x16FE138 Offset: 0x16FE138 VA: 0x16FE138
	public int[] GetAvailableSearchContinents() { }

	// RVA: 0x16FE1FC Offset: 0x16FE1FC VA: 0x16FE1FC
	public int GetAvailableNumSearchableRoles() { }

	// RVA: 0x16FE204 Offset: 0x16FE204 VA: 0x16FE204
	public int GetAvailableNumSearchablePositions() { }

	// RVA: 0x16FE20C Offset: 0x16FE20C VA: 0x16FE20C
	public int GetAvailableNumSearchableCountries() { }

	// RVA: 0x16FE214 Offset: 0x16FE214 VA: 0x16FE214
	public int GetAvailableNumSearchableAttributes() { }

	// RVA: 0x16FE074 Offset: 0x16FE074 VA: 0x16FE074
	public int GetAssignmentDuration(ScoutAssignmentTypes type) { }

	// RVA: 0x16FE21C Offset: 0x16FE21C VA: 0x16FE21C
	public int GetAssignmentNumberOfPlayersFound(ScoutAssignmentTypes type) { }

	// RVA: 0x16FCFC4 Offset: 0x16FCFC4 VA: 0x16FCFC4
	public float GetJudgingPlayerAbilityScore(int Facility) { }

	// RVA: 0x16FCFD0 Offset: 0x16FCFD0 VA: 0x16FCFD0
	public float GetJudgingPlayerPotentialScore(int Facility) { }

	// RVA: 0x16FDAF4 Offset: 0x16FDAF4 VA: 0x16FDAF4
	public float GetJudgingPlayerAttributesScore() { }

	// RVA: 0x16FE224 Offset: 0x16FE224 VA: 0x16FE224
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE398D8 Offset: 0xE398D8 VA: 0xE398D8
[Serializable]
