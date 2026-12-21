using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class MultiplayerParticipant : BaseReferenceHolder
{
	private static readonly Dictionary<Types.ParticipantStatus, Participant.ParticipantStatus> StatusConversion;

	internal MultiplayerParticipant(IntPtr selfPointer)
	{
		throw null;
	}

	internal Types.ParticipantStatus Status()
	{
		throw null;
	}

	internal bool IsConnectedToRoom()
	{
		throw null;
	}

	internal string DisplayName()
	{
		throw null;
	}

	internal NativePlayer Player()
	{
		throw null;
	}

	internal string Id()
	{
		throw null;
	}

	internal bool Valid()
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal Participant AsParticipant()
	{
		throw null;
	}

	internal static MultiplayerParticipant FromPointer(IntPtr pointer)
	{
		throw null;
	}

	internal static MultiplayerParticipant AutomatchingSentinel()
	{
		throw null;
	}

	static MultiplayerParticipant()
	{
		throw null;
	}

	private UIntPtr _003CDisplayName_003Eb__4_0(byte[] out_string, UIntPtr size)
	{
		throw null;
	}

	private UIntPtr _003CId_003Eb__6_0(byte[] out_string, UIntPtr size)
	{
		throw null;
	}
}
