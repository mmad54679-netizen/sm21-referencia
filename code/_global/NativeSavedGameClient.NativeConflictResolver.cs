// namespace: (global)
// kind: class
// source: dump.cs lines 560042-560072

private class NativeSavedGameClient.NativeConflictResolver : IConflictResolver // TypeDefIndex: 11145
{
	// Fields
	private readonly SnapshotManager mManager; // 0x10
	private readonly string mConflictId; // 0x18
	private readonly NativeSnapshotMetadata mOriginal; // 0x20
	private readonly NativeSnapshotMetadata mUnmerged; // 0x28
	private readonly Action<SavedGameRequestStatus, ISavedGameMetadata> mCompleteCallback; // 0x30
	private readonly Action mRetryFileOpen; // 0x38

	// Methods

	// RVA: 0x1DCA58C Offset: 0x1DCA58C VA: 0x1DCA58C
	internal void .ctor(SnapshotManager manager, string conflictId, NativeSnapshotMetadata original, NativeSnapshotMetadata unmerged, Action<SavedGameRequestStatus, ISavedGameMetadata> completeCallback, Action retryOpen) { }

	// RVA: 0x1DCA890 Offset: 0x1DCA890 VA: 0x1DCA890 Slot: 5
	public void ResolveConflict(ISavedGameMetadata chosenMetadata, SavedGameMetadataUpdate metadataUpdate, byte[] updatedData) { }

	// RVA: 0x1DCAB7C Offset: 0x1DCAB7C VA: 0x1DCAB7C Slot: 4
	public void ChooseMetadata(ISavedGameMetadata chosenMetadata) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69CB8 Offset: 0xE69CB8 VA: 0xE69CB8
	// RVA: 0x1DCAD14 Offset: 0x1DCAD14 VA: 0x1DCAD14
	private void <ResolveConflict>b__7_0(SnapshotManager.OpenResponse response) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69CC8 Offset: 0xE69CC8 VA: 0xE69CC8
	// RVA: 0x1DCADF0 Offset: 0x1DCADF0 VA: 0x1DCADF0
	private void <ChooseMetadata>b__8_0(SnapshotManager.OpenResponse response) { }
}

// Namespace: 
