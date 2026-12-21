using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class CaptureOverlayStateListenerHelper : BaseReferenceHolder
{
	internal CaptureOverlayStateListenerHelper(IntPtr selfPointer)
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal CaptureOverlayStateListenerHelper SetOnCaptureOverlayStateChangedCallback(Action<Types.VideoCaptureOverlayState> callback)
	{
		throw null;
	}

	internal static void InternalOnCaptureOverlayStateChangedCallback(Types.VideoCaptureOverlayState response, IntPtr data)
	{
		throw null;
	}

	internal static CaptureOverlayStateListenerHelper Create()
	{
		throw null;
	}
}
