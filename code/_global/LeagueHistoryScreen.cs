// namespace: (global)
// kind: class
// source: dump.cs lines 527898-527976

public class LeagueHistoryScreen : MonoBehaviour // TypeDefIndex: 10344
{
	// Fields
	public static LeagueHistoryScreen Instance; // 0x0
	private ChosenLeague leagueToShow; // 0x18
	private LeagueData leagueDataToShow; // 0x20
	private ChosenLeague chosenLeagueToShow; // 0x28
	private List<ChosenLeague> loadedLeagues; // 0x30
	private Transform container; // 0x38
	private Transform optionsBar; // 0x40
	private Transform historyTable; // 0x48
	private Transform historyPanel; // 0x50
	private Transform awardsPanel; // 0x58
	private Transform awardRowsContainer; // 0x60
	private GameObject currentHoldersRow; // 0x68
	private GameObject historyRow; // 0x70
	private GameObject awardRow; // 0x78
	private Text leagueName; // 0x80
	public Dropdown countryDropdown; // 0x88
	public Dropdown leagueDropdown; // 0x90
	private List<GameObject> gameObjectPool; // 0x98

	// Methods

	// RVA: 0x1690090 Offset: 0x1690090 VA: 0x1690090
	public void Awake() { }

	// RVA: 0x16905E4 Offset: 0x16905E4 VA: 0x16905E4
	private void OnEnable() { }

	// RVA: 0x16906D4 Offset: 0x16906D4 VA: 0x16906D4
	private void LoadOptionsBar() { }

	// RVA: 0x16906D8 Offset: 0x16906D8 VA: 0x16906D8
	private void InitialiseCountryFilter() { }

	// RVA: 0x16909FC Offset: 0x16909FC VA: 0x16909FC
	private void UpdateCountryFilter(int value) { }

	// RVA: 0x1690C20 Offset: 0x1690C20 VA: 0x1690C20
	private void InitialiseLeagueFilter() { }

	// RVA: 0x1691034 Offset: 0x1691034 VA: 0x1691034
	private void UpdateLeagueFilter(int value) { }

	// RVA: 0x16921F8 Offset: 0x16921F8 VA: 0x16921F8
	private void ClearRows() { }

	// RVA: 0x1691C54 Offset: 0x1691C54 VA: 0x1691C54
	private void DrawAwardsTable() { }

	// RVA: 0x169126C Offset: 0x169126C VA: 0x169126C
	private void DrawHistoryTable() { }

	// RVA: 0x169060C Offset: 0x169060C VA: 0x169060C
	private void ChangeLeague(int leagueId = 0) { }

	// RVA: 0x16922DC Offset: 0x16922DC VA: 0x16922DC
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EE58 Offset: 0xE5EE58 VA: 0xE5EE58
	// RVA: 0x169234C Offset: 0x169234C VA: 0x169234C
	private void <Awake>b__18_0(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EE68 Offset: 0xE5EE68 VA: 0xE5EE68
	// RVA: 0x1692350 Offset: 0x1692350 VA: 0x1692350
	private void <Awake>b__18_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EE78 Offset: 0xE5EE78 VA: 0xE5EE78
	// RVA: 0x1692488 Offset: 0x1692488 VA: 0x1692488
	private void <Awake>b__18_2(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EE88 Offset: 0xE5EE88 VA: 0xE5EE88
	// RVA: 0x169248C Offset: 0x169248C VA: 0x169248C
	private void <Awake>b__18_3() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B828 Offset: 0xE3B828 VA: 0xE3B828
