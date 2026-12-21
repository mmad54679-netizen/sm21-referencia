// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 564218-564273

internal class SnapshotManager // TypeDefIndex: 11282
{
	// Fields
	private readonly GameServices mServices; // 0x10

	// Methods

	// RVA: 0x1CDEFD4 Offset: 0x1CDEFD4 VA: 0x1CDEFD4
	internal void .ctor(GameServices services) { }

	// RVA: 0x1CDF044 Offset: 0x1CDF044 VA: 0x1CDF044
	internal void FetchAll(Types.DataSource source, Action<SnapshotManager.FetchAllResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE643A0 Offset: 0xE643A0 VA: 0xE643A0
	// RVA: 0x1CDED2C Offset: 0x1CDED2C VA: 0x1CDED2C
	internal static void InternalFetchAllCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CDF168 Offset: 0x1CDF168 VA: 0x1CDF168
	internal void SnapshotSelectUI(bool allowCreate, bool allowDelete, uint maxSnapshots, string uiTitle, Action<SnapshotManager.SnapshotSelectUIResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE64404 Offset: 0xE64404 VA: 0xE64404
	// RVA: 0x1CDEDB4 Offset: 0x1CDEDB4 VA: 0x1CDEDB4
	internal static void InternalSnapshotSelectUICallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CDF2C0 Offset: 0x1CDF2C0 VA: 0x1CDF2C0
	internal void Open(string fileName, Types.DataSource source, Types.SnapshotConflictPolicy conflictPolicy, Action<SnapshotManager.OpenResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE64468 Offset: 0xE64468 VA: 0xE64468
	// RVA: 0x1CDEE3C Offset: 0x1CDEE3C VA: 0x1CDEE3C
	internal static void InternalOpenCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CDF424 Offset: 0x1CDF424 VA: 0x1CDF424
	internal void Commit(NativeSnapshotMetadata metadata, NativeSnapshotMetadataChange metadataChange, byte[] updatedData, Action<SnapshotManager.CommitResponse> callback) { }

	// RVA: 0x1CDF5D8 Offset: 0x1CDF5D8 VA: 0x1CDF5D8
	internal void Resolve(NativeSnapshotMetadata metadata, NativeSnapshotMetadataChange metadataChange, string conflictId, Action<SnapshotManager.OpenResponse> callback) { }

	// RVA: 0x1CDF77C Offset: 0x1CDF77C VA: 0x1CDF77C
	internal void Resolve(NativeSnapshotMetadata metadata, NativeSnapshotMetadataChange metadataChange, string conflictId, byte[] updatedData, Action<SnapshotManager.OpenResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE644CC Offset: 0xE644CC VA: 0xE644CC
	// RVA: 0x1CDEEC4 Offset: 0x1CDEEC4 VA: 0x1CDEEC4
	internal static void InternalCommitCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CDF964 Offset: 0x1CDF964 VA: 0x1CDF964
	internal void Delete(NativeSnapshotMetadata metadata) { }

	// RVA: 0x1CDFA00 Offset: 0x1CDFA00 VA: 0x1CDFA00
	internal void Read(NativeSnapshotMetadata metadata, Action<SnapshotManager.ReadResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE64530 Offset: 0xE64530 VA: 0xE64530
	// RVA: 0x1CDEF4C Offset: 0x1CDEF4C VA: 0x1CDEF4C
	internal static void InternalReadCallback(IntPtr response, IntPtr data) { }
}

// Namespace: 
