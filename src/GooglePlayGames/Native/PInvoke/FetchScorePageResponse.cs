using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class FetchScorePageResponse : BaseReferenceHolder
{
	internal FetchScorePageResponse(IntPtr selfPointer)
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal CommonErrorStatus.ResponseStatus GetStatus()
	{
		throw null;
	}

	internal NativeScorePage GetScorePage()
	{
		throw null;
	}

	internal static FetchScorePageResponse FromPointer(IntPtr pointer)
	{
		throw null;
	}
}
