// namespace: (global)
// kind: class
// source: dump.cs lines 527547-527666

public class DomesticCupStatsScreen : MonoBehaviour // TypeDefIndex: 10341
{
	// Fields
	private const int NumRows = 5;
	private Dictionary<int, StatContainer> allPlayerStats; // 0x18
	public static DomesticCupStatsScreen Instance; // 0x0
	private Cup cupToShow; // 0x20
	private List<Cup> cupsLoaded; // 0x28
	private Transform container; // 0x30
	private Transform optionsBar; // 0x38
	private Transform statsContainer; // 0x40
	private Transform goalsContainer; // 0x48
	private Transform assistsContainer; // 0x50
	private Transform avgContainer; // 0x58
	private Transform manOfMatchContainer; // 0x60
	private Transform yellowCardContainer; // 0x68
	private Transform redCardContainer; // 0x70
	public Dropdown countryDropdown; // 0x78
	public Dropdown cupDropdown; // 0x80

	// Methods

	// RVA: 0x16BF1E8 Offset: 0x16BF1E8 VA: 0x16BF1E8
	public void Awake() { }

	// RVA: 0x16BFAA0 Offset: 0x16BFAA0 VA: 0x16BFAA0
	private void OnEnable() { }

	// RVA: 0x16BFB40 Offset: 0x16BFB40 VA: 0x16BFB40
	private void OnDisable() { }

	// RVA: 0x16BFBD4 Offset: 0x16BFBD4 VA: 0x16BFBD4
	private void HideDropdowns() { }

	// RVA: 0x16BFB3C Offset: 0x16BFB3C VA: 0x16BFB3C
	private void LoadOptionsBar() { }

	// RVA: 0x16BFF7C Offset: 0x16BFF7C VA: 0x16BFF7C
	private void ChangeCup() { }

	// RVA: 0x16BFC30 Offset: 0x16BFC30 VA: 0x16BFC30
	private void InitialiseCountryFilter() { }

	// RVA: 0x16C0554 Offset: 0x16C0554 VA: 0x16C0554
	private void UpdateCountryFilter(int value) { }

	// RVA: 0x16C0784 Offset: 0x16C0784 VA: 0x16C0784
	private void InitialiseCupFilter() { }

	// RVA: 0x16C0AF0 Offset: 0x16C0AF0 VA: 0x16C0AF0
	private void UpdateCupFilter(int value) { }

	// RVA: 0x16C0204 Offset: 0x16C0204 VA: 0x16C0204
	private void DrawStats() { }

	// RVA: 0x16C0CF0 Offset: 0x16C0CF0 VA: 0x16C0CF0
	private Transform GetStatContainer(StatsViews statView) { }

	// RVA: 0x16C000C Offset: 0x16C000C VA: 0x16C000C
	private void PopulatePlayerStatsData() { }

	// RVA: 0x16C1D40 Offset: 0x16C1D40 VA: 0x16C1D40
	private List<int> GetStatsPlayerList() { }

	// RVA: 0x16C0D4C Offset: 0x16C0D4C VA: 0x16C0D4C
	private Dictionary<int, StatContainer> GetTopFive(StatsViews statType) { }

	// RVA: 0x16C1EAC Offset: 0x16C1EAC VA: 0x16C1EAC
	private Dictionary<int, StatContainer> GetPlayersStatsForModal(StatsViews statType) { }

	// RVA: 0x16C2EA0 Offset: 0x16C2EA0 VA: 0x16C2EA0
	private void ShowStatModal(StatsViews statType) { }

	// RVA: 0x16C2F6C Offset: 0x16C2F6C VA: 0x16C2F6C
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EDB8 Offset: 0xE5EDB8 VA: 0xE5EDB8
	// RVA: 0x16C2FDC Offset: 0x16C2FDC VA: 0x16C2FDC
	private void <Awake>b__16_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EDC8 Offset: 0xE5EDC8 VA: 0xE5EDC8
	// RVA: 0x16C2FE4 Offset: 0x16C2FE4 VA: 0x16C2FE4
	private void <Awake>b__16_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EDD8 Offset: 0xE5EDD8 VA: 0xE5EDD8
	// RVA: 0x16C2FEC Offset: 0x16C2FEC VA: 0x16C2FEC
	private void <Awake>b__16_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EDE8 Offset: 0xE5EDE8 VA: 0xE5EDE8
	// RVA: 0x16C2FF4 Offset: 0x16C2FF4 VA: 0x16C2FF4
	private void <Awake>b__16_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EDF8 Offset: 0xE5EDF8 VA: 0xE5EDF8
	// RVA: 0x16C2FFC Offset: 0x16C2FFC VA: 0x16C2FFC
	private void <Awake>b__16_4() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EE08 Offset: 0xE5EE08 VA: 0xE5EE08
	// RVA: 0x16C3004 Offset: 0x16C3004 VA: 0x16C3004
	private void <Awake>b__16_5() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EE18 Offset: 0xE5EE18 VA: 0xE5EE18
	// RVA: 0x16C300C Offset: 0x16C300C VA: 0x16C300C
	private void <Awake>b__16_6(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EE28 Offset: 0xE5EE28 VA: 0xE5EE28
	// RVA: 0x16C3010 Offset: 0x16C3010 VA: 0x16C3010
	private void <Awake>b__16_7() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EE38 Offset: 0xE5EE38 VA: 0xE5EE38
	// RVA: 0x16C31A0 Offset: 0x16C31A0 VA: 0x16C31A0
	private void <Awake>b__16_8(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EE48 Offset: 0xE5EE48 VA: 0xE5EE48
	// RVA: 0x16C31A4 Offset: 0x16C31A4 VA: 0x16C31A4
	private void <Awake>b__16_9() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B818 Offset: 0xE3B818 VA: 0xE3B818
[Serializable]
