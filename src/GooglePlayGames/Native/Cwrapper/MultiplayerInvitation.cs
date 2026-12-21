using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class MultiplayerInvitation
{
	[PreserveSig]
	internal static extern uint MultiplayerInvitation_AutomatchingSlotsAvailable(HandleRef self);

	[PreserveSig]
	internal static extern IntPtr MultiplayerInvitation_InvitingParticipant(HandleRef self);

	[PreserveSig]
	internal static extern uint MultiplayerInvitation_Variant(HandleRef self);

	[PreserveSig]
	internal static extern ulong MultiplayerInvitation_CreationTime(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr MultiplayerInvitation_Participants_Length(HandleRef self);

	[PreserveSig]
	internal static extern IntPtr MultiplayerInvitation_Participants_GetElement(HandleRef self, UIntPtr index);

	[PreserveSig]
	internal static extern bool MultiplayerInvitation_Valid(HandleRef self);

	[PreserveSig]
	internal static extern Types.MultiplayerInvitationType MultiplayerInvitation_Type(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr MultiplayerInvitation_Id(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern void MultiplayerInvitation_Dispose(HandleRef self);
}
