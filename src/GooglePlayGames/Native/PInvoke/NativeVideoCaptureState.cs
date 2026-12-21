using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class NativeVideoCaptureState : BaseReferenceHolder
{
	internal NativeVideoCaptureState(IntPtr selfPtr)
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal bool IsCapturing()
	{
		throw null;
	}

	internal Types.VideoCaptureMode CaptureMode()
	{
		throw null;
	}

	internal Types.VideoQualityLevel QualityLevel()
	{
		throw null;
	}

	internal bool IsOverlayVisible()
	{
		throw null;
	}

	internal bool IsPaused()
	{
		throw null;
	}

	internal static NativeVideoCaptureState FromPointer(IntPtr pointer)
	{
		throw null;
	}
}
