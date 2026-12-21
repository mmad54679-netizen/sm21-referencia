using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class TurnBasedMatch
{
	[PreserveSig]
	internal static extern uint TurnBasedMatch_AutomatchingSlotsAvailable(HandleRef self);

	[PreserveSig]
	internal static extern ulong TurnBasedMatch_CreationTime(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr TurnBasedMatch_Participants_Length(HandleRef self);

	[PreserveSig]
	internal static extern IntPtr TurnBasedMatch_Participants_GetElement(HandleRef self, UIntPtr index);

	[PreserveSig]
	internal static extern uint TurnBasedMatch_Version(HandleRef self);

	[PreserveSig]
	internal static extern IntPtr TurnBasedMatch_ParticipantResults(HandleRef self);

	[PreserveSig]
	internal static extern Types.MatchStatus TurnBasedMatch_Status(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr TurnBasedMatch_Description(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern IntPtr TurnBasedMatch_PendingParticipant(HandleRef self);

	[PreserveSig]
	internal static extern uint TurnBasedMatch_Variant(HandleRef self);

	[PreserveSig]
	internal static extern bool TurnBasedMatch_HasPreviousMatchData(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr TurnBasedMatch_Data(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern IntPtr TurnBasedMatch_LastUpdatingParticipant(HandleRef self);

	[PreserveSig]
	internal static extern bool TurnBasedMatch_HasData(HandleRef self);

	[PreserveSig]
	internal static extern IntPtr TurnBasedMatch_SuggestedNextParticipant(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr TurnBasedMatch_PreviousMatchData(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern ulong TurnBasedMatch_LastUpdateTime(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr TurnBasedMatch_RematchId(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern uint TurnBasedMatch_Number(HandleRef self);

	[PreserveSig]
	internal static extern bool TurnBasedMatch_HasRematchId(HandleRef self);

	[PreserveSig]
	internal static extern bool TurnBasedMatch_Valid(HandleRef self);

	[PreserveSig]
	internal static extern IntPtr TurnBasedMatch_CreatingParticipant(HandleRef self);

	[PreserveSig]
	internal static extern UIntPtr TurnBasedMatch_Id(HandleRef self, [In][Out] byte[] out_arg, UIntPtr out_size);

	[PreserveSig]
	internal static extern void TurnBasedMatch_Dispose(HandleRef self);
}
