using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class ParticipantResults
{
	[PreserveSig]
	internal static extern IntPtr ParticipantResults_WithResult(HandleRef self, string participant_id, uint placing, Types.MatchResult result);

	[PreserveSig]
	internal static extern bool ParticipantResults_Valid(HandleRef self);

	[PreserveSig]
	internal static extern Types.MatchResult ParticipantResults_MatchResultForParticipant(HandleRef self, string participant_id);

	[PreserveSig]
	internal static extern uint ParticipantResults_PlaceForParticipant(HandleRef self, string participant_id);

	[PreserveSig]
	internal static extern bool ParticipantResults_HasResultsForParticipant(HandleRef self, string participant_id);

	[PreserveSig]
	internal static extern void ParticipantResults_Dispose(HandleRef self);
}
