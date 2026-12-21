using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class NativeScorePage : BaseReferenceHolder
{
	internal NativeScorePage(IntPtr selfPtr)
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal Types.LeaderboardCollection GetCollection()
	{
		throw null;
	}

	private UIntPtr Length()
	{
		throw null;
	}

	private NativeScoreEntry GetElement(UIntPtr index)
	{
		throw null;
	}

	public IEnumerator<NativeScoreEntry> GetEnumerator()
	{
		throw null;
	}

	internal bool HasNextScorePage()
	{
		throw null;
	}

	internal bool HasPrevScorePage()
	{
		throw null;
	}

	internal NativeScorePageToken GetNextScorePageToken()
	{
		throw null;
	}

	internal NativeScorePageToken GetPreviousScorePageToken()
	{
		throw null;
	}

	internal bool Valid()
	{
		throw null;
	}

	internal Types.LeaderboardTimeSpan GetTimeSpan()
	{
		throw null;
	}

	internal Types.LeaderboardStart GetStart()
	{
		throw null;
	}

	internal string GetLeaderboardId()
	{
		throw null;
	}

	internal static NativeScorePage FromPointer(IntPtr pointer)
	{
		throw null;
	}

	private NativeScoreEntry _003CGetEnumerator_003Eb__5_0(UIntPtr index)
	{
		throw null;
	}

	private UIntPtr _003CGetLeaderboardId_003Eb__13_0(byte[] out_string, UIntPtr out_size)
	{
		throw null;
	}
}
