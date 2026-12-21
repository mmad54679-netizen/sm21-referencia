// namespace: (global)
// kind: class
// source: dump.cs lines 545625-545726

public class GameHealthCheck // TypeDefIndex: 10787
{
	// Fields
	private static Dictionary<int, bool> ContinentalPlayoffDrawSuccess; // 0x0
	private static Dictionary<int, bool> ContinentalGroupStageSuccess; // 0x8
	private static Dictionary<int, bool> LeaguePlayoffDrawSuccess; // 0x10
	private static bool SeasonCreatedSuccessfully; // 0x18
	private static string ErrorMessage; // 0x20
	private static bool StopGame; // 0x28

	// Methods

	// RVA: 0x12C82C0 Offset: 0x12C82C0 VA: 0x12C82C0
	public static void DailyHealthCheck() { }

	// RVA: 0x12C92A4 Offset: 0x12C92A4 VA: 0x12C92A4
	public static void RunTransfersHealthCheck() { }

	// RVA: 0x12C9364 Offset: 0x12C9364 VA: 0x12C9364
	private static void TurnOnGameStopper(string message) { }

	// RVA: 0x12C9490 Offset: 0x12C9490 VA: 0x12C9490
	public static bool ShouldStopGame() { }

	// RVA: 0x12C94F8 Offset: 0x12C94F8 VA: 0x12C94F8
	private static bool CheckClubsList(List<short> clubs) { }

	// RVA: 0x12C832C Offset: 0x12C832C VA: 0x12C832C
	private static bool CheckAllGamesHaveBeenPlayed() { }

	// RVA: 0x12C978C Offset: 0x12C978C VA: 0x12C978C
	public static void SetPlayoffSuccessState(int compid, bool success) { }

	// RVA: 0x12C991C Offset: 0x12C991C VA: 0x12C991C
	public static void SetGroupStageSuccessState(int compid, bool success) { }

	// RVA: 0x12C8604 Offset: 0x12C8604 VA: 0x12C8604
	private static bool CheckContinentalPlayoffSuccess() { }

	// RVA: 0x12C89DC Offset: 0x12C89DC VA: 0x12C89DC
	private static bool CheckContinentalGroupStageSuccess() { }

	// RVA: 0x12C9AA8 Offset: 0x12C9AA8 VA: 0x12C9AA8
	public static bool RunContinentalPlayoffChecks(ContinentalComp comp) { }

	// RVA: 0x12C9C90 Offset: 0x12C9C90 VA: 0x12C9C90
	private static bool CheckPlayoffTeamNums(int numTeams, int compID) { }

	// RVA: 0x12CA088 Offset: 0x12CA088 VA: 0x12CA088
	private static bool CheckELPlayoffTeamNums(int numTeams) { }

	// RVA: 0x12C9D68 Offset: 0x12C9D68 VA: 0x12C9D68
	private static bool CheckCLPlayoffTeamNums(int numTeams) { }

	// RVA: 0x12CA348 Offset: 0x12CA348 VA: 0x12CA348
	public static bool RunContinentalGroupStageChecks(ContinentalComp comp) { }

	// RVA: 0x12CA480 Offset: 0x12CA480 VA: 0x12CA480
	public static bool CheckGroupStageCreatedFully(ContinentalComp comp) { }

	// RVA: 0x12CA6C4 Offset: 0x12CA6C4 VA: 0x12CA6C4
	public static bool RunContinetalKnockoutChecks(ContinentalComp comp) { }

	// RVA: 0x12CA7A8 Offset: 0x12CA7A8 VA: 0x12CA7A8
	public static void SetSeasonSuccessState(bool success) { }

	// RVA: 0x12C9130 Offset: 0x12C9130 VA: 0x12C9130
	private static void CheckSeasonSuccess() { }

	// RVA: 0x12CA818 Offset: 0x12CA818 VA: 0x12CA818
	public static bool CheckLeaguesInSeason(Season season) { }

	// RVA: 0x12CABD0 Offset: 0x12CABD0 VA: 0x12CABD0
	public static void SetLeaguePlayoffSuccessState(int compid, bool success) { }

	// RVA: 0x12C8DB4 Offset: 0x12C8DB4 VA: 0x12C8DB4
	private static void CheckLeaguePlayoffSuccess() { }

	// RVA: 0x12C9300 Offset: 0x12C9300 VA: 0x12C9300
	private static void CheckTransfersSuccess() { }

	// RVA: 0x12CAD5C Offset: 0x12CAD5C VA: 0x12CAD5C
	private static void TransfersSquadChecks() { }

	// RVA: 0x12CD864 Offset: 0x12CD864 VA: 0x12CD864
	private static void TransfersSquadChecks(short clubId) { }

	// RVA: 0x12CB194 Offset: 0x12CB194 VA: 0x12CB194
	private static void TransfersObjectsChecks() { }

	// RVA: 0x12CB874 Offset: 0x12CB874 VA: 0x12CB874
	private static void TransfersPlayerChecks() { }

	// RVA: 0x12CDF3C Offset: 0x12CDF3C VA: 0x12CDF3C
	public void .ctor() { }

	// RVA: 0x12CDF44 Offset: 0x12CDF44 VA: 0x12CDF44
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C7A8 Offset: 0xE3C7A8 VA: 0xE3C7A8
