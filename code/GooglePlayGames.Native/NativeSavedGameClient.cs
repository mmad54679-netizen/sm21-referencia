// namespace: GooglePlayGames.Native
// kind: class
// source: dump.cs lines 559960-560041

internal class NativeSavedGameClient : ISavedGameClient // TypeDefIndex: 11144
{
	// Fields
	private static readonly Regex ValidFilenameRegex; // 0x0
	private readonly SnapshotManager mSnapshotManager; // 0x10

	// Methods

	// RVA: 0x1DC8320 Offset: 0x1DC8320 VA: 0x1DC8320
	internal void .ctor(SnapshotManager manager) { }

	// RVA: 0x1DC8390 Offset: 0x1DC8390 VA: 0x1DC8390
	public void OpenWithAutomaticConflictResolution(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback) { }

	// RVA: 0x1DC880C Offset: 0x1DC880C VA: 0x1DC880C Slot: 4
	public void OpenWithAutomaticConflictResolution(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback) { }

	// RVA: 0x1DC8598 Offset: 0x1DC8598 VA: 0x1DC8598
	private ConflictCallback ToOnGameThread(ConflictCallback conflictCallback) { }

	// RVA: 0x1DC8824 Offset: 0x1DC8824 VA: 0x1DC8824 Slot: 5
	public void OpenWithManualConflictResolution(string filename, DataSource source, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback) { }

	// RVA: 0x1DC86C0 Offset: 0x1DC86C0 VA: 0x1DC86C0
	private void InternalOpen(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback) { }

	// RVA: 0x1DC8A98 Offset: 0x1DC8A98 VA: 0x1DC8A98 Slot: 6
	public void ReadBinaryData(ISavedGameMetadata metadata, Action<SavedGameRequestStatus, byte[]> completedCallback) { }

	// RVA: 0x1DC8CB8 Offset: 0x1DC8CB8 VA: 0x1DC8CB8 Slot: 7
	public void ShowSelectSavedGameUI(string uiTitle, uint maxDisplayedSavedGames, bool showCreateSaveUI, bool showDeleteSaveUI, Action<SelectUIStatus, ISavedGameMetadata> callback) { }

	// RVA: 0x1DC8E7C Offset: 0x1DC8E7C VA: 0x1DC8E7C Slot: 8
	public void CommitUpdate(ISavedGameMetadata metadata, SavedGameMetadataUpdate updateForMetadata, byte[] updatedBinaryData, Action<SavedGameRequestStatus, ISavedGameMetadata> callback) { }

	// RVA: 0x1DC923C Offset: 0x1DC923C VA: 0x1DC923C Slot: 9
	public void FetchAllSavedGames(DataSource source, Action<SavedGameRequestStatus, List<ISavedGameMetadata>> callback) { }

	// RVA: 0x1DC9368 Offset: 0x1DC9368 VA: 0x1DC9368 Slot: 10
	public void Delete(ISavedGameMetadata metadata) { }

	// RVA: 0x1DC8630 Offset: 0x1DC8630 VA: 0x1DC8630
	internal static bool IsValidFilename(string filename) { }

	// RVA: 0x1DC941C Offset: 0x1DC941C VA: 0x1DC941C
	private static Types.SnapshotConflictPolicy AsConflictPolicy(ConflictResolutionStrategy strategy) { }

	// RVA: 0x1DC94E0 Offset: 0x1DC94E0 VA: 0x1DC94E0
	private static SavedGameRequestStatus AsRequestStatus(CommonErrorStatus.SnapshotOpenStatus status) { }

	// RVA: 0x1DC89C8 Offset: 0x1DC89C8 VA: 0x1DC89C8
	private static Types.DataSource AsDataSource(DataSource source) { }

	// RVA: 0x1DC95B8 Offset: 0x1DC95B8 VA: 0x1DC95B8
	private static SavedGameRequestStatus AsRequestStatus(CommonErrorStatus.ResponseStatus status) { }

	// RVA: 0x1DC9708 Offset: 0x1DC9708 VA: 0x1DC9708
	private static SelectUIStatus AsUIStatus(CommonErrorStatus.UIStatus uiStatus) { }

	// RVA: 0x1DC9118 Offset: 0x1DC9118 VA: 0x1DC9118
	private static NativeSnapshotMetadataChange AsMetadataChange(SavedGameMetadataUpdate update) { }

	// RVA: -1 Offset: -1
	private static Action<T1, T2> ToOnGameThread<T1, T2>(Action<T1, T2> toConvert) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2544DC0 Offset: 0x2544DC0 VA: 0x2544DC0
	|-NativeSavedGameClient.ToOnGameThread<SavedGameRequestStatus, ISavedGameMetadata>
	|-NativeSavedGameClient.ToOnGameThread<SavedGameRequestStatus, byte[]>
	|-NativeSavedGameClient.ToOnGameThread<SavedGameRequestStatus, List<ISavedGameMetadata>>
	|-NativeSavedGameClient.ToOnGameThread<SelectUIStatus, ISavedGameMetadata>
	|-NativeSavedGameClient.ToOnGameThread<Int32Enum, object>
	|
	|-RVA: 0x2544E68 Offset: 0x2544E68 VA: 0x2544E68
	|-NativeSavedGameClient.ToOnGameThread<object, object>
	*/

	// RVA: 0x1DC9990 Offset: 0x1DC9990 VA: 0x1DC9990
	private static void .cctor() { }
}

// Namespace: 
