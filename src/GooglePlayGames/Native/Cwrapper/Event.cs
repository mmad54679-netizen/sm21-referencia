using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class Event
{
	[PreserveSig]
	internal static extern ulong Event_Count(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr Event_Description(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern UIntPtr Event_ImageUrl(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern Types.EventVisibility Event_Visibility(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr Event_Id(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern bool Event_Valid(HandleRef self);

	[PreserveSig]
	internal static extern void Event_Dispose(HandleRef self);

	[PreserveSig]
	internal static extern IntPtr Event_Copy(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr Event_Name(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
}
