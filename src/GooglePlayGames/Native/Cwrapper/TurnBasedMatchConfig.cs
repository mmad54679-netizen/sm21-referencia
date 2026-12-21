using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class TurnBasedMatchConfig
{
	[PreserveSig]
	internal static extern UIntPtr TurnBasedMatchConfig_PlayerIdsToInvite_Length(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr TurnBasedMatchConfig_PlayerIdsToInvite_GetElement(HandleRef self, UIntPtr index, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern uint TurnBasedMatchConfig_Variant(HandleRef self);

	[PreserveSig]
	internal static extern long TurnBasedMatchConfig_ExclusiveBitMask(HandleRef self);

	[PreserveSig]
	internal static extern bool TurnBasedMatchConfig_Valid(HandleRef self);

	[PreserveSig]
	internal static extern uint TurnBasedMatchConfig_MaximumAutomatchingPlayers(HandleRef self);

	[PreserveSig]
	internal static extern uint TurnBasedMatchConfig_MinimumAutomatchingPlayers(HandleRef self);

	[PreserveSig]
	internal static extern void TurnBasedMatchConfig_Dispose(HandleRef self);
}
