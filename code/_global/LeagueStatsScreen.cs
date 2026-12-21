// namespace: (global)
// kind: class
// source: dump.cs lines 528071-528186

public class LeagueStatsScreen : MonoBehaviour // TypeDefIndex: 10350
{
	// Fields
	private const int NumRows = 5;
	private Dictionary<int, StatContainer> allPlayerStats; // 0x18
	public static LeagueStatsScreen Instance; // 0x0
	private ChosenLeague leagueToShow; // 0x20
	private LeagueData leagueDataToShow; // 0x28
	private List<int> contiPromotions; // 0x30
	private List<ChosenLeague> loadedLeagues; // 0x38
	private Transform container; // 0x40
	private Transform optionsBar; // 0x48
	private Transform statsContainer; // 0x50
	private Transform goalsContainer; // 0x58
	private Transform assistsContainer; // 0x60
	private Transform avgContainer; // 0x68
	private Transform manOfMatchContainer; // 0x70
	private Transform yellowCardContainer; // 0x78
	private Transform redCardContainer; // 0x80
	public Dropdown countryDropdown; // 0x88
	public Dropdown leagueDropdown; // 0x90
	private List<GameObject> gameObjectPool; // 0x98

	// Methods

	// RVA: 0x152E1F8 Offset: 0x152E1F8 VA: 0x152E1F8
	public void Awake() { }

	// RVA: 0x152EAB0 Offset: 0x152EAB0 VA: 0x152EAB0
	public void OnEnable() { }

	// RVA: 0x152EBB0 Offset: 0x152EBB0 VA: 0x152EBB0
	private void LoadOptionsBar() { }

	// RVA: 0x152EBB4 Offset: 0x152EBB4 VA: 0x152EBB4
	private void InitialiseCountryFilter() { }

	// RVA: 0x152EED8 Offset: 0x152EED8 VA: 0x152EED8
	private void UpdateCountryFilter(int value) { }

	// RVA: 0x152F0FC Offset: 0x152F0FC VA: 0x152F0FC
	private void InitialiseLeagueFilter() { }

	// RVA: 0x152F514 Offset: 0x152F514 VA: 0x152F514
	private void UpdateLeagueFilter(int value) { }

	// RVA: 0x152EAD8 Offset: 0x152EAD8 VA: 0x152EAD8
	private void ChangeLeague(int leagueId = 0) { }

	// RVA: 0x152F748 Offset: 0x152F748 VA: 0x152F748
	private void DrawStats() { }

	// RVA: 0x152FCDC Offset: 0x152FCDC VA: 0x152FCDC
	private Transform GetStatContainer(StatsViews statView) { }

	// RVA: 0x152FAF8 Offset: 0x152FAF8 VA: 0x152FAF8
	private void PopulatePlayerStatsData() { }

	// RVA: 0x1530CAC Offset: 0x1530CAC VA: 0x1530CAC
	private List<int> GetStatsPlayerList() { }

	// RVA: 0x152FD38 Offset: 0x152FD38 VA: 0x152FD38
	private Dictionary<int, StatContainer> GetTopFive(StatsViews statType, int minimumLeagueGamesPlayedForTopPlayers) { }

	// RVA: 0x1530DCC Offset: 0x1530DCC VA: 0x1530DCC
	private Dictionary<int, StatContainer> GetPlayersStatsForModal(StatsViews statType, int minimumLeagueGamesPlayedForTopPlayers) { }

	// RVA: 0x1531D48 Offset: 0x1531D48 VA: 0x1531D48
	private void ShowStatModal(StatsViews statType) { }

	// RVA: 0x1531E64 Offset: 0x1531E64 VA: 0x1531E64
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EE98 Offset: 0xE5EE98 VA: 0xE5EE98
	// RVA: 0x1531EFC Offset: 0x1531EFC VA: 0x1531EFC
	private void <Awake>b__19_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EEA8 Offset: 0xE5EEA8 VA: 0xE5EEA8
	// RVA: 0x1531F04 Offset: 0x1531F04 VA: 0x1531F04
	private void <Awake>b__19_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EEB8 Offset: 0xE5EEB8 VA: 0xE5EEB8
	// RVA: 0x1531F0C Offset: 0x1531F0C VA: 0x1531F0C
	private void <Awake>b__19_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EEC8 Offset: 0xE5EEC8 VA: 0xE5EEC8
	// RVA: 0x1531F14 Offset: 0x1531F14 VA: 0x1531F14
	private void <Awake>b__19_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EED8 Offset: 0xE5EED8 VA: 0xE5EED8
	// RVA: 0x1531F1C Offset: 0x1531F1C VA: 0x1531F1C
	private void <Awake>b__19_4() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EEE8 Offset: 0xE5EEE8 VA: 0xE5EEE8
	// RVA: 0x1531F24 Offset: 0x1531F24 VA: 0x1531F24
	private void <Awake>b__19_5() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EEF8 Offset: 0xE5EEF8 VA: 0xE5EEF8
	// RVA: 0x1531F2C Offset: 0x1531F2C VA: 0x1531F2C
	private void <Awake>b__19_6(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EF08 Offset: 0xE5EF08 VA: 0xE5EF08
	// RVA: 0x1531F30 Offset: 0x1531F30 VA: 0x1531F30
	private void <Awake>b__19_7() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EF18 Offset: 0xE5EF18 VA: 0xE5EF18
	// RVA: 0x1532068 Offset: 0x1532068 VA: 0x1532068
	private void <Awake>b__19_8(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EF28 Offset: 0xE5EF28 VA: 0xE5EF28
	// RVA: 0x153206C Offset: 0x153206C VA: 0x153206C
	private void <Awake>b__19_9() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B878 Offset: 0xE3B878 VA: 0xE3B878
