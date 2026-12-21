using System;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class MultiplayerInvitation : BaseReferenceHolder
{
	internal MultiplayerInvitation(IntPtr selfPointer)
	{
		throw null;
	}

	internal MultiplayerParticipant Inviter()
	{
		throw null;
	}

	internal uint Variant()
	{
		throw null;
	}

	internal ulong CreationTime()
	{
		throw null;
	}

	internal Types.MultiplayerInvitationType Type()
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

	internal uint AutomatchingSlots()
	{
		throw null;
	}

	internal uint ParticipantCount()
	{
		throw null;
	}

	private static Invitation.InvType ToInvType(Types.MultiplayerInvitationType invitationType)
	{
		throw null;
	}

	internal Invitation AsInvitation()
	{
		throw null;
	}

	internal static MultiplayerInvitation FromPointer(IntPtr selfPointer)
	{
		throw null;
	}

	private UIntPtr _003CId_003Eb__5_0(byte[] out_string, UIntPtr size)
	{
		throw null;
	}
}
