using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class ParticipantResults : BaseReferenceHolder
{
	internal ParticipantResults(IntPtr selfPointer)
	{
		throw null;
	}

	internal bool HasResultsForParticipant(string participantId)
	{
		throw null;
	}

	internal uint PlacingForParticipant(string participantId)
	{
		throw null;
	}

	internal Types.MatchResult ResultsForParticipant(string participantId)
	{
		throw null;
	}

	internal ParticipantResults WithResult(string participantId, uint placing, Types.MatchResult result)
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}
}
