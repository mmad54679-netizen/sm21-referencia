using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke;

internal class TurnBasedMatchConfigBuilder : BaseReferenceHolder
{
	private TurnBasedMatchConfigBuilder(IntPtr selfPointer)
	{
		throw null;
	}

	internal TurnBasedMatchConfigBuilder PopulateFromUIResponse(PlayerSelectUIResponse response)
	{
		throw null;
	}

	internal TurnBasedMatchConfigBuilder SetVariant(uint variant)
	{
		throw null;
	}

	internal TurnBasedMatchConfigBuilder AddInvitedPlayer(string playerId)
	{
		throw null;
	}

	internal TurnBasedMatchConfigBuilder SetExclusiveBitMask(ulong bitmask)
	{
		throw null;
	}

	internal TurnBasedMatchConfigBuilder SetMinimumAutomatchingPlayers(uint minimum)
	{
		throw null;
	}

	internal TurnBasedMatchConfigBuilder SetMaximumAutomatchingPlayers(uint maximum)
	{
		throw null;
	}

	internal TurnBasedMatchConfig Build()
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal static TurnBasedMatchConfigBuilder Create()
	{
		throw null;
	}
}
