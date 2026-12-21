// namespace: (global)
// kind: class
// source: dump.cs lines 526607-526702

public class ContinentalStatsScreen : MonoBehaviour // TypeDefIndex: 10324
{
	// Fields
	private const int NumRows = 5;
	private Dictionary<int, StatContainer> allPlayerStats; // 0x18
	public static ContinentalStatsScreen Instance; // 0x0
	private ContinentalComp compToShow; // 0x20
	private List<int> loadedCompetitionIDs; // 0x28
	private Transform container; // 0x30
	private Transform optionsBar; // 0x38
	private Transform statsContainer; // 0x40
	private Transform goalsContainer; // 0x48
	private Transform assistsContainer; // 0x50
	private Transform avgContainer; // 0x58
	private Transform manOfMatchContainer; // 0x60
	private Transform yellowCardContainer; // 0x68
	private Transform redCardContainer; // 0x70
	public Dropdown compDropdown; // 0x78

	// Methods

	// RVA: 0x172D778 Offset: 0x172D778 VA: 0x172D778
	public void Awake() { }

	// RVA: 0x172D42C Offset: 0x172D42C VA: 0x172D42C
	public void OnPageShown() { }

	// RVA: 0x172DF64 Offset: 0x172DF64 VA: 0x172DF64
	private void InitialiseCompFilter() { }

	// RVA: 0x172E310 Offset: 0x172E310 VA: 0x172E310
	private void UpdateCompFilter(int value = 0) { }

	// RVA: 0x172E520 Offset: 0x172E520 VA: 0x172E520
	private void ChangeCompetition(int competitionId = 0) { }

	// RVA: 0x172E5E0 Offset: 0x172E5E0 VA: 0x172E5E0
	private void DrawStats() { }

	// RVA: 0x172EB28 Offset: 0x172EB28 VA: 0x172EB28
	private Transform GetStatContainer(StatsViews statView) { }

	// RVA: 0x172E930 Offset: 0x172E930 VA: 0x172E930
	private void PopulatePlayerStatsData() { }

	// RVA: 0x172FB78 Offset: 0x172FB78 VA: 0x172FB78
	private List<int> GetStatsPlayerList() { }

	// RVA: 0x172EB84 Offset: 0x172EB84 VA: 0x172EB84
	private Dictionary<int, StatContainer> GetTopFive(StatsViews statType) { }

	// RVA: 0x172FCE4 Offset: 0x172FCE4 VA: 0x172FCE4
	private Dictionary<int, StatContainer> GetPlayersStatsForModal(StatsViews statType) { }

	// RVA: 0x1730CD8 Offset: 0x1730CD8 VA: 0x1730CD8
	private void ShowStatModal(StatsViews statType) { }

	// RVA: 0x1730DA4 Offset: 0x1730DA4 VA: 0x1730DA4
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EC38 Offset: 0xE5EC38 VA: 0xE5EC38
	// RVA: 0x1730E14 Offset: 0x1730E14 VA: 0x1730E14
	private void <Awake>b__15_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EC48 Offset: 0xE5EC48 VA: 0xE5EC48
	// RVA: 0x1730E1C Offset: 0x1730E1C VA: 0x1730E1C
	private void <Awake>b__15_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EC58 Offset: 0xE5EC58 VA: 0xE5EC58
	// RVA: 0x1730E24 Offset: 0x1730E24 VA: 0x1730E24
	private void <Awake>b__15_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EC68 Offset: 0xE5EC68 VA: 0xE5EC68
	// RVA: 0x1730E2C Offset: 0x1730E2C VA: 0x1730E2C
	private void <Awake>b__15_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EC78 Offset: 0xE5EC78 VA: 0xE5EC78
	// RVA: 0x1730E34 Offset: 0x1730E34 VA: 0x1730E34
	private void <Awake>b__15_4() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EC88 Offset: 0xE5EC88 VA: 0xE5EC88
	// RVA: 0x1730E3C Offset: 0x1730E3C VA: 0x1730E3C
	private void <Awake>b__15_5() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EC98 Offset: 0xE5EC98 VA: 0xE5EC98
	// RVA: 0x1730E44 Offset: 0x1730E44 VA: 0x1730E44
	private void <Awake>b__15_6(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ECA8 Offset: 0xE5ECA8 VA: 0xE5ECA8
	// RVA: 0x1730E48 Offset: 0x1730E48 VA: 0x1730E48
	private void <Awake>b__15_7() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B768 Offset: 0xE3B768 VA: 0xE3B768
[Serializable]
