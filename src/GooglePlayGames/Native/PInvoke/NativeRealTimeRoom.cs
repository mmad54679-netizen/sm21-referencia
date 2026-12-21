using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class NativeRealTimeRoom : BaseReferenceHolder
{
	internal NativeRealTimeRoom(IntPtr selfPointer)
	{
		throw null;
	}

	internal string Id()
	{
		throw null;
	}

	internal IEnumerable<MultiplayerParticipant> Participants()
	{
		throw null;
	}

	internal uint ParticipantCount()
	{
		throw null;
	}

	internal Types.RealTimeRoomStatus Status()
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal static NativeRealTimeRoom FromPointer(IntPtr selfPointer)
	{
		throw null;
	}

	private UIntPtr _003CId_003Eb__1_0(byte[] out_string, UIntPtr size)
	{
		throw null;
	}

	private MultiplayerParticipant _003CParticipants_003Eb__2_0(UIntPtr index)
	{
		throw null;
	}
}
