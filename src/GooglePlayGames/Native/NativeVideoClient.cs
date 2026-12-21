using System;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Video;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.Native.PInvoke;

namespace GooglePlayGames.Native;

internal class NativeVideoClient : IVideoClient
{
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public Action<ResponseStatus, GooglePlayGames.BasicApi.Video.VideoCapabilities> callback;

		public NativeVideoClient _003C_003E4__this;

		public _003C_003Ec__DisplayClass2_0()
		{
			throw null;
		}

		internal void _003CGetCaptureCapabilities_003Eb__0(GetCaptureCapabilitiesResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public Action<ResponseStatus, GooglePlayGames.BasicApi.Video.VideoCaptureState> callback;

		public NativeVideoClient _003C_003E4__this;

		public _003C_003Ec__DisplayClass5_0()
		{
			throw null;
		}

		internal void _003CGetCaptureState_003Eb__0(GetCaptureStateResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public Action<ResponseStatus, bool> callback;

		public _003C_003Ec__DisplayClass7_0()
		{
			throw null;
		}

		internal void _003CIsCaptureAvailable_003Eb__0(IsCaptureAvailableResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public CaptureOverlayStateListener listener;

		public _003C_003Ec__DisplayClass9_0()
		{
			throw null;
		}

		internal void _003CRegisterCaptureOverlayStateChangedListener_003Eb__0(Types.VideoCaptureOverlayState response)
		{
			throw null;
		}
	}

	private readonly GooglePlayGames.Native.PInvoke.VideoManager mManager;

	internal NativeVideoClient(GooglePlayGames.Native.PInvoke.VideoManager manager)
	{
		throw null;
	}

	public void GetCaptureCapabilities(Action<ResponseStatus, GooglePlayGames.BasicApi.Video.VideoCapabilities> callback)
	{
		throw null;
	}

	private GooglePlayGames.BasicApi.Video.VideoCapabilities FromNativeVideoCapabilities(NativeVideoCapabilities capabilities)
	{
		throw null;
	}

	public void ShowCaptureOverlay()
	{
		throw null;
	}

	public void GetCaptureState(Action<ResponseStatus, GooglePlayGames.BasicApi.Video.VideoCaptureState> callback)
	{
		throw null;
	}

	private GooglePlayGames.BasicApi.Video.VideoCaptureState FromNativeVideoCaptureState(NativeVideoCaptureState captureState)
	{
		throw null;
	}

	public void IsCaptureAvailable(VideoCaptureMode captureMode, Action<ResponseStatus, bool> callback)
	{
		throw null;
	}

	public bool IsCaptureSupported()
	{
		throw null;
	}

	public void RegisterCaptureOverlayStateChangedListener(CaptureOverlayStateListener listener)
	{
		throw null;
	}

	public void UnregisterCaptureOverlayStateChangedListener()
	{
		throw null;
	}
}
