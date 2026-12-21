// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 567254-567277

internal static class SnapshotMetadataChangeBuilder // TypeDefIndex: 11401
{
	// Methods

	// RVA: 0x2207018 Offset: 0x2207018 VA: 0x2207018
	internal static extern void SnapshotMetadataChange_Builder_SetDescription(HandleRef self, string description) { }

	// RVA: 0x22070BC Offset: 0x22070BC VA: 0x22070BC
	internal static extern IntPtr SnapshotMetadataChange_Builder_Construct() { }

	// RVA: 0x2207130 Offset: 0x2207130 VA: 0x2207130
	internal static extern void SnapshotMetadataChange_Builder_SetPlayedTime(HandleRef self, ulong played_time) { }

	// RVA: 0x22071C0 Offset: 0x22071C0 VA: 0x22071C0
	internal static extern void SnapshotMetadataChange_Builder_SetCoverImageFromPngData(HandleRef self, byte[] png_data, UIntPtr png_data_size) { }

	// RVA: 0x2207260 Offset: 0x2207260 VA: 0x2207260
	internal static extern IntPtr SnapshotMetadataChange_Builder_Create(HandleRef self) { }

	// RVA: 0x22072E0 Offset: 0x22072E0 VA: 0x22072E0
	internal static extern void SnapshotMetadataChange_Builder_Dispose(HandleRef self) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
