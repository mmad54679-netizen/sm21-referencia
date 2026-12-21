using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke;

internal class TurnBasedMatchConfig : BaseReferenceHolder
{
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public TurnBasedMatchConfig _003C_003E4__this;

		public UIntPtr index;

		public _003C_003Ec__DisplayClass1_0()
		{
			throw null;
		}

		internal UIntPtr _003CPlayerIdAtIndex_003Eb__0(byte[] out_string, UIntPtr size)
		{
			throw null;
		}
	}

	internal TurnBasedMatchConfig(IntPtr selfPointer)
	{
		throw null;
	}

	private string PlayerIdAtIndex(UIntPtr index)
	{
		throw null;
	}

	internal IEnumerator<string> PlayerIdsToInvite()
	{
		throw null;
	}

	internal uint Variant()
	{
		throw null;
	}

	internal long ExclusiveBitMask()
	{
		throw null;
	}

	internal uint MinimumAutomatchingPlayers()
	{
		throw null;
	}

	internal uint MaximumAutomatchingPlayers()
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}
}
