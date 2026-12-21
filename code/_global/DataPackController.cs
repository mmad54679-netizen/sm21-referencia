// namespace: (global)
// kind: class
// source: dump.cs lines 466297-466399

public class DataPackController : MonoBehaviour // TypeDefIndex: 9013
{
	// Fields
	public static DataPackController instance; // 0x0
	private DataPackModal modal; // 0x18
	private DataPackState dataPackState; // 0x20
	private DataPackDownloader dataPackDownloader; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE3F670 Offset: 0xE3F670 VA: 0xE3F670
	private int <LoadedDataPackId>k__BackingField; // 0x30

	// Properties
	public int LoadedDataPackId { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE4F184 Offset: 0xE4F184 VA: 0xE4F184
	// RVA: 0x126CC80 Offset: 0x126CC80 VA: 0x126CC80
	public int get_LoadedDataPackId() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F194 Offset: 0xE4F194 VA: 0xE4F194
	// RVA: 0x126CC88 Offset: 0x126CC88 VA: 0x126CC88
	private void set_LoadedDataPackId(int value) { }

	// RVA: 0x126CC90 Offset: 0x126CC90 VA: 0x126CC90
	private void Awake() { }

	// RVA: 0x126CDB4 Offset: 0x126CDB4 VA: 0x126CDB4
	private void Init() { }

	// RVA: 0x126CEA0 Offset: 0x126CEA0 VA: 0x126CEA0
	public static DataPackController GetInstance() { }

	// RVA: 0x126CEF0 Offset: 0x126CEF0 VA: 0x126CEF0
	public void ApplyDefaultDataPack() { }

	// RVA: 0x126E6DC Offset: 0x126E6DC VA: 0x126E6DC
	public bool ShouldForceDataPackSelection() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4F1A4 Offset: 0xE4F1A4 VA: 0xE4F1A4
	// RVA: 0x126E764 Offset: 0x126E764 VA: 0x126E764
	public IEnumerator GetNamePackList() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4F208 Offset: 0xE4F208 VA: 0xE4F208
	// RVA: 0x126E800 Offset: 0x126E800 VA: 0x126E800
	public IEnumerator ChangeNamePackCoroutine(int packID, string packName, string packURL, DataPackModal dataPackModal) { }

	// RVA: 0x126E8C4 Offset: 0x126E8C4 VA: 0x126E8C4
	private void ShowLoadingScreen() { }

	// RVA: 0x126EA4C Offset: 0x126EA4C VA: 0x126EA4C
	public void SearchDataPack(string searchText, DataPackModal dataPackModal) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4F26C Offset: 0xE4F26C VA: 0xE4F26C
	// RVA: 0x126EDDC Offset: 0x126EDDC VA: 0x126EDDC
	public IEnumerator ReloadNamePack() { }

	// RVA: 0x126EE78 Offset: 0x126EE78 VA: 0x126EE78
	public void Print() { }

	// RVA: 0x126EE7C Offset: 0x126EE7C VA: 0x126EE7C
	public bool IsCorrectDataPackLoaded() { }

	// RVA: 0x126EF38 Offset: 0x126EF38 VA: 0x126EF38
	public bool IsDataPackOutOfDate() { }

	// RVA: 0x126EFFC Offset: 0x126EFFC VA: 0x126EFFC
	public string GetSelectedDataPackName() { }

	// RVA: 0x126F074 Offset: 0x126F074 VA: 0x126F074
	private void GetNamePackListCallback(UnityWebRequest response) { }

	// RVA: 0x126F65C Offset: 0x126F65C VA: 0x126F65C
	private void SearchDataPackCallback(UnityWebRequest response) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4F2D0 Offset: 0xE4F2D0 VA: 0xE4F2D0
	// RVA: 0x126F8A8 Offset: 0x126F8A8 VA: 0x126F8A8
	private IEnumerator ChangeNamePack(int packID, string packName, string packURL) { }

	// RVA: 0x126F968 Offset: 0x126F968 VA: 0x126F968
	public void ApplyDFLPack() { }

	// RVA: 0x126EF2C Offset: 0x126EF2C VA: 0x126EF2C
	private bool IsDataPackIdValid(int packId) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4F334 Offset: 0xE4F334 VA: 0xE4F334
	// RVA: 0x126FB1C Offset: 0x126FB1C VA: 0x126FB1C
	private IEnumerator DownloadAndLoadDataPack(int packId, string packName, string packURL) { }

	// RVA: 0x126FBDC Offset: 0x126FBDC VA: 0x126FBDC
	private void OnChangeNamePackSuccess(int packId, string packName, string packURL) { }

	// RVA: 0x126FF14 Offset: 0x126FF14 VA: 0x126FF14
	private void HideLoadingScreen() { }

	// RVA: 0x127005C Offset: 0x127005C VA: 0x127005C
	private void OnChangeNamePackError() { }

	// RVA: 0x12700DC Offset: 0x12700DC VA: 0x12700DC
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE396F8 Offset: 0xE396F8 VA: 0xE396F8
