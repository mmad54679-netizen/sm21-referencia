using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class RealTimeRoom
{
	[PreserveSig]
	internal static extern Types.RealTimeRoomStatus RealTimeRoom_Status(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr RealTimeRoom_Description(HandleRef self, [In][Out] char[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern uint RealTimeRoom_Variant(HandleRef self);

	[PreserveSig]
	internal static extern ulong RealTimeRoom_CreationTime(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr RealTimeRoom_Participants_Length(HandleRef self);

	[PreserveSig]
	internal static extern IntPtr RealTimeRoom_Participants_GetElement(HandleRef self, UIntPtr index);

	[PreserveSig]
	internal static extern bool RealTimeRoom_Valid(HandleRef self);

	[PreserveSig]
	internal static extern uint RealTimeRoom_RemainingAutomatchingSlots(HandleRef self);

	[PreserveSig]
	internal static extern ulong RealTimeRoom_AutomatchWaitEstimate(HandleRef self);

	[PreserveSig]
	internal static extern IntPtr RealTimeRoom_CreatingParticipant(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr RealTimeRoom_Id(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern void RealTimeRoom_Dispose(HandleRef self);
}
