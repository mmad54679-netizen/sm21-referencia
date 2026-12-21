using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class SnapshotMetadataChangeBuilder
{
	[PreserveSig]
	internal static extern void SnapshotMetadataChange_Builder_SetDescription(HandleRef self, string description);

	[PreserveSig]
	internal static extern IntPtr SnapshotMetadataChange_Builder_Construct();

	[PreserveSig]
	internal static extern void SnapshotMetadataChange_Builder_SetPlayedTime(HandleRef self, ulong played_time);

	[PreserveSig]
	internal static extern void SnapshotMetadataChange_Builder_SetCoverImageFromPngData(HandleRef self, byte[] png_data, UIntPtr png_data_size);

	[PreserveSig]
	internal static extern IntPtr SnapshotMetadataChange_Builder_Create(HandleRef self);

	[PreserveSig]
	internal static extern void SnapshotMetadataChange_Builder_Dispose(HandleRef self);
}
