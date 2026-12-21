// namespace: (global)
// kind: class
// source: dump.cs lines 526910-527018

public class ContinentalTableScreen : MonoBehaviour // TypeDefIndex: 10326
{
	// Fields
	private string groupTextPrefix; // 0x18
	public static ContinentalTableScreen Instance; // 0x0
	private ContinentalComp compToShow; // 0x20
	private List<int> loadedCompetitionIDs; // 0x28
	private List<GameObject> rowsPool; // 0x30
	private Transform container; // 0x38
	private Transform optionsBar; // 0x40
	private Transform table; // 0x48
	private Transform tableHeader; // 0x50
	private Transform tableHelperRow; // 0x58
	private Transform noInfoAvailablePanel; // 0x60
	private Transform knockoutPanel; // 0x68
	private Transform qualifierContainer; // 0x70
	private Transform qualifiedAutoPanel; // 0x78
	private Transform playOffsPanel; // 0x80
	private Transform qualifyAutoHeader; // 0x88
	private Transform qualifyAutoHelper; // 0x90
	private Transform playOffsHeader; // 0x98
	private Transform playOffsHelper; // 0xA0
	public Dropdown compDropdown; // 0xA8

	// Methods

	// RVA: 0x1731ED8 Offset: 0x1731ED8 VA: 0x1731ED8
	public void Awake() { }

	// RVA: 0x172D428 Offset: 0x172D428 VA: 0x172D428
	public void OnPageShown() { }

	// RVA: 0x17322E8 Offset: 0x17322E8 VA: 0x17322E8
	private void Translate() { }

	// RVA: 0x1732790 Offset: 0x1732790 VA: 0x1732790
	private void InitialiseCompFilter() { }

	// RVA: 0x1732B3C Offset: 0x1732B3C VA: 0x1732B3C
	private void UpdateCompFilter(int value) { }

	// RVA: 0x1732D4C Offset: 0x1732D4C VA: 0x1732D4C
	private void ChangeCompetition(int competitionId = 0) { }

	// RVA: 0x1732EA0 Offset: 0x1732EA0 VA: 0x1732EA0
	private void ClearRows() { }

	// RVA: 0x1732FEC Offset: 0x1732FEC VA: 0x1732FEC
	private bool DoDrawGroupStage() { }

	// RVA: 0x1733014 Offset: 0x1733014 VA: 0x1733014
	private bool DoDrawAwaitingDrawStage() { }

	// RVA: 0x1733038 Offset: 0x1733038 VA: 0x1733038
	private bool DoDrawKnockoutStage() { }

	// RVA: 0x1733068 Offset: 0x1733068 VA: 0x1733068
	private bool DoDrawQualificationStage() { }

	// RVA: 0x1732E08 Offset: 0x1732E08 VA: 0x1732E08
	private void DrawCurrentStage() { }

	// RVA: 0x17336A0 Offset: 0x17336A0 VA: 0x17336A0
	private void UpdateTopBarPageName(string text) { }

	// RVA: 0x17331B8 Offset: 0x17331B8 VA: 0x17331B8
	private void DrawKnockoutStage() { }

	// RVA: 0x1733784 Offset: 0x1733784 VA: 0x1733784
	private void DrawMostAdvancedKnockoutTurn() { }

	// RVA: 0x1734064 Offset: 0x1734064 VA: 0x1734064
	private bool HighlightFixtureRequired(Fixture fixture) { }

	// RVA: 0x17332D8 Offset: 0x17332D8 VA: 0x17332D8
	private void DrawQualifierStage() { }

	// RVA: 0x1734144 Offset: 0x1734144 VA: 0x1734144
	private void DrawQualifierTeamRow(Transform helperRow, short clubId) { }

	// RVA: 0x17334E4 Offset: 0x17334E4 VA: 0x17334E4
	private void DrawNothingToShow() { }

	// RVA: 0x17330A8 Offset: 0x17330A8 VA: 0x17330A8
	private void DrawGroupTables() { }

	// RVA: 0x17344FC Offset: 0x17344FC VA: 0x17344FC
	private void DrawGroup(CupGroup group, char groupLetter) { }

	// RVA: 0x173513C Offset: 0x173513C VA: 0x173513C
	private void SetPositionHighlighting(Transform positionHighlight, short position) { }

	// RVA: 0x1734488 Offset: 0x1734488 VA: 0x1734488
	private bool HighlightRowRequired(short clubId) { }

	// RVA: 0x173522C Offset: 0x173522C VA: 0x173522C
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ECB8 Offset: 0xE5ECB8 VA: 0xE5ECB8
	// RVA: 0x1735234 Offset: 0x1735234 VA: 0x1735234
	private void <Awake>b__20_0(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ECC8 Offset: 0xE5ECC8 VA: 0xE5ECC8
	// RVA: 0x1735238 Offset: 0x1735238 VA: 0x1735238
	private void <Awake>b__20_1() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B778 Offset: 0xE3B778 VA: 0xE3B778
