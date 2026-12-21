using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class NativeVideoCapabilities : BaseReferenceHolder
{
	internal NativeVideoCapabilities(IntPtr selfPtr)
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal bool IsCameraSupported()
	{
		throw null;
	}

	internal bool IsMicSupported()
	{
		throw null;
	}

	internal bool IsWriteStorageSupported()
	{
		throw null;
	}

	internal bool SupportsCaptureMode(Types.VideoCaptureMode captureMode)
	{
		throw null;
	}

	internal bool SupportsQualityLevel(Types.VideoQualityLevel qualityLevel)
	{
		throw null;
	}

	internal static NativeVideoCapabilities FromPointer(IntPtr pointer)
	{
		throw null;
	}
}
