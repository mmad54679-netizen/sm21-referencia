// namespace: (global)
// kind: class
// source: dump.cs lines 560073-560101

private class NativeSavedGameClient.Prefetcher // TypeDefIndex: 11146
{
	// Fields
	private readonly object mLock; // 0x10
	private bool mOriginalDataFetched; // 0x18
	private byte[] mOriginalData; // 0x20
	private bool mUnmergedDataFetched; // 0x28
	private byte[] mUnmergedData; // 0x30
	private Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback; // 0x38
	private readonly Action<byte[], byte[]> mDataFetchedCallback; // 0x40

	// Methods

	// RVA: 0x1DCA690 Offset: 0x1DCA690 VA: 0x1DCA690
	internal void .ctor(Action<byte[], byte[]> dataFetchedCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback) { }

	// RVA: 0x1DCAECC Offset: 0x1DCAECC VA: 0x1DCAECC
	internal void OnOriginalDataRead(SnapshotManager.ReadResponse readResponse) { }

	// RVA: 0x1DCB254 Offset: 0x1DCB254 VA: 0x1DCB254
	internal void OnUnmergedDataRead(SnapshotManager.ReadResponse readResponse) { }

	// RVA: 0x1DCB128 Offset: 0x1DCB128 VA: 0x1DCB128
	private void MaybeProceed() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D5F8 Offset: 0xE3D5F8 VA: 0xE3D5F8
[Serializable]
