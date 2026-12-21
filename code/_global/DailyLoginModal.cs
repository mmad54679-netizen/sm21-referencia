// namespace: (global)
// kind: class
// source: dump.cs lines 509176-509264

public class DailyLoginModal : MonoBehaviour // TypeDefIndex: 9887
{
	// Fields
	private const string DateFormat = "dd-MM-yyyy";
	private const int NumCells = 31;
	private const int MaxRewardDays = 25;
	private Transform calendar; // 0x18
	private Transform rewards; // 0x20
	private Transform rewardsList; // 0x28
	private Transform loadingPanel; // 0x30
	private List<Transform> injectedPrefabsPool; // 0x38
	private GameObject prefabLoggedInDay; // 0x40
	private GameObject prefabLoggedInActiveDay; // 0x48
	private GameObject prefabMissedDay; // 0x50
	private GameObject prefabBlankDay; // 0x58
	private Text title; // 0x60
	private Text rewardTitle; // 0x68
	private Text daysLoggedInText; // 0x70
	private Button closeButton; // 0x78
	private Image progressBar; // 0x80
	private List<int> claimedDays; // 0x88
	private int claimedDaysCount; // 0x90
	private DateTime currentDate; // 0x98
	private Dictionary<string, DailyLoginRewardsContents> rewardsData; // 0xA0
	public static bool DebugMode; // 0x0

	// Methods

	// RVA: 0x12BEB18 Offset: 0x12BEB18 VA: 0x12BEB18
	public void Awake() { }

	// RVA: 0x12BF064 Offset: 0x12BF064 VA: 0x12BF064
	public void Start() { }

	// RVA: 0x12BF18C Offset: 0x12BF18C VA: 0x12BF18C
	public static bool LaunchIfRequired() { }

	// RVA: 0x12BF0B8 Offset: 0x12BF0B8 VA: 0x12BF0B8
	private void StartServerRequest() { }

	// RVA: 0x12BF2C4 Offset: 0x12BF2C4 VA: 0x12BF2C4
	private void NewServerUpdateReceived(bool newRewardReceived) { }

	// RVA: 0x12BF328 Offset: 0x12BF328 VA: 0x12BF328
	private void AnalyticsHandler(bool newRewardReceived) { }

	// RVA: 0x12BEEA0 Offset: 0x12BEEA0 VA: 0x12BEEA0
	private void ProcessRequiredData() { }

	// RVA: 0x12BF090 Offset: 0x12BF090 VA: 0x12BF090
	private void SetStaticTexts() { }

	// RVA: 0x12BF570 Offset: 0x12BF570 VA: 0x12BF570
	private void DrawRewardTexts() { }

	// RVA: 0x12BF410 Offset: 0x12BF410 VA: 0x12BF410
	private void UpdateGeneralTexts() { }

	// RVA: 0x12BF3EC Offset: 0x12BF3EC VA: 0x12BF3EC
	public void Draw() { }

	// RVA: 0x12BFC44 Offset: 0x12BFC44 VA: 0x12BFC44
	private void DrawRewards() { }

	// RVA: 0x12BFD80 Offset: 0x12BFD80 VA: 0x12BFD80
	private void UpdateRewardTicks(int days) { }

	// RVA: 0x12BFD34 Offset: 0x12BFD34 VA: 0x12BFD34
	private void UpdateProgressBar(int days) { }

	// RVA: 0x12C002C Offset: 0x12C002C VA: 0x12C002C
	private void ClearInjectedPrefabs() { }

	// RVA: 0x12BFAE8 Offset: 0x12BFAE8 VA: 0x12BFAE8
	private void DrawDays() { }

	// RVA: 0x12C0150 Offset: 0x12C0150 VA: 0x12C0150
	private void InjectCellAccordingToLoggedInOnDay(Transform gridCell, int cellIndex, int daysInMonth) { }

	// RVA: 0x12BF0B4 Offset: 0x12BF0B4 VA: 0x12BF0B4
	private void SimulationLoadDebugPanelIfRequired() { }

	// RVA: 0x12C03D4 Offset: 0x12C03D4 VA: 0x12C03D4
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A528 Offset: 0xE3A528 VA: 0xE3A528
[Serializable]
