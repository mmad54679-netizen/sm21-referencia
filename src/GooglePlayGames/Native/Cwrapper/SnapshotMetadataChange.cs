using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class SnapshotMetadataChange
{
	[PreserveSig]
	internal static extern UIntPtr SnapshotMetadataChange_Description(HandleRef self, [In][Out] char[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern IntPtr SnapshotMetadataChange_Image(HandleRef self);

	[PreserveSig]
	internal static extern bool SnapshotMetadataChange_PlayedTimeIsChanged(HandleRef self);

	[PreserveSig]
	internal static extern bool SnapshotMetadataChange_Valid(HandleRef self);

	[PreserveSig]
	internal static extern ulong SnapshotMetadataChange_PlayedTime(HandleRef self);

	[PreserveSig]
	internal static extern void SnapshotMetadataChange_Dispose(HandleRef self);

	[PreserveSig]
	internal static extern bool SnapshotMetadataChange_ImageIsChanged(HandleRef self);

	[PreserveSig]
	internal static extern bool SnapshotMetadataChange_DescriptionIsChanged(HandleRef self);
}
