using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke;

internal class NativeScoreEntry : BaseReferenceHolder
{
	private const ulong MinusOne = ulong.MaxValue;

	internal NativeScoreEntry(IntPtr selfPtr)
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal ulong GetLastModifiedTime()
	{
		throw null;
	}

	internal string GetPlayerId()
	{
		throw null;
	}

	internal NativeScore GetScore()
	{
		throw null;
	}

	internal PlayGamesScore AsScore(string leaderboardId)
	{
		throw null;
	}

	private UIntPtr _003CGetPlayerId_003Eb__4_0(byte[] out_string, UIntPtr out_size)
	{
		throw null;
	}
}
