// namespace: GooglePlayGames.Native
// kind: class
// source: dump.cs lines 561032-561064

internal class UnsupportedSavedGamesClient : ISavedGameClient // TypeDefIndex: 11189
{
	// Fields
	private readonly string mMessage; // 0x10

	// Methods

	// RVA: 0x1CE3CBC Offset: 0x1CE3CBC VA: 0x1CE3CBC
	public void .ctor(string message) { }

	// RVA: 0x1CE3D2C Offset: 0x1CE3D2C VA: 0x1CE3D2C Slot: 4
	public void OpenWithAutomaticConflictResolution(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, Action<SavedGameRequestStatus, ISavedGameMetadata> callback) { }

	// RVA: 0x1CE3D98 Offset: 0x1CE3D98 VA: 0x1CE3D98 Slot: 5
	public void OpenWithManualConflictResolution(string filename, DataSource source, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback) { }

	// RVA: 0x1CE3E04 Offset: 0x1CE3E04 VA: 0x1CE3E04 Slot: 6
	public void ReadBinaryData(ISavedGameMetadata metadata, Action<SavedGameRequestStatus, byte[]> completedCallback) { }

	// RVA: 0x1CE3E70 Offset: 0x1CE3E70 VA: 0x1CE3E70 Slot: 7
	public void ShowSelectSavedGameUI(string uiTitle, uint maxDisplayedSavedGames, bool showCreateSaveUI, bool showDeleteSaveUI, Action<SelectUIStatus, ISavedGameMetadata> callback) { }

	// RVA: 0x1CE3EDC Offset: 0x1CE3EDC VA: 0x1CE3EDC Slot: 8
	public void CommitUpdate(ISavedGameMetadata metadata, SavedGameMetadataUpdate updateForMetadata, byte[] updatedBinaryData, Action<SavedGameRequestStatus, ISavedGameMetadata> callback) { }

	// RVA: 0x1CE3F48 Offset: 0x1CE3F48 VA: 0x1CE3F48 Slot: 9
	public void FetchAllSavedGames(DataSource source, Action<SavedGameRequestStatus, List<ISavedGameMetadata>> callback) { }

	// RVA: 0x1CE3FB4 Offset: 0x1CE3FB4 VA: 0x1CE3FB4 Slot: 10
	public void Delete(ISavedGameMetadata metadata) { }
}

// Namespace: GooglePlayGames.Native.Android
