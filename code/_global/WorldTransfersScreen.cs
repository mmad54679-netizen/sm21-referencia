// namespace: (global)
// kind: class
// source: dump.cs lines 536663-536825

public class WorldTransfersScreen : MonoBehaviour // TypeDefIndex: 10552
{
	// Fields
	private int currentPage; // 0x18
	private int pageCount; // 0x1C
	private int totalPages; // 0x20
	private List<int> playersAlreadyAdded; // 0x28
	private int numberPerPage; // 0x30
	private int rowCountPerPage; // 0x34
	private List<int> countries; // 0x38
	private List<ChosenLeague> loadedLeagues; // 0x40
	private int countryIndex; // 0x48
	private GameObject countryDropdownObj; // 0x50
	private GameObject leagueDropdownObj; // 0x58
	private Transform optionsBar; // 0x60
	private Transform container; // 0x68
	private Transform panel; // 0x70
	private Transform helperRow; // 0x78
	private Transform noResultsRow; // 0x80
	private Transform tableHeader; // 0x88
	private Dropdown countryDropdown; // 0x90
	private Dropdown leagueDropdown; // 0x98
	private TransferSearch transferSearch; // 0xA0
	private Dictionary<int, PlayerData> transferPlayers; // 0xA8
	private IEnumerable<Transfer> TopTransfers; // 0xB0
	private Dictionary<int, Transform> playerRows; // 0xB8
	private Dictionary<int, Transfer> playerTransfers; // 0xC0
	private WorldTransfersScreen.Column lastPlayerColumnNameThatWasSorted; // 0xC8
	private bool sortTableAscending; // 0xCC

	// Methods

	// RVA: 0x1596560 Offset: 0x1596560 VA: 0x1596560
	public void Awake() { }

	// RVA: 0x15966A4 Offset: 0x15966A4 VA: 0x15966A4
	private void Translate() { }

	// RVA: 0x1596AE0 Offset: 0x1596AE0 VA: 0x1596AE0
	private void OnEnable() { }

	// RVA: 0x1596DA4 Offset: 0x1596DA4 VA: 0x1596DA4
	private void OnDisable() { }

	// RVA: 0x1596E38 Offset: 0x1596E38 VA: 0x1596E38
	private void HideDropdowns() { }

	// RVA: 0x1596B7C Offset: 0x1596B7C VA: 0x1596B7C
	public void SetupPage() { }

	// RVA: 0x1597FE4 Offset: 0x1597FE4 VA: 0x1597FE4
	private void SetupDropdowns() { }

	// RVA: 0x1596E94 Offset: 0x1596E94 VA: 0x1596E94
	private void DrawPage() { }

	// RVA: 0x1598920 Offset: 0x1598920 VA: 0x1598920
	private void SortTableByColumn(WorldTransfersScreen.Column columnName) { }

	// RVA: 0x15980D4 Offset: 0x15980D4 VA: 0x15980D4
	private void DrawPlayerRow(Transfer transfer) { }

	// RVA: 0x1598F1C Offset: 0x1598F1C VA: 0x1598F1C
	private void SetPageButtonsPanel() { }

	// RVA: 0x1599230 Offset: 0x1599230 VA: 0x1599230
	private void DrawPage(int pageModifier = 0) { }

	// RVA: 0x1597814 Offset: 0x1597814 VA: 0x1597814
	private void InitialiseCountryFilter() { }

	// RVA: 0x1599348 Offset: 0x1599348 VA: 0x1599348
	private void UpdateCountryFilter(int value) { }

	// RVA: 0x1597C60 Offset: 0x1597C60 VA: 0x1597C60
	private void InitialiseLeagueFilter() { }

	// RVA: 0x15995B0 Offset: 0x15995B0 VA: 0x15995B0
	private void UpdateLeagueFilter(int value) { }

	// RVA: 0x159976C Offset: 0x159976C VA: 0x159976C
	public string getTransferCostText(int value) { }

	// RVA: 0x1599830 Offset: 0x1599830 VA: 0x1599830
	private void DrawPlayerRow(GameObject row, int playerID) { }

