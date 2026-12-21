// namespace: (global)
// kind: class
// source: dump.cs lines 526473-526564

public class ContinentalScheduleScreen : MonoBehaviour // TypeDefIndex: 10321
{
	// Fields
	private const string DateFormat = "dd/MM";
	private string matchWeekText; // 0x18
	public static ContinentalScheduleScreen Instance; // 0x0
	private int currentPositionInScheduleIndex; // 0x20
	private bool initialisedSinceOnEnable; // 0x24
	private ContinentalComp compToShow; // 0x28
	private List<int> loadedCompetitionIDs; // 0x30
	private Dictionary<int, List<FixtureSet>> scheduleToShow; // 0x38
	private List<int> roundsList; // 0x40
	private List<GameObject> turnsPool; // 0x48
	private Transform container; // 0x50
	private Transform optionsBar; // 0x58
	private Transform scrollView; // 0x60
	private Transform fixturePanel; // 0x68
	private Transform turnPanel; // 0x70
	private Transform noInfoAvailablePanel; // 0x78
	private ScrollRect scrollRect; // 0x80
	public Dropdown compDropdown; // 0x88
	public Dropdown roundDropdown; // 0x90

	// Methods

	// RVA: 0x172A470 Offset: 0x172A470 VA: 0x172A470
	public void Awake() { }

	// RVA: 0x172A8CC Offset: 0x172A8CC VA: 0x172A8CC
	public void OnEnable() { }

	// RVA: 0x172A964 Offset: 0x172A964 VA: 0x172A964
	private void OnDisable() { }

	// RVA: 0x172A9F8 Offset: 0x172A9F8 VA: 0x172A9F8
	private void HideDropdowns() { }

	// RVA: 0x172AA54 Offset: 0x172AA54 VA: 0x172AA54
	public void OnPageShown() { }

	// RVA: 0x172AA58 Offset: 0x172AA58 VA: 0x172AA58
	private void InitialiseCompFilter() { }

	// RVA: 0x172AE04 Offset: 0x172AE04 VA: 0x172AE04
	private void UpdateCompFilter(int value) { }

	// RVA: 0x172B0D4 Offset: 0x172B0D4 VA: 0x172B0D4
	private void InitialiseRoundFilter() { }

	// RVA: 0x172B3A4 Offset: 0x172B3A4 VA: 0x172B3A4
	private void UpdateRoundsFilter(int value) { }

	// RVA: 0x172B60C Offset: 0x172B60C VA: 0x172B60C
	private void ClearFixtures() { }

	// RVA: 0x172B014 Offset: 0x172B014 VA: 0x172B014
	private void ChangeCompetition(int competitionId = 0) { }

	// RVA: 0x172B7C0 Offset: 0x172B7C0 VA: 0x172B7C0
	private void LoadScheduleData() { }

	// RVA: 0x172BE58 Offset: 0x172BE58 VA: 0x172BE58
	private bool HighlightFixtureRequired(Fixture fixture) { }

	// RVA: 0x172B6D8 Offset: 0x172B6D8 VA: 0x172B6D8
	private void DrawFixtures(int week) { }

	// RVA: 0x172BF38 Offset: 0x172BF38 VA: 0x172BF38
	private void DrawTurn(FixtureSet fixtureSet) { }

	// RVA: 0x172CD40 Offset: 0x172CD40 VA: 0x172CD40
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EBF8 Offset: 0xE5EBF8 VA: 0xE5EBF8
	// RVA: 0x172CD48 Offset: 0x172CD48 VA: 0x172CD48
	private void <Awake>b__19_0(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EC08 Offset: 0xE5EC08 VA: 0xE5EC08
	// RVA: 0x172CD4C Offset: 0x172CD4C VA: 0x172CD4C
	private void <Awake>b__19_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EC18 Offset: 0xE5EC18 VA: 0xE5EC18
	// RVA: 0x172CEA0 Offset: 0x172CEA0 VA: 0x172CEA0
	private void <Awake>b__19_2(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EC28 Offset: 0xE5EC28 VA: 0xE5EC28
	// RVA: 0x172CEA4 Offset: 0x172CEA4 VA: 0x172CEA4
	private void <Awake>b__19_3() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B758 Offset: 0xE3B758 VA: 0xE3B758
