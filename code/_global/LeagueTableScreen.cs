// namespace: (global)
// kind: class
// source: dump.cs lines 530246-530374

public class LeagueTableScreen : MonoBehaviour // TypeDefIndex: 10402
{
	// Fields
	public static LeagueTableScreen Instance; // 0x0
	private const string CapacityStringFormat = "{0:#,###0}";
	private Dictionary<LeagueTableScreen.ViewOption, string> viewOptions; // 0x18
	private ChosenLeague leagueToShow; // 0x20
	private LeagueData leagueDataToShow; // 0x28
	private List<int> contiPromotions; // 0x30
	private List<ChosenLeague> loadedLeagues; // 0x38
	private Dictionary<short, LeagueTableScreen.DetailedStat> detailedStatistics; // 0x40
	private List<GameObject> rowsPool; // 0x48
	private Transform container; // 0x50
	private Transform optionsBar; // 0x58
	private Transform simpleTable; // 0x60
	private Transform detailedTable; // 0x68
	private Transform attendanceTable; // 0x70
	private Transform formTable; // 0x78
	private Transform simpleTableHelperRow; // 0x80
	private Transform detailedTableHelperRow; // 0x88
	private Transform attendanceTableHelperRow; // 0x90
	private Transform formTableHelperRow; // 0x98
	public Dropdown countryDropdown; // 0xA0
	public Dropdown leagueDropdown; // 0xA8
	public Dropdown viewDropdown; // 0xB0

	// Methods

	// RVA: 0x153314C Offset: 0x153314C VA: 0x153314C
	public void Awake() { }

	// RVA: 0x1533690 Offset: 0x1533690 VA: 0x1533690
	private void TranslateHeadings() { }

	// RVA: 0x1534538 Offset: 0x1534538 VA: 0x1534538
	public void OnEnable() { }

	// RVA: 0x1534754 Offset: 0x1534754 VA: 0x1534754
	private void OnDisable() { }

	// RVA: 0x15347E8 Offset: 0x15347E8 VA: 0x15347E8
	private void Update() { }

	// RVA: 0x153489C Offset: 0x153489C VA: 0x153489C
	private void HideDropdowns() { }

	// RVA: 0x1534730 Offset: 0x1534730 VA: 0x1534730
	private void LoadOptionsBar() { }

	// RVA: 0x1534C20 Offset: 0x1534C20 VA: 0x1534C20
	private void InitialiseCountryFilter() { }

	// RVA: 0x1534F44 Offset: 0x1534F44 VA: 0x1534F44
	private void UpdateCountryFilter(int value) { }

	// RVA: 0x1535174 Offset: 0x1535174 VA: 0x1535174
	private void InitialiseLeagueFilter() { }

	// RVA: 0x153558C Offset: 0x153558C VA: 0x153558C
	private void UpdateLeagueFilter(int value) { }

	// RVA: 0x1534918 Offset: 0x1534918 VA: 0x1534918
	private void InitialiseViewFilter() { }

	// RVA: 0x15358D0 Offset: 0x15358D0 VA: 0x15358D0
	private void UpdateViewFilter(int value) { }

	// RVA: 0x1534664 Offset: 0x1534664 VA: 0x1534664
	private void ChangeLeague(int leagueId = 0) { }

	// RVA: 0x15359C4 Offset: 0x15359C4 VA: 0x15359C4
	private void ClearRows() { }

	// RVA: 0x1535A90 Offset: 0x1535A90 VA: 0x1535A90
	private Transform CreateRow(Transform helperRow, short clubId) { }

	// RVA: 0x15357B4 Offset: 0x15357B4 VA: 0x15357B4
	private void DrawTable() { }

	// RVA: 0x1535E4C Offset: 0x1535E4C VA: 0x1535E4C
	private void DrawTableSimple() { }

	// RVA: 0x1536A28 Offset: 0x1536A28 VA: 0x1536A28
	private void DrawTableHomeAway() { }

	// RVA: 0x15372F4 Offset: 0x15372F4 VA: 0x15372F4
	private void DrawTableForm() { }

	// RVA: 0x1537514 Offset: 0x1537514 VA: 0x1537514
	private void DrawTableAttendance() { }

	// RVA: 0x1537848 Offset: 0x1537848 VA: 0x1537848
	private void SetPositionHighlighting(Transform positionHighlight, short position) { }

	// RVA: 0x1535DD8 Offset: 0x1535DD8 VA: 0x1535DD8
	private bool HighlightRowRequired(short clubId) { }

	// RVA: 0x15363B4 Offset: 0x15363B4 VA: 0x15363B4
	private void LoadHomeAwayAndCapacityData() { }

	// RVA: 0x1537C74 Offset: 0x1537C74 VA: 0x1537C74
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F268 Offset: 0xE5F268 VA: 0xE5F268
	// RVA: 0x1537C7C Offset: 0x1537C7C VA: 0x1537C7C
	private void <Awake>b__23_0(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F278 Offset: 0xE5F278 VA: 0xE5F278
	// RVA: 0x1537C80 Offset: 0x1537C80 VA: 0x1537C80
	private void <Awake>b__23_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F288 Offset: 0xE5F288 VA: 0xE5F288
	// RVA: 0x1537DB8 Offset: 0x1537DB8 VA: 0x1537DB8
	private void <Awake>b__23_2(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F298 Offset: 0xE5F298 VA: 0xE5F298
	// RVA: 0x1537DBC Offset: 0x1537DBC VA: 0x1537DBC
	private void <Awake>b__23_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F2A8 Offset: 0xE5F2A8 VA: 0xE5F2A8
	// RVA: 0x1537EF4 Offset: 0x1537EF4 VA: 0x1537EF4
	private void <Awake>b__23_4(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F2B8 Offset: 0xE5F2B8 VA: 0xE5F2B8
	// RVA: 0x1537EF8 Offset: 0x1537EF8 VA: 0x1537EF8
	private void <Awake>b__23_5() { }
}

// Namespace: 
