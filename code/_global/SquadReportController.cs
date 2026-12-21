// namespace: (global)
// kind: class
// source: dump.cs lines 538022-538169

public class SquadReportController : MonoBehaviour // TypeDefIndex: 10592
{
	// Fields
	private Dictionary<SquadReportController.SquadTab, GameObject> tabButtons; // 0x18
	private Dictionary<SquadReportController.SquadTab, GameObject> tabContent; // 0x20
	public GameObject squadReportsNavBar; // 0x28
	private List<int> InjuredPlayers; // 0x30
	private List<int> SuspendedPlayers; // 0x38
	private List<int> ContractPlayers; // 0x40
	private List<int> ConcernedPlayers; // 0x48
	private List<int> Top3Players; // 0x50
	private List<int> ImprovedPlayers; // 0x58
	private List<int> youngPlayerpotential; // 0x60
	public GameObject OverviewObj; // 0x68
	public GameObject InjurySuspensionObj; // 0x70
	public GameObject ConcernsObj; // 0x78
	public GameObject ContractObj; // 0x80
	public GameObject RatingsObj; // 0x88
	public GameObject YouthObj; // 0x90
	public GameObject OverTabBtn; // 0x98
	public GameObject InjTabBtn; // 0xA0
	public GameObject ConcernsTabBtn; // 0xA8
	public GameObject ContractsTabBtn; // 0xB0
	public GameObject RatTabBtn; // 0xB8
	public GameObject YouthTabBtn; // 0xC0
	[HeaderAttribute] // RVA: 0xE47900 Offset: 0xE47900 VA: 0xE47900
	public GameObject concerntHelpers; // 0xC8
	public GameObject concernParent; // 0xD0
	public GameObject issuetHelpers; // 0xD8
	public GameObject issueParent; // 0xE0
	[HeaderAttribute] // RVA: 0xE47938 Offset: 0xE47938 VA: 0xE47938
	public GameObject injuriesHelper; // 0xE8
	public GameObject injuryParent; // 0xF0
	[HeaderAttribute] // RVA: 0xE47970 Offset: 0xE47970 VA: 0xE47970
	public GameObject suspenHelper; // 0xF8
	public GameObject suspenParent; // 0x100
	[HeaderAttribute] // RVA: 0xE479A8 Offset: 0xE479A8 VA: 0xE479A8
	public GameObject contractHelper; // 0x108
	public GameObject contractParent; // 0x110
	[HeaderAttribute] // RVA: 0xE479E0 Offset: 0xE479E0 VA: 0xE479E0
	public GameObject ratingsHelper; // 0x118
	public GameObject ratingsParent; // 0x120
	[HeaderAttribute] // RVA: 0xE47A18 Offset: 0xE47A18 VA: 0xE47A18
	public GameObject youthParent; // 0x128
	public GameObject youthHelper; // 0x130
	[HeaderAttribute] // RVA: 0xE47A50 Offset: 0xE47A50 VA: 0xE47A50
	public GameObject TopPlayer1; // 0x138
	public GameObject TopPlayer2; // 0x140
	public GameObject TopPlayer3; // 0x148
	[HeaderAttribute] // RVA: 0xE47A88 Offset: 0xE47A88 VA: 0xE47A88
	public Text squadSize; // 0x150
	public Text squadSizeValue; // 0x158
	public Text squadAvgAge; // 0x160
	public Text squadAvgAgeVal; // 0x168
	public Text squadAvgRat; // 0x170
	public Text squadAvgRatValue; // 0x178
	public Text squadAvgValue; // 0x180
	public Text squadAvgValValue; // 0x188
	public Text squadTotalVal; // 0x190
	public Text squadTotalValValue; // 0x198
	public short managedClubID; // 0x1A0
	public ManagedClub club; // 0x1A8
	private Scout tempScout; // 0x1B0
	private int comparisonRatingFactor; // 0x1B8
	private int comparisonRatingFactorPotential; // 0x1BC
	private bool drawnContracts; // 0x1C0
	private bool drawnInjuries; // 0x1C1
	private bool drawnConcerns; // 0x1C2
	private bool drawnRatings; // 0x1C3
	private bool drawnYouth; // 0x1C4
	private bool drawOnce; // 0x1C5

