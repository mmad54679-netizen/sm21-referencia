// namespace: (global)
// kind: class
// source: dump.cs lines 530070-530178

public class LeagueScheduleScreen : MonoBehaviour // TypeDefIndex: 10398
{
	// Fields
	private const string DateFormat = "dd/MM";
	private string matchWeekText; // 0x18
	public static LeagueScheduleScreen Instance; // 0x0
	private int currentPositionInScheduleIndex; // 0x20
	private bool initialisedSinceOnEnable; // 0x24
	private ChosenLeague leagueToShow; // 0x28
	private Dictionary<int, List<FixtureSet>> scheduleToShow; // 0x30
	private List<ChosenLeague> loadedLeagues; // 0x38
	private List<int> roundsList; // 0x40
	private List<GameObject> turnsPool; // 0x48
	private Transform container; // 0x50
	private Transform optionsBar; // 0x58
	private Transform scrollView; // 0x60
	private Transform fixturePanel; // 0x68
	private Transform turnPanel; // 0x70
	private ScrollRect scrollRect; // 0x78
	public Dropdown countryDropdown; // 0x80
	public Dropdown leagueDropdown; // 0x88
	public Dropdown roundsDropdown; // 0x90

	// Methods

	// RVA: 0x1695F34 Offset: 0x1695F34 VA: 0x1695F34
	public void Awake() { }

	// RVA: 0x16963BC Offset: 0x16963BC VA: 0x16963BC
	public void OnEnable() { }

	// RVA: 0x1696454 Offset: 0x1696454 VA: 0x1696454
	private void OnDisable() { }

	// RVA: 0x16964E8 Offset: 0x16964E8 VA: 0x16964E8
	private void HideDropdowns() { }

	// RVA: 0x1696564 Offset: 0x1696564 VA: 0x1696564
	public void OnPageShown(int leagueID = 0) { }

	// RVA: 0x16965E4 Offset: 0x16965E4 VA: 0x16965E4
	private void LoadOptionsBar() { }

	// RVA: 0x16965E8 Offset: 0x16965E8 VA: 0x16965E8
	private void InitialiseCountryFilter() { }

	// RVA: 0x169690C Offset: 0x169690C VA: 0x169690C
	private void UpdateCountryFilter(int value) { }

	// RVA: 0x1696B3C Offset: 0x1696B3C VA: 0x1696B3C
	private void InitialiseLeagueFilter() { }

	// RVA: 0x1696F48 Offset: 0x1696F48 VA: 0x1696F48
	private void UpdateLeagueFilter(int value) { }

	// RVA: 0x1697184 Offset: 0x1697184 VA: 0x1697184
	private void InitialiseRoundsFilter() { }

	// RVA: 0x1697454 Offset: 0x1697454 VA: 0x1697454
	private void UpdateRoundsFilter(int value) { }

	// RVA: 0x1697610 Offset: 0x1697610 VA: 0x1697610
	private void ClearFixtures() { }

	// RVA: 0x16965B4 Offset: 0x16965B4 VA: 0x16965B4
	private void ChangeLeague(int leagueId = 0) { }

	// RVA: 0x16977C4 Offset: 0x16977C4 VA: 0x16977C4
	private void LoadScheduleData() { }

	// RVA: 0x1697E9C Offset: 0x1697E9C VA: 0x1697E9C
	private bool HighlightFixtureRequired(Fixture fixture) { }

	// RVA: 0x16976DC Offset: 0x16976DC VA: 0x16976DC
	private void DrawFixtures(int week) { }

	// RVA: 0x1697F7C Offset: 0x1697F7C VA: 0x1697F7C
	private void DrawTurn(FixtureSet fixtureSet) { }

	// RVA: 0x1698AEC Offset: 0x1698AEC VA: 0x1698AEC
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F208 Offset: 0xE5F208 VA: 0xE5F208
	// RVA: 0x1698AF4 Offset: 0x1698AF4 VA: 0x1698AF4
	private void <Awake>b__19_0(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F218 Offset: 0xE5F218 VA: 0xE5F218
	// RVA: 0x1698AF8 Offset: 0x1698AF8 VA: 0x1698AF8
	private void <Awake>b__19_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F228 Offset: 0xE5F228 VA: 0xE5F228
	// RVA: 0x1698C30 Offset: 0x1698C30 VA: 0x1698C30
	private void <Awake>b__19_2(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F238 Offset: 0xE5F238 VA: 0xE5F238
	// RVA: 0x1698C34 Offset: 0x1698C34 VA: 0x1698C34
	private void <Awake>b__19_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F248 Offset: 0xE5F248 VA: 0xE5F248
	// RVA: 0x1698D6C Offset: 0x1698D6C VA: 0x1698D6C
	private void <Awake>b__19_4(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F258 Offset: 0xE5F258 VA: 0xE5F258
	// RVA: 0x1698D70 Offset: 0x1698D70 VA: 0x1698D70
	private void <Awake>b__19_5() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3BA88 Offset: 0xE3BA88 VA: 0xE3BA88
