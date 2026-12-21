using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class NativeTurnBasedMatch : BaseReferenceHolder
{
	internal NativeTurnBasedMatch(IntPtr selfPointer)
	{
		throw null;
	}

	internal uint AvailableAutomatchSlots()
	{
		throw null;
	}

	internal ulong CreationTime()
	{
		throw null;
	}

	internal ulong LastUpdateTime()
	{
		throw null;
	}

	internal IEnumerable<MultiplayerParticipant> Participants()
	{
		throw null;
	}

	internal uint Version()
	{
		throw null;
	}

	internal uint Variant()
	{
		throw null;
	}

	internal ParticipantResults Results()
	{
		throw null;
	}

	internal MultiplayerParticipant ParticipantWithId(string participantId)
	{
		throw null;
	}

	internal MultiplayerParticipant PendingParticipant()
	{
		throw null;
	}

	internal Types.MatchStatus MatchStatus()
	{
		throw null;
	}

	internal string Description()
	{
		throw null;
	}

	internal bool HasRematchId()
	{
		throw null;
	}

	internal string RematchId()
	{
		throw null;
	}

	internal byte[] Data()
	{
		throw null;
	}

	internal string Id()
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch AsTurnBasedMatch(string selfPlayerId)
	{
		throw null;
	}

	private static GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchTurnStatus ToTurnStatus(Types.MatchStatus status)
	{
		throw null;
	}

	private static GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch.MatchStatus ToMatchStatus(string pendingParticipantId, Types.MatchStatus status)
	{
		throw null;
	}

	internal static NativeTurnBasedMatch FromPointer(IntPtr selfPointer)
	{
		throw null;
	}

	private MultiplayerParticipant _003CParticipants_003Eb__4_0(UIntPtr index)
	{
		throw null;
	}

	private UIntPtr _003CDescription_003Eb__11_0(byte[] out_string, UIntPtr size)
	{
		throw null;
	}

	private UIntPtr _003CRematchId_003Eb__13_0(byte[] out_string, UIntPtr size)
	{
		throw null;
	}

	private UIntPtr _003CData_003Eb__14_0(byte[] bytes, UIntPtr size)
	{
		throw null;
	}

	private UIntPtr _003CId_003Eb__15_0(byte[] out_string, UIntPtr size)
	{
		throw null;
	}
}
