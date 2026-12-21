using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class PlayerSelectUIResponse : BaseReferenceHolder, IEnumerable<string>, IEnumerable
{
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public PlayerSelectUIResponse _003C_003E4__this;

		public UIntPtr index;

		public _003C_003Ec__DisplayClass2_0()
		{
			throw null;
		}

		internal UIntPtr _003CPlayerIdAtIndex_003Eb__0(byte[] out_string, UIntPtr size)
		{
			throw null;
		}
	}

	internal PlayerSelectUIResponse(IntPtr selfPointer)
	{
		throw null;
	}

	internal CommonErrorStatus.UIStatus Status()
	{
		throw null;
	}

	private string PlayerIdAtIndex(UIntPtr index)
	{
		throw null;
	}

	public IEnumerator<string> GetEnumerator()
	{
		throw null;
	}

	IEnumerator IEnumerable.GetEnumerator()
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

	internal static PlayerSelectUIResponse FromPointer(IntPtr pointer)
	{
		throw null;
	}
}