	// Methods

	// RVA: 0x18A4578 Offset: 0x18A4578 VA: 0x18A4578
	private void Start() { }

	// RVA: 0x18A5058 Offset: 0x18A5058 VA: 0x18A5058
	private void OnEnable() { }

	// RVA: 0x18A4FC0 Offset: 0x18A4FC0 VA: 0x18A4FC0
	private void refreshScreen() { }

	// RVA: 0x18A5068 Offset: 0x18A5068 VA: 0x18A5068
	private void ResetScreen() { }

	// RVA: 0x18A45A8 Offset: 0x18A45A8 VA: 0x18A45A8
	private void SetUpTabsBtnAndObj() { }

	// RVA: 0x18A7EF0 Offset: 0x18A7EF0 VA: 0x18A7EF0
	private void SwitchTab(SquadReportController.SquadTab selectedTab) { }

	// RVA: 0x18A6524 Offset: 0x18A6524 VA: 0x18A6524
	private void DrawSquadReport() { }

	// RVA: 0x18AA634 Offset: 0x18AA634 VA: 0x18AA634
	private void DrawPositiveNegativePoint(bool positive, string TextDisplay) { }

	// RVA: 0x18A8674 Offset: 0x18A8674 VA: 0x18A8674
	private void PopulatePlayerConcerns() { }

	// RVA: 0x18A8CAC Offset: 0x18A8CAC VA: 0x18A8CAC
	private void PopulateInjuredPlayers() { }

	// RVA: 0x18A99B4 Offset: 0x18A99B4 VA: 0x18A99B4
	private void PopulateContracts() { }

	// RVA: 0x18A9E7C Offset: 0x18A9E7C VA: 0x18A9E7C
	private void PopulateYouthRatings() { }

	// RVA: 0x18A9590 Offset: 0x18A9590 VA: 0x18A9590
	private void PopulatePlayerRatings() { }

	// RVA: 0x18A90D4 Offset: 0x18A90D4 VA: 0x18A90D4
	private void PopulateSuspensions() { }

	// RVA: 0x18AA7E4 Offset: 0x18AA7E4 VA: 0x18AA7E4
	public static Dictionary<int, float> GetPlayerChanges() { }

	// RVA: 0x18AABA4 Offset: 0x18AABA4 VA: 0x18AABA4
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60810 Offset: 0xE60810 VA: 0xE60810
	// RVA: 0x18AACD0 Offset: 0x18AACD0 VA: 0x18AACD0
	private void <SetUpTabsBtnAndObj>b__65_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60820 Offset: 0xE60820 VA: 0xE60820
	// RVA: 0x18AACD8 Offset: 0x18AACD8 VA: 0x18AACD8
	private void <SetUpTabsBtnAndObj>b__65_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60830 Offset: 0xE60830 VA: 0xE60830
	// RVA: 0x18AACE0 Offset: 0x18AACE0 VA: 0x18AACE0
	private void <SetUpTabsBtnAndObj>b__65_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60840 Offset: 0xE60840 VA: 0xE60840
	// RVA: 0x18AACE8 Offset: 0x18AACE8 VA: 0x18AACE8
	private void <SetUpTabsBtnAndObj>b__65_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60850 Offset: 0xE60850 VA: 0xE60850
	// RVA: 0x18AACF0 Offset: 0x18AACF0 VA: 0x18AACF0
	private void <SetUpTabsBtnAndObj>b__65_4() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60860 Offset: 0xE60860 VA: 0xE60860
	// RVA: 0x18AACF8 Offset: 0x18AACF8 VA: 0x18AACF8
	private void <SetUpTabsBtnAndObj>b__65_5() { }
}

// Namespace: 
