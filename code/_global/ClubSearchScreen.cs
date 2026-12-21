// namespace: (global)
// kind: class
// source: dump.cs lines 525264-525401

public class ClubSearchScreen : MonoBehaviour // TypeDefIndex: 10288
{
	// Fields
	private static Dictionary<int, CountryData> nationalityList; // 0x0
	private static Dictionary<int, LeagueData> leagueList; // 0x8
	private static Dictionary<int, Club> clubList; // 0x10
	private List<int> playersAlreadyAdded; // 0x18
	public static PlayerSearch playerSearch; // 0x18
	public static int[] selectedAmount; // 0x20
	public static bool searching; // 0x28
	private Dictionary<int, PlayerData> resultsPlayers; // 0x20
	private Dictionary<short, Club> resultsClubs; // 0x28
	private IEnumerator runResults; // 0x30
	private Task task; // 0x38
	public bool sideBarSearchActived; // 0x40
	public string sideBarSearchInput; // 0x48
	public static string unselectedColour; // 0x30
	public static string selectedColour; // 0x38
	public static ClubSearchScreen Instance; // 0x40
	private ClubSearchScreen.Column lastPlayerColumnNameThatWasSorted; // 0x50
	private ClubSearchScreen.Column lastClubColumnNameThatWasSorted; // 0x54
	private bool sortClubTableAscending; // 0x58
	private bool sortPlayerTableAscending; // 0x59

	// Methods

	// RVA: 0x14A38DC Offset: 0x14A38DC VA: 0x14A38DC
	public void Awake() { }

	// RVA: 0x14A39AC Offset: 0x14A39AC VA: 0x14A39AC
	public void sideBarSearch(string sideBarSearchInput) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5E980 Offset: 0xE5E980 VA: 0xE5E980
	// RVA: 0x14A3BB0 Offset: 0x14A3BB0 VA: 0x14A3BB0
	private IEnumerator DelaySideBarSearch() { }

	// RVA: 0x14A3C20 Offset: 0x14A3C20 VA: 0x14A3C20
	public void backToSearchScreen() { }

	// RVA: 0x14A3EAC Offset: 0x14A3EAC VA: 0x14A3EAC
	public void DrawClubSearchScreen() { }

	// RVA: 0x14A5FCC Offset: 0x14A5FCC VA: 0x14A5FCC
	public void SetPositionToSearch(int position, GameObject btn) { }

	// RVA: 0x14A6710 Offset: 0x14A6710 VA: 0x14A6710
	public void SetRoleToSearch(int role, string roleName) { }

	// RVA: 0x14A682C Offset: 0x14A682C VA: 0x14A682C
	public void SetNatToSearch(int associd) { }

	// RVA: 0x14A6990 Offset: 0x14A6990 VA: 0x14A6990
	public void SetCountryToSearch(int associd) { }

	// RVA: 0x14A6B44 Offset: 0x14A6B44 VA: 0x14A6B44
	public void SetLeagueIdToSearch(int leagueId, string leagueName) { }

	// RVA: 0x14A6CA8 Offset: 0x14A6CA8 VA: 0x14A6CA8
	public void SetClubIdToSearch(int clubId, string clubName) { }

	// RVA: 0x14A6DC4 Offset: 0x14A6DC4 VA: 0x14A6DC4
	public void SetRatingToSearch(int minRat, int maxRat) { }

	// RVA: 0x14A6F38 Offset: 0x14A6F38 VA: 0x14A6F38
	public void SetAgeToSearch(int minA, int maxA) { }

	// RVA: 0x14A7138 Offset: 0x14A7138 VA: 0x14A7138
	public void SetValueToSearch(int minA, int maxA) { }

	// RVA: 0x14A7334 Offset: 0x14A7334 VA: 0x14A7334
	public void SetTransferStatusToSearch(eTransferSearchStatus status) { }

	// RVA: 0x14A75E4 Offset: 0x14A75E4 VA: 0x14A75E4
	public void SetContractLengthToSearch(Constants.SearchEnquiry searchReq) { }

	// RVA: 0x14A78B8 Offset: 0x14A78B8 VA: 0x14A78B8
	public void SetContractLengthToSearch(int min, int max) { }

	// RVA: 0x14A6594 Offset: 0x14A6594 VA: 0x14A6594
	public void ResetSelectedPositions() { }

	// RVA: 0x14A7EBC Offset: 0x14A7EBC VA: 0x14A7EBC
	public void PopulateLeagues(int associd) { }

	// RVA: 0x14A8304 Offset: 0x14A8304 VA: 0x14A8304
	public void PopulateClubs(LeagueData league) { }

	// RVA: 0x14A558C Offset: 0x14A558C VA: 0x14A558C
	public void ToggleButtons(bool toggle) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5E9E4 Offset: 0xE5E9E4 VA: 0xE5E9E4
	// RVA: 0x14A8504 Offset: 0x14A8504 VA: 0x14A8504
	public IEnumerator search() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5EA48 Offset: 0xE5EA48 VA: 0xE5EA48
	// RVA: 0x14A8574 Offset: 0x14A8574 VA: 0x14A8574
	public IEnumerator QuickSearch(string sideBarText) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5EAAC Offset: 0xE5EAAC VA: 0xE5EAAC
	// RVA: 0x14A85F0 Offset: 0x14A85F0 VA: 0x14A85F0
	protected IEnumerator getCombinedResults(string sideBarText) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5EB10 Offset: 0xE5EB10 VA: 0xE5EB10
	// RVA: 0x14A866C Offset: 0x14A866C VA: 0x14A866C
	protected IEnumerator getResults() { }

	// RVA: 0x14A86DC Offset: 0x14A86DC VA: 0x14A86DC
	private void DrawQuickSearchResults(Dictionary<short, Club> resultsClub, Dictionary<int, PlayerData> results) { }

	// RVA: 0x14AB468 Offset: 0x14AB468 VA: 0x14AB468
	private void DrawCategorySearchResults(Dictionary<int, PlayerData> results) { }

	// RVA: 0x14AAF1C Offset: 0x14AAF1C VA: 0x14AAF1C
	private void SortClubTableByColumn(ClubSearchScreen.Column columnName, Dictionary<short, Club> results, Transform searchResultsScreen) { }

	// RVA: 0x14AA794 Offset: 0x14AA794 VA: 0x14AA794
	private void SortPlayerTableByColumn(ClubSearchScreen.Column columnName, Dictionary<int, PlayerData> results, Transform searchResultsScreen) { }

	// RVA: 0x14A579C Offset: 0x14A579C VA: 0x14A579C
	public void ResetSearch() { }

	// RVA: 0x14AC8E8 Offset: 0x14AC8E8 VA: 0x14AC8E8
	public void drawTransferList() { }

	// RVA: 0x14ACB6C Offset: 0x14ACB6C VA: 0x14ACB6C
	public void drawLoanList() { }

	// RVA: 0x14ACDF0 Offset: 0x14ACDF0 VA: 0x14ACDF0
	public bool checkPositions(int playerID, string pos) { }

	// RVA: 0x14ACF50 Offset: 0x14ACF50 VA: 0x14ACF50
	public void .ctor() { }

	// RVA: 0x14ACFE8 Offset: 0x14ACFE8 VA: 0x14ACFE8
	private static void .cctor() { }
}

// Namespace: 
