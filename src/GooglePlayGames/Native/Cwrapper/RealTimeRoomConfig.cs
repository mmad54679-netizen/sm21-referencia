using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class RealTimeRoomConfig
{
	[PreserveSig]
	internal static extern UIntPtr RealTimeRoomConfig_PlayerIdsToInvite_Length(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr RealTimeRoomConfig_PlayerIdsToInvite_GetElement(HandleRef self, UIntPtr index, [In][Out] char[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern uint RealTimeRoomConfig_Variant(HandleRef self);

	[PreserveSig]
	internal static extern long RealTimeRoomConfig_ExclusiveBitMask(HandleRef self);

	[PreserveSig]
	internal static extern bool RealTimeRoomConfig_Valid(HandleRef self);

	[PreserveSig]
	internal static extern uint RealTimeRoomConfig_MaximumAutomatchingPlayers(HandleRef self);

	[PreserveSig]
	internal static extern uint RealTimeRoomConfig_MinimumAutomatchingPlayers(HandleRef self);

	[PreserveSig]
	internal static extern void RealTimeRoomConfig_Dispose(HandleRef self);
}
