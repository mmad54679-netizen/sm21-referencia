using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class GetCaptureCapabilitiesResponse : BaseReferenceHolder
{
	internal GetCaptureCapabilitiesResponse(IntPtr selfPointer)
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

	internal NativeVideoCapabilities GetData()
	{
		throw null;
	}

	internal static GetCaptureCapabilitiesResponse FromPointer(IntPtr pointer)
	{
		throw null;
	}
}
