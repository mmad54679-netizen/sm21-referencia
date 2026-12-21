// namespace: (global)
// kind: class
// source: dump.cs lines 466607-466677

public class DataPackDownloader : MonoBehaviour // TypeDefIndex: 9019
{
	// Fields
	private const short DownloadTimeout = 120;
	private const string DataPackCachePath = "/DataPacks";
	[CompilerGeneratedAttribute] // RVA: 0xE3F680 Offset: 0xE3F680 VA: 0xE3F680
	private bool <IsDownloading>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE3F690 Offset: 0xE3F690 VA: 0xE3F690
	private bool <Success>k__BackingField; // 0x19
	private int packId; // 0x1C
	private string packName; // 0x20
	private string packUrl; // 0x28
	private string cacheDirectoryPath; // 0x30

	// Properties
	public bool IsDownloading { get; set; }
	public bool Success { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE4F398 Offset: 0xE4F398 VA: 0xE4F398
	// RVA: 0x1271024 Offset: 0x1271024 VA: 0x1271024
	public bool get_IsDownloading() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F3A8 Offset: 0xE4F3A8 VA: 0xE4F3A8
	// RVA: 0x127102C Offset: 0x127102C VA: 0x127102C
	private void set_IsDownloading(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F3B8 Offset: 0xE4F3B8 VA: 0xE4F3B8
	// RVA: 0x1271038 Offset: 0x1271038 VA: 0x1271038
	public bool get_Success() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F3C8 Offset: 0xE4F3C8 VA: 0xE4F3C8
	// RVA: 0x1271040 Offset: 0x1271040 VA: 0x1271040
	private void set_Success(bool value) { }

	// RVA: 0x127104C Offset: 0x127104C VA: 0x127104C
	private void Start() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4F3D8 Offset: 0xE4F3D8 VA: 0xE4F3D8
	// RVA: 0x1270A4C Offset: 0x1270A4C VA: 0x1270A4C
	public IEnumerator DownloadAndLoadDataPack(int packId, string packName, string packURL) { }

	// RVA: 0x12710D8 Offset: 0x12710D8 VA: 0x12710D8
	private void InitRequest() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4F43C Offset: 0xE4F43C VA: 0xE4F43C
	// RVA: 0x12710E4 Offset: 0x12710E4 VA: 0x12710E4
	private IEnumerator DownloadDataPackThenCacheAndLoad() { }

	// RVA: 0x1271180 Offset: 0x1271180 VA: 0x1271180
	private void CacheDownloadedDataPack(string s) { }

	// RVA: 0x1271260 Offset: 0x1271260 VA: 0x1271260
	private void CreateDataPacksDirectoryIfRequired() { }

	// RVA: 0x1271334 Offset: 0x1271334 VA: 0x1271334
	private void ClearDataPacksDirectory() { }

	// RVA: 0x12714F0 Offset: 0x12714F0 VA: 0x12714F0
	private void SaveDataPackToDisk(ref string s) { }

	// RVA: 0x1270284 Offset: 0x1270284 VA: 0x1270284
	public bool AttemptToLoadFromCache(int packId) { }

	// RVA: 0x1271874 Offset: 0x1271874 VA: 0x1271874
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39748 Offset: 0xE39748 VA: 0xE39748
