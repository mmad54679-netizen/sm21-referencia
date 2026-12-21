using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class GetCaptureStateResponse : BaseReferenceHolder
{
	internal GetCaptureStateResponse(IntPtr selfPointer)
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal NativeVideoCaptureState GetData()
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

	internal static GetCaptureStateResponse FromPointer(IntPtr pointer)
	{
		throw null;
	}
}
