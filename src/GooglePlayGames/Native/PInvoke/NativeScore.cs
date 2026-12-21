using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke;

internal class NativeScore : BaseReferenceHolder
{
	private const ulong MinusOne = ulong.MaxValue;

	internal NativeScore(IntPtr selfPtr)
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal ulong GetDate()
	{
		throw null;
	}

	internal string GetMetadata()
	{
		throw null;
	}

	internal ulong GetRank()
	{
		throw null;
	}

	internal ulong GetValue()
	{
		throw null;
	}

	internal PlayGamesScore AsScore(string leaderboardId, string selfPlayerId)
	{
		throw null;
	}

	internal static NativeScore FromPointer(IntPtr pointer)
	{
		throw null;
	}

	private UIntPtr _003CGetMetadata_003Eb__4_0(byte[] out_string, UIntPtr out_size)
	{
		throw null;
	}
}
