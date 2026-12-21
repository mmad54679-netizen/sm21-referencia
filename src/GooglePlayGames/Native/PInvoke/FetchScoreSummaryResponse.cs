using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class FetchScoreSummaryResponse : BaseReferenceHolder
{
	internal FetchScoreSummaryResponse(IntPtr selfPointer)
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

	internal NativeScoreSummary GetScoreSummary()
	{
		throw null;
	}

	internal static FetchScoreSummaryResponse FromPointer(IntPtr pointer)
	{
		throw null;
	}
}
