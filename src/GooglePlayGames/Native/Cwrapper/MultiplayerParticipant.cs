using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class MultiplayerParticipant
{
	[PreserveSig]
	internal static extern Types.ParticipantStatus MultiplayerParticipant_Status(HandleRef self);

	[PreserveSig]
	internal static extern uint MultiplayerParticipant_MatchRank(HandleRef self);

	[PreserveSig]
	internal static extern bool MultiplayerParticipant_IsConnectedToRoom(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr MultiplayerParticipant_DisplayName(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern bool MultiplayerParticipant_HasPlayer(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr MultiplayerParticipant_AvatarUrl(HandleRef self, Types.ImageResolution resolution, [In][Out] char[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern Types.MatchResult MultiplayerParticipant_MatchResult(HandleRef self);

	[PreserveSig]
	internal static extern IntPtr MultiplayerParticipant_Player(HandleRef self);

	[PreserveSig]
	internal static extern void MultiplayerParticipant_Dispose(HandleRef self);

	[PreserveSig]
	internal static extern bool MultiplayerParticipant_Valid(HandleRef self);

	[PreserveSig]
	internal static extern bool MultiplayerParticipant_HasMatchResult(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr MultiplayerParticipant_Id(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);
}
