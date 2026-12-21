// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 567014-567103

internal static class SnapshotManager // TypeDefIndex: 11393
{
	// Methods

	// RVA: 0x2204598 Offset: 0x2204598 VA: 0x2204598
	internal static extern void SnapshotManager_FetchAll(HandleRef self, Types.DataSource data_source, SnapshotManager.FetchAllCallback callback, IntPtr callback_arg) { }

	// RVA: 0x2204648 Offset: 0x2204648 VA: 0x2204648
	internal static extern void SnapshotManager_ShowSelectUIOperation(HandleRef self, bool allow_create, bool allow_delete, uint max_snapshots, string title, SnapshotManager.SnapshotSelectUICallback callback, IntPtr callback_arg) { }

	// RVA: 0x220472C Offset: 0x220472C VA: 0x220472C
	internal static extern void SnapshotManager_Read(HandleRef self, IntPtr snapshot_metadata, SnapshotManager.ReadCallback callback, IntPtr callback_arg) { }

	// RVA: 0x22047DC Offset: 0x22047DC VA: 0x22047DC
	internal static extern void SnapshotManager_Commit(HandleRef self, IntPtr snapshot_metadata, IntPtr metadata_change, byte[] data, UIntPtr data_size, SnapshotManager.CommitCallback callback, IntPtr callback_arg) { }

	// RVA: 0x22048B8 Offset: 0x22048B8 VA: 0x22048B8
	internal static extern void SnapshotManager_Open(HandleRef self, Types.DataSource data_source, string file_name, Types.SnapshotConflictPolicy conflict_policy, SnapshotManager.OpenCallback callback, IntPtr callback_arg) { }

	// RVA: 0x2204994 Offset: 0x2204994 VA: 0x2204994
	internal static extern void SnapshotManager_ResolveConflict(HandleRef self, string conflict_id, IntPtr snapshot_metadata, IntPtr metadata_change, SnapshotManager.OpenCallback callback, IntPtr callback_arg) { }

	// RVA: 0x2204A70 Offset: 0x2204A70 VA: 0x2204A70
	internal static extern void SnapshotManager_ResolveConflict(HandleRef self, string conflict_id, IntPtr snapshot_metadata, IntPtr metadata_change, byte[] data, UIntPtr data_size, SnapshotManager.OpenCallback callback, IntPtr callback_arg) { }

	// RVA: 0x2204B70 Offset: 0x2204B70 VA: 0x2204B70
	internal static extern void SnapshotManager_ResolveConflict(HandleRef self, string conflict_id, IntPtr snapshot_metadata, SnapshotManager.OpenCallback callback, IntPtr callback_arg) { }

	// RVA: 0x2204C3C Offset: 0x2204C3C VA: 0x2204C3C
	internal static extern void SnapshotManager_Delete(HandleRef self, IntPtr snapshot_metadata) { }

	// RVA: 0x2204CCC Offset: 0x2204CCC VA: 0x2204CCC
	internal static extern void SnapshotManager_FetchAllResponse_Dispose(HandleRef self) { }

	// RVA: 0x2204D4C Offset: 0x2204D4C VA: 0x2204D4C
	internal static extern CommonErrorStatus.ResponseStatus SnapshotManager_FetchAllResponse_GetStatus(HandleRef self) { }

	// RVA: 0x2204DCC Offset: 0x2204DCC VA: 0x2204DCC
	internal static extern UIntPtr SnapshotManager_FetchAllResponse_GetData_Length(HandleRef self) { }

	// RVA: 0x2204E4C Offset: 0x2204E4C VA: 0x2204E4C
	internal static extern IntPtr SnapshotManager_FetchAllResponse_GetData_GetElement(HandleRef self, UIntPtr index) { }

	// RVA: 0x2204EDC Offset: 0x2204EDC VA: 0x2204EDC
	internal static extern void SnapshotManager_OpenResponse_Dispose(HandleRef self) { }

	// RVA: 0x2204F5C Offset: 0x2204F5C VA: 0x2204F5C
	internal static extern CommonErrorStatus.SnapshotOpenStatus SnapshotManager_OpenResponse_GetStatus(HandleRef self) { }

	// RVA: 0x2204FDC Offset: 0x2204FDC VA: 0x2204FDC
	internal static extern IntPtr SnapshotManager_OpenResponse_GetData(HandleRef self) { }

	// RVA: 0x220505C Offset: 0x220505C VA: 0x220505C
	internal static extern UIntPtr SnapshotManager_OpenResponse_GetConflictId(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x22050FC Offset: 0x22050FC VA: 0x22050FC
	internal static extern IntPtr SnapshotManager_OpenResponse_GetConflictOriginal(HandleRef self) { }

	// RVA: 0x220517C Offset: 0x220517C VA: 0x220517C
	internal static extern IntPtr SnapshotManager_OpenResponse_GetConflictUnmerged(HandleRef self) { }

	// RVA: 0x22051FC Offset: 0x22051FC VA: 0x22051FC
	internal static extern void SnapshotManager_CommitResponse_Dispose(HandleRef self) { }

	// RVA: 0x220527C Offset: 0x220527C VA: 0x220527C
	internal static extern CommonErrorStatus.ResponseStatus SnapshotManager_CommitResponse_GetStatus(HandleRef self) { }

	// RVA: 0x22052FC Offset: 0x22052FC VA: 0x22052FC
	internal static extern IntPtr SnapshotManager_CommitResponse_GetData(HandleRef self) { }

	// RVA: 0x220537C Offset: 0x220537C VA: 0x220537C
	internal static extern void SnapshotManager_ReadResponse_Dispose(HandleRef self) { }

	// RVA: 0x22053FC Offset: 0x22053FC VA: 0x22053FC
	internal static extern CommonErrorStatus.ResponseStatus SnapshotManager_ReadResponse_GetStatus(HandleRef self) { }

	// RVA: 0x220547C Offset: 0x220547C VA: 0x220547C
	internal static extern UIntPtr SnapshotManager_ReadResponse_GetData(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x220551C Offset: 0x220551C VA: 0x220551C
	internal static extern void SnapshotManager_SnapshotSelectUIResponse_Dispose(HandleRef self) { }

	// RVA: 0x220559C Offset: 0x220559C VA: 0x220559C
	internal static extern CommonErrorStatus.UIStatus SnapshotManager_SnapshotSelectUIResponse_GetStatus(HandleRef self) { }

	// RVA: 0x220561C Offset: 0x220561C VA: 0x220561C
	internal static extern IntPtr SnapshotManager_SnapshotSelectUIResponse_GetData(HandleRef self) { }
}

// Namespace: 
