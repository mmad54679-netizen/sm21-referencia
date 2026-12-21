// namespace: (global)
// kind: class
// source: dump.cs lines 509284-509399

public class DataPackModal : MonoBehaviour // TypeDefIndex: 9889
{
	// Fields
	private JObject jsonData; // 0x18
	private JObject topDataPackList; // 0x20
	private Dictionary<int, float> packUsage; // 0x28
	private Transform bottomPanel; // 0x30
	private GameObject infoPanel; // 0x38
	private GameObject helperRow; // 0x40
	private GameObject scrollView; // 0x48
	private GameObject fakeNamesPackBtn; // 0x50
	private GameObject createPackButton; // 0x58
	private GameObject loadingWaitGameObject; // 0x60
	private GameObject loadingWaitGameObjectText; // 0x68
	private GameObject loadingWaitGameObjectSpinners; // 0x70
	private GameObject loadingWaitRetryButton; // 0x78
	private GameObject dataPackDisclaimerText; // 0x80
	private GameObject searchBar; // 0x88

	// Methods

	// RVA: 0x127266C Offset: 0x127266C VA: 0x127266C
	private void Awake() { }

	// RVA: 0x127286C Offset: 0x127286C VA: 0x127286C
	public void DrawDataPackModal(bool allowedToClose, bool isNewGameFlow = False) { }

	// RVA: 0x126F268 Offset: 0x126F268 VA: 0x126F268
	public void DrawDataPackList(JObject jsonData) { }

	// RVA: 0x1272B48 Offset: 0x1272B48 VA: 0x1272B48
	private void SaveTopPackInfo(JObject jsonData) { }

	// RVA: 0x1273AF0 Offset: 0x1273AF0 VA: 0x1273AF0
	private float GetDataPackUsage(int dataPackId) { }

	// RVA: 0x126F880 Offset: 0x126F880 VA: 0x126F880
	public void DrawDataPackSearchResults(JObject jsonData) { }

	// RVA: 0x126F394 Offset: 0x126F394 VA: 0x126F394
	public void DrawInternetConnectionError(long errorCode = -1) { }

	// RVA: 0x126ED28 Offset: 0x126ED28 VA: 0x126ED28
	public void CloseLoadingBar() { }

	// RVA: 0x126E988 Offset: 0x126E988 VA: 0x126E988
	public void ShowLoadingScreen() { }

	// RVA: 0x126FFD4 Offset: 0x126FFD4 VA: 0x126FFD4
	public void HideLoadingScreen() { }

	// RVA: 0x1273B90 Offset: 0x1273B90 VA: 0x1273B90
	private void RetryConnection() { }

	// RVA: 0x1272670 Offset: 0x1272670 VA: 0x1272670
	private void InitUI() { }

	// RVA: 0x1273D04 Offset: 0x1273D04 VA: 0x1273D04
	private void GetUIComponents() { }

	// RVA: 0x12728A8 Offset: 0x12728A8 VA: 0x12728A8
	private void DrawDataPackModalText() { }

	// RVA: 0x1272A30 Offset: 0x1272A30 VA: 0x1272A30
	private void MakeDataPackModalClosableOrUncloseable(bool allowedToClose) { }

	// RVA: 0x1272E04 Offset: 0x1272E04 VA: 0x1272E04
	private void ClearList() { }

	// RVA: 0x1273FA0 Offset: 0x1273FA0 VA: 0x1273FA0
	private void ClearSearchBar() { }

	// RVA: 0x1272EF0 Offset: 0x1272EF0 VA: 0x1272EF0
	private void DrawDataPackList() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5B308 Offset: 0xE5B308 VA: 0xE5B308
	// RVA: 0x127403C Offset: 0x127403C VA: 0x127403C
	private IEnumerator DrawDataPackListRow(GameObject RowClone, DataPackMetaData metaData) { }

	// RVA: 0x12732DC Offset: 0x12732DC VA: 0x12732DC
	private void DrawFakeNamesDataPackButton() { }

	// RVA: 0x1273438 Offset: 0x1273438 VA: 0x1273438
	private void DrawCreateDataPackButton() { }

	// RVA: 0x1273678 Offset: 0x1273678 VA: 0x1273678
	private void DrawDataPackDisclaimerText() { }

	// RVA: 0x1273900 Offset: 0x1273900 VA: 0x1273900
	private void DrawDataPackSearchBar() { }

	// RVA: 0x12740EC Offset: 0x12740EC VA: 0x12740EC
	private void ClearSearchAndDisplayTopPacks() { }

	// RVA: 0x1274120 Offset: 0x1274120 VA: 0x1274120
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5B36C Offset: 0xE5B36C VA: 0xE5B36C
	// RVA: 0x1274190 Offset: 0x1274190 VA: 0x1274190
	private void <InitUI>b__26_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5B37C Offset: 0xE5B37C VA: 0xE5B37C
	// RVA: 0x1274194 Offset: 0x1274194 VA: 0x1274194
	private void <DrawFakeNamesDataPackButton>b__34_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5B38C Offset: 0xE5B38C VA: 0xE5B38C
	// RVA: 0x1274278 Offset: 0x1274278 VA: 0x1274278
	private void <DrawDataPackSearchBar>b__37_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5B39C Offset: 0xE5B39C VA: 0xE5B39C
	// RVA: 0x12743FC Offset: 0x12743FC VA: 0x12743FC
	private void <DrawDataPackSearchBar>b__37_1() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A538 Offset: 0xE3A538 VA: 0xE3A538
