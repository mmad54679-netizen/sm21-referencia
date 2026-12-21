using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class IsCaptureAvailableResponse : BaseReferenceHolder
{
	internal IsCaptureAvailableResponse(IntPtr selfPointer)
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

	internal bool RequestSucceeded()
	{
		throw null;
	}

	internal bool IsCaptureAvailable()
	{
		throw null;
	}

	internal static IsCaptureAvailableResponse FromPointer(IntPtr pointer)
	{
		throw null;
	}
}
