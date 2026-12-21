using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class SnapshotMetadata
{
	[PreserveSig]
	internal static extern void SnapshotMetadata_Dispose(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr SnapshotMetadata_CoverImageURL(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern UIntPtr SnapshotMetadata_Description(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern bool SnapshotMetadata_IsOpen(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr SnapshotMetadata_FileName(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern bool SnapshotMetadata_Valid(HandleRef self);

	[PreserveSig]
	internal static extern long SnapshotMetadata_PlayedTime(HandleRef self);

	[PreserveSig]
	internal static extern long SnapshotMetadata_LastModifiedTime(HandleRef self);
}