	// RVA: 0x1599834 Offset: 0x1599834 VA: 0x1599834
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE603A0 Offset: 0xE603A0 VA: 0xE603A0
	// RVA: 0x1599908 Offset: 0x1599908 VA: 0x1599908
	private void <SetupPage>b__32_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE603B0 Offset: 0xE603B0 VA: 0xE603B0
	// RVA: 0x1599A40 Offset: 0x1599A40 VA: 0x1599A40
	private void <SetupPage>b__32_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE603C0 Offset: 0xE603C0 VA: 0xE603C0
	// RVA: 0x1599B78 Offset: 0x1599B78 VA: 0x1599B78
	private void <SetupDropdowns>b__33_0(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE603D0 Offset: 0xE603D0 VA: 0xE603D0
	// RVA: 0x1599C58 Offset: 0x1599C58 VA: 0x1599C58
	private void <SetupDropdowns>b__33_1(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE603E0 Offset: 0xE603E0 VA: 0xE603E0
	// RVA: 0x1599D4C Offset: 0x1599D4C VA: 0x1599D4C
	private void <DrawPage>b__34_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE603F0 Offset: 0xE603F0 VA: 0xE603F0
	// RVA: 0x1599D54 Offset: 0x1599D54 VA: 0x1599D54
	private void <DrawPage>b__34_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60400 Offset: 0xE60400 VA: 0xE60400
	// RVA: 0x1599D5C Offset: 0x1599D5C VA: 0x1599D5C
	private void <DrawPage>b__34_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60410 Offset: 0xE60410 VA: 0xE60410
	// RVA: 0x1599D64 Offset: 0x1599D64 VA: 0x1599D64
	private void <DrawPage>b__34_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60420 Offset: 0xE60420 VA: 0xE60420
	// RVA: 0x1599D6C Offset: 0x1599D6C VA: 0x1599D6C
	private void <DrawPage>b__34_4() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60430 Offset: 0xE60430 VA: 0xE60430
	// RVA: 0x1599D74 Offset: 0x1599D74 VA: 0x1599D74
	private void <DrawPage>b__34_5() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60440 Offset: 0xE60440 VA: 0xE60440
	// RVA: 0x1599D7C Offset: 0x1599D7C VA: 0x1599D7C
	private void <DrawPage>b__34_6() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60450 Offset: 0xE60450 VA: 0xE60450
	// RVA: 0x1599D84 Offset: 0x1599D84 VA: 0x1599D84
	private void <DrawPage>b__34_7() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60460 Offset: 0xE60460 VA: 0xE60460
	// RVA: 0x1599D8C Offset: 0x1599D8C VA: 0x1599D8C
	private int <SortTableByColumn>b__35_1(int key) { }

	[CompilerGeneratedAttribute] // RVA: 0xE60470 Offset: 0xE60470 VA: 0xE60470
	// RVA: 0x1599E00 Offset: 0x1599E00 VA: 0x1599E00
	private string <SortTableByColumn>b__35_5(int key) { }

	[CompilerGeneratedAttribute] // RVA: 0xE60480 Offset: 0xE60480 VA: 0xE60480
	// RVA: 0x1599E78 Offset: 0x1599E78 VA: 0x1599E78
	private string <SortTableByColumn>b__35_6(int key) { }

	[CompilerGeneratedAttribute] // RVA: 0xE60490 Offset: 0xE60490 VA: 0xE60490
	// RVA: 0x1599EF0 Offset: 0x1599EF0 VA: 0x1599EF0
	private DateTime <SortTableByColumn>b__35_7(int key) { }

	[CompilerGeneratedAttribute] // RVA: 0xE604A0 Offset: 0xE604A0 VA: 0xE604A0
	// RVA: 0x1599F64 Offset: 0x1599F64 VA: 0x1599F64
	private void <SetPageButtonsPanel>b__37_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE604B0 Offset: 0xE604B0 VA: 0xE604B0
	// RVA: 0x1599F74 Offset: 0x1599F74 VA: 0x1599F74
	private void <SetPageButtonsPanel>b__37_1() { }
}

// Namespace: 
