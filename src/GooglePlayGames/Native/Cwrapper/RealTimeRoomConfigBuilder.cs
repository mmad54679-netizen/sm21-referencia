using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class RealTimeRoomConfigBuilder
{
	[PreserveSig]
	internal static extern void RealTimeRoomConfig_Builder_PopulateFromPlayerSelectUIResponse(HandleRef self, IntPtr response);

	[PreserveSig]
	internal static extern void RealTimeRoomConfig_Builder_SetVariant(HandleRef self, uint variant);

	[PreserveSig]
	internal static extern void RealTimeRoomConfig_Builder_AddPlayerToInvite(HandleRef self, string player_id);

	[PreserveSig]
	internal static extern IntPtr RealTimeRoomConfig_Builder_Construct();

	[PreserveSig]
	internal static extern void RealTimeRoomConfig_Builder_SetExclusiveBitMask(HandleRef self, ulong exclusive_bit_mask);

	[PreserveSig]
	internal static extern void RealTimeRoomConfig_Builder_SetMaximumAutomatchingPlayers(HandleRef self, uint maximum_automatching_players);

	[PreserveSig]
	internal static extern IntPtr RealTimeRoomConfig_Builder_Create(HandleRef self);

	[PreserveSig]
	internal static extern void RealTimeRoomConfig_Builder_SetMinimumAutomatchingPlayers(HandleRef self, uint minimum_automatching_players);

	[PreserveSig]
	internal static extern void RealTimeRoomConfig_Builder_Dispose(HandleRef self);
}
