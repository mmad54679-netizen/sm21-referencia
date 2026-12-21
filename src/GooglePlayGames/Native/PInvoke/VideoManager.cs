using System;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class VideoManager
{
	private readonly GameServices mServices;

	internal int NumCaptureModes
	{
		get
		{
			throw null;
		}
	}

	internal int NumQualityLevels
	{
		get
		{
			throw null;
		}
	}

	internal VideoManager(GameServices services)
	{
		throw null;
	}

	internal void GetCaptureCapabilities(Action<GetCaptureCapabilitiesResponse> callback)
	{
		throw null;
	}

	internal static void InternalCaptureCapabilitiesCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void ShowCaptureOverlay()
	{
		throw null;
	}

	internal void GetCaptureState(Action<GetCaptureStateResponse> callback)
	{
		throw null;
	}

	internal static void InternalCaptureStateCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void IsCaptureAvailable(Types.VideoCaptureMode captureMode, Action<IsCaptureAvailableResponse> callback)
	{
		throw null;
	}

	internal static void InternalIsCaptureAvailableCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal bool IsCaptureSupported()
	{
		throw null;
	}

	internal void RegisterCaptureOverlayStateChangedListener(CaptureOverlayStateListenerHelper helper)
	{
		throw null;
	}

	internal void UnregisterCaptureOverlayStateChangedListener()
	{
		throw null;
	}
}
