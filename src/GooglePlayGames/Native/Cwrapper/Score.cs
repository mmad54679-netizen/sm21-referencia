using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class Score
{
	[PreserveSig]
	internal static extern ulong Score_Value(HandleRef self);

	[PreserveSig]
	internal static extern bool Score_Valid(HandleRef self);

	[PreserveSig]
	internal static extern ulong Score_Rank(HandleRef self);

	[PreserveSig]
	internal static extern void Score_Dispose(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr Score_Metadata(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
}
